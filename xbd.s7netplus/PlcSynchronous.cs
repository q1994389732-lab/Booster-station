using xbd.s7netplus.Types;
using System;
using System.IO;
using System.Collections.Generic;
using xbd.s7netplus.Protocol;
using xbd.s7netplus.Helper;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Threading;
using System.Runtime.InteropServices.ComTypes;

//Implement synchronous methods here
namespace xbd.s7netplus
{
    public partial class Plc
    {
        /// <summary>
        /// Connects to the PLC and performs a COTP ConnectionRequest and S7 CommunicationSetup.
        /// <para>中文：连接 PLC 的完整流程 —— 建立 TCP 连接 → COTP 连接请求（CR/CC，协商 TSAP）</para>
        /// <para>→ S7 通信参数协商（Setup Communication，取回最大 PDU 长度）→ 保存网络流。</para>
        /// <para>失败时会释放 socket 并把原异常抛出；超时时间只作用于 TCP 连接阶段。</para>
        /// </summary>
        public void Open(int timeout = 3)
        {
            NetworkStream stream = null;
            try
            {
                tcpClient = new TcpClient();
                ConfigureConnection();
                tcpClient.ConnectAsync(IP, Port).Wait(timeout*1000);
                stream = tcpClient.GetStream();
                EstablishConnection(stream);
                _stream = stream;
            }
            catch (Exception ex)
            {
                stream?.Dispose();
                throw ex;
            }
        }

        /// <summary>建立 S7 连接的两个步骤：先做 COTP 连接请求，再做 S7 通信参数协商。</summary>
        /// <param name="stream">已建立的 TCP 网络流。</param>
        private void EstablishConnection(Stream stream)
        {
            RequestConnection(stream);
            SetupConnection(stream);
        }

        /// <summary>
        /// 发送 COTP 连接请求（CR，Connect Request），并校验响应必须是连接确认（CC）。
        /// 请求报文中携带本地 TSAP 与远端 TSAP（由 rack/slot 推导），这是 S7 连接能否建立的关键。
        /// </summary>
        /// <param name="stream">已建立的 TCP 网络流。</param>
        /// <exception cref="InvalidDataException">PLC 返回的 PDU 类型不是 ConnectionConfirmed 时抛出。</exception>
        private void RequestConnection(Stream stream)
        {
            var requestData = ConnectionRequest.GetCOTPConnectionRequest(TsapPair);
            var response = NoLockRequestTpduSync(stream, requestData);

            if (response.PDUType != COTP.PduType.ConnectionConfirmed)
            {
                throw new InvalidDataException("Connection request was denied", response.TPkt.Data, 1, 0x0d);
            }
        }

        /// <summary>
        /// 发送 S7 通信参数协商报文（Setup Communication），从响应中取回 PLC 支持的最大 PDU 长度并保存到 MaxPDUSize。
        /// 校验点：响应第 2 字节（下标 1）必须为 0x03（Ack_Data），且长度至少 20 字节。
        /// </summary>
        /// <param name="stream">已建立的 TCP 网络流。</param>
        /// <exception cref="WrongNumberOfBytesException">响应长度不足时抛出。</exception>
        /// <exception cref="InvalidDataException">响应不是 Ack_Data 时抛出。</exception>
        private void SetupConnection(Stream stream)
        {
            var setupData = GetS7ConnectionSetup();

            var s7data = NoLockRequestTsduSync(stream, setupData, 0, setupData.Length);

            if (s7data.Length < 2)
                throw new WrongNumberOfBytesException("Not enough data received in response to Communication Setup");

            //Check for S7 Ack Data
            if (s7data[1] != 0x03)
                throw new InvalidDataException("Error reading Communication Setup response", s7data, 1, 0x03);

            if (s7data.Length < 20)
                throw new WrongNumberOfBytesException("Not enough data received in response to Communication Setup");

            // 响应第 19、20 字节（下标 18、19）为 PLC 支持的最大 PDU 长度，大端序
            // TODO: check if this should not rather be UInt16.
            MaxPDUSize = s7data[18] * 256 + s7data[19];
        }



        /// <summary>
        /// 不加锁地发送一段报文并读取一个 COTP TPDU 响应（供连接建立阶段使用，此时还没有请求队列）。
        /// 若在读写过程中发现 TPKT/TPDU 报文非法，说明连接已损坏，会主动 Close() 后原样抛出异常。
        /// </summary>
        /// <param name="stream">网络流。</param>
        /// <param name="requestData">待发送的完整报文（含 TPKT 头）。</param>
        /// <returns>PLC 返回的 TPDU。</returns>
        private COTP.TPDU NoLockRequestTpduSync(Stream stream, byte[] requestData)
        {
            try
            {

                stream.Write(requestData, 0, requestData.Length);
                return COTP.TPDU.ReadSync(stream);
            }
            catch (Exception exc)
            {
                if (exc is TPDUInvalidException || exc is TPKTInvalidException)
                {
                    Close();
                }

                throw;
            }
        }

        /// <summary>
        /// 不加锁地发送报文并读取一个完整 TSDU（多分段会自动拼接），用于连接建立阶段的 S7 协商。
        /// 报文非法（TPKT/TPDU 异常）时先 Close() 再抛出，避免后续继续使用坏连接。
        /// </summary>
        /// <param name="stream">网络流。</param>
        /// <param name="requestData">存放报文的缓冲区。</param>
        /// <param name="offset">从缓冲区第几字节开始发送。</param>
        /// <param name="length">发送的字节数。</param>
        /// <returns>PLC 返回的完整 S7 响应报文。</returns>
        private byte[] NoLockRequestTsduSync(Stream stream, byte[] requestData, int offset, int length)
        {
            try
            {
                stream.Write(requestData, offset, length);
                return COTP.TSDU.ReadSync(stream);
            }
            catch (Exception exc)
            {
                if (exc is TPDUInvalidException || exc is TPKTInvalidException)
                {
                    Close();
                }

                throw;
            }
        }

        /// <summary>
        /// Reads a number of bytes from a DB starting from a specified index. This handles more than 200 bytes with multiple requests.
        /// If the read was not successful, check LastErrorCode or LastErrorString.
        /// <para>中文：按字节读取指定内存区。count 为要读取的字节数，超过单包上限时会自动分包多次请求。</para>
        /// <para>dataType 指定区域（DB/Input/Output/Memory/Timer/Counter），db 为区域编号（读 DB1 时传 1）。</para>
        /// </summary>
        /// <param name="dataType">Data type of the memory area, can be DB, Timer, Counter, Merker(Memory), Input, Output.</param>
        /// <param name="db">Address of the memory area (if you want to read DB1, this is set to 1). This must be set also for other memory area types: counters, timers,etc.</param>
        /// <param name="startByteAdr">Start byte address. If you want to read DB1.DBW200, this is 200.</param>
        /// <param name="count">Byte count, if you want to read 120 bytes, set this to 120.</param>
        /// <returns>Returns the bytes in an array</returns>
        public byte[] ReadBytes(DataType dataType, int db, int startByteAdr, int count)
        {
            var result = new byte[count];
            int index = 0;
            while (count > 0)
            {
                // 单个请求最多读 MaxPDUSize-18 字节（18 为读响应报文头的固定开销），
                // 超出部分自动拆成多次请求，由 index 记录当前已读偏移。
                //This works up to MaxPDUSize-1 on SNAP7. But not MaxPDUSize-0.
                var maxToRead = Math.Min(count, MaxPDUSize - 18);
                ReadBytesWithSingleRequest(dataType, db, startByteAdr + index, result, index, maxToRead);
                count -= maxToRead;
                index += maxToRead;
            }
            return result;
        }

        /// <summary>
        /// Read and decode a certain number of bytes of the "VarType" provided.
        /// This can be used to read multiple consecutive variables of the same type (Word, DWord, Int, etc).
        /// If the read was not successful, check LastErrorCode or LastErrorString.
        /// <para>中文：读取并按 varType 解码成 C# 对象。varCount 为元素个数（不是字节数），</para>
        /// <para>内部先换算成字节长度再读；bitAdr 仅在 varType 为 Bit 时有效（取 0-7）。</para>
        /// </summary>
        /// <param name="dataType">Data type of the memory area, can be DB, Timer, Counter, Merker(Memory), Input, Output.</param>
        /// <param name="db">Address of the memory area (if you want to read DB1, this is set to 1). This must be set also for other memory area types: counters, timers,etc.</param>
        /// <param name="startByteAdr">Start byte address. If you want to read DB1.DBW200, this is 200.</param>
        /// <param name="varType">Type of the variable/s that you are reading</param>
        /// <param name="bitAdr">Address of bit. If you want to read DB1.DBX200.6, set 6 to this parameter.</param>
        /// <param name="varCount"></param>
        public object Read(DataType dataType, int db, int startByteAdr, VarType varType, int varCount, byte bitAdr = 0)
        {
            int cntBytes = VarTypeToByteLength(varType, varCount);
            byte[] bytes = ReadBytes(dataType, db, startByteAdr, cntBytes);

            return ParseBytes(varType, bytes, varCount, bitAdr);
        }

        /// <summary>
        /// Reads a single variable from the PLC, takes in input strings like "DB1.DBX0.0", "DB20.DBD200", "MB20", "T45", etc.
        /// If the read was not successful, check LastErrorCode or LastErrorString.
        /// <para>中文：按地址字符串读取单个变量。地址由 PLCAddress 解析出区域、DB 号、起始字节、类型和位号，</para>
        /// <para>返回值需按实际类型强转（如 (ushort)、(float)）；读不到数据时返回 null。</para>
        /// </summary>
        /// <param name="variable">Input strings like "DB1.DBX0.0", "DB20.DBD200", "MB20", "T45", etc.</param>
        /// <returns>Returns an object that contains the value. This object must be cast accordingly. If no data has been read, null will be returned</returns>
        public object Read(string variable)
        {
            var adr = new PLCAddress(variable);
            return Read(adr.DataType, adr.DbNumber, adr.StartByte, adr.VarType, 1, (byte)adr.BitNumber);
        }

        /// <summary>
        /// Reads all the bytes needed to fill a struct in C#, starting from a certain address, and return an object that can be casted to the struct.
        /// <para>中文：按 C# struct 的字段布局计算字节数，从 DB 中整块读出后反射填充到结构体实例。</para>
        /// <para>字段顺序即 PLC 侧 DB 的偏移顺序；bool 占 1 位、其余按 2/4/8 字节对齐。</para>
        /// </summary>
        /// <param name="structType">Type of the struct to be readed (es.: TypeOf(MyStruct)).</param>
        /// <param name="db">Address of the DB.</param>
        /// <param name="startByteAdr">Start byte address. If you want to read DB1.DBW200, this is 200.</param>
        /// <returns>Returns a struct that must be cast. If no data has been read, null will be returned</returns>
        public object ReadStruct(Type structType, int db, int startByteAdr = 0)
        {
            int numBytes = Struct.GetStructSize(structType);
            // now read the package
            var resultBytes = ReadBytes(DataType.DataBlock, db, startByteAdr, numBytes);

            // and decode it
            return Struct.FromBytes(structType, resultBytes);
        }

        /// <summary>
        /// Reads all the bytes needed to fill a struct in C#, starting from a certain address, and returns the struct or null if nothing was read.
        /// <para>中文：ReadStruct 的泛型封装，T 必须为 struct。</para>
        /// </summary>
        /// <typeparam name="T">The struct type</typeparam>
        /// <param name="db">Address of the DB.</param>
        /// <param name="startByteAdr">Start byte address. If you want to read DB1.DBW200, this is 200.</param>
        /// <returns>Returns a nullable struct. If nothing was read null will be returned.</returns>
        public T ReadStruct<T>(int db, int startByteAdr = 0) where T : struct
        {
            return (T)ReadStruct(typeof(T), db, startByteAdr);
        }


        /// <summary>
        /// Reads all the bytes needed to fill a class in C#, starting from a certain address, and set all the properties values to the value that are read from the PLC.
        /// This reads only properties, it doesn't read private variable or public variable without {get;set;} specified.
        /// <para>中文：按 C# 类的可写属性布局计算字节数并读出，反射写回每个属性（只处理 {get;set;} 属性）。</para>
        /// <para>返回实际读取的字节数；类大小为 0 时抛异常。</para>
        /// </summary>
        /// <param name="sourceClass">Instance of the class that will store the values</param>
        /// <param name="db">Index of the DB; es.: 1 is for DB1</param>
        /// <param name="startByteAdr">Start byte address. If you want to read DB1.DBW200, this is 200.</param>
        /// <returns>The number of read bytes</returns>
        public int ReadClass(object sourceClass, int db, int startByteAdr = 0)
        {
            int numBytes = (int)Class.GetClassSize(sourceClass);
            if (numBytes <= 0)
            {
                throw new Exception("The size of the class is less than 1 byte and therefore cannot be read");
            }

            // now read the package
            var resultBytes = ReadBytes(DataType.DataBlock, db, startByteAdr, numBytes);
            // and decode it
            Class.FromBytes(sourceClass, resultBytes);
            return resultBytes.Length;
        }

        /// <summary>
        /// Reads all the bytes needed to fill a class in C#, starting from a certain address, and set all the properties values to the value that are read from the PLC.
        /// This reads only properties, it doesn't read private variable or public variable without {get;set;} specified. To instantiate the class defined by the generic
        /// type, the class needs a default constructor.
        /// <para>中文：泛型重载，用无参构造创建实例后按属性布局读取；无数据时返回 null。</para>
        /// </summary>
        /// <typeparam name="T">The class that will be instantiated. Requires a default constructor</typeparam>
        /// <param name="db">Index of the DB; es.: 1 is for DB1</param>
        /// <param name="startByteAdr">Start byte address. If you want to read DB1.DBW200, this is 200.</param>
        /// <returns>An instance of the class with the values read from the PLC. If no data has been read, null will be returned</returns>
        public T ReadClass<T>(int db, int startByteAdr = 0) where T : class
        {
            return ReadClass(() => Activator.CreateInstance<T>(), db, startByteAdr);
        }

        /// <summary>
        /// Reads all the bytes needed to fill a class in C#, starting from a certain address, and set all the properties values to the value that are read from the PLC.
        /// This reads only properties, it doesn't read private variable or public variable without {get;set;} specified.
        /// <para>中文：由调用方传入工厂方法创建实例，适合没有无参构造函数的类。</para>
        /// </summary>
        /// <typeparam name="T">The class that will be instantiated</typeparam>
        /// <param name="classFactory">Function to instantiate the class</param>
        /// <param name="db">Index of the DB; es.: 1 is for DB1</param>
        /// <param name="startByteAdr">Start byte address. If you want to read DB1.DBW200, this is 200.</param>
        /// <returns>An instance of the class with the values read from the PLC. If no data has been read, null will be returned</returns>
        public T ReadClass<T>(Func<T> classFactory, int db, int startByteAdr = 0) where T : class
        {
            var instance = classFactory();
            int readBytes = ReadClass(instance, db, startByteAdr);
            if (readBytes <= 0)
            {
                return null;
            }
            return instance;
        }

        /// <summary>
        /// Write a number of bytes from a DB starting from a specified index. This handles more than 200 bytes with multiple requests.
        /// If the write was not successful, check LastErrorCode or LastErrorString.
        /// <para>中文：按字节写入指定内存区，value 超过单包上限时自动分包多次写。</para>
        /// <para>每包写完都会校验 PLC 返回码，失败则抛出 PlcException(WriteData)。</para>
        /// </summary>
        /// <param name="dataType">Data type of the memory area, can be DB, Timer, Counter, Merker(Memory), Input, Output.</param>
        /// <param name="db">Address of the memory area (if you want to read DB1, this is set to 1). This must be set also for other memory area types: counters, timers,etc.</param>
        /// <param name="startByteAdr">Start byte address. If you want to write DB1.DBW200, this is 200.</param>
        /// <param name="value">Bytes to write. If more than 200, multiple requests will be made.</param>
        public void WriteBytes(DataType dataType, int db, int startByteAdr, byte[] value)
        {
            int localIndex = 0;
            int count = value.Length;
            while (count > 0)
            {
                //TODO: Figure out how to use MaxPDUSize here
                //Snap7 seems to choke on PDU sizes above 256 even if snap7
                //replies with bigger PDU size in connection setup.
                // 单个请求最多写 MaxPDUSize-28 字节（28 为写请求/响应头的固定开销），超出自动分包。
                var maxToWrite = Math.Min(count, MaxPDUSize - 28);//TODO tested only when the MaxPDUSize is 480
                WriteBytesWithASingleRequest(dataType, db, startByteAdr + localIndex, value, localIndex, maxToWrite);
                count -= maxToWrite;
                localIndex += maxToWrite;
            }
        }

        /// <summary>
        /// Write a single bit from a DB with the specified index.
        /// <para>中文：写单个位。bitAdr 必须在 0-7 之间，否则抛出 InvalidAddressException。</para>
        /// </summary>
        /// <param name="dataType">Data type of the memory area, can be DB, Timer, Counter, Merker(Memory), Input, Output.</param>
        /// <param name="db">Address of the memory area (if you want to read DB1, this is set to 1). This must be set also for other memory area types: counters, timers,etc.</param>
        /// <param name="startByteAdr">Start byte address. If you want to write DB1.DBW200, this is 200.</param>
        /// <param name="bitAdr">The address of the bit. (0-7)</param>
        /// <param name="value">Bytes to write. If more than 200, multiple requests will be made.</param>
        public void WriteBit(DataType dataType, int db, int startByteAdr, int bitAdr, bool value)
        {
            if (bitAdr < 0 || bitAdr > 7)
                throw new InvalidAddressException(string.Format("Addressing Error: You can only reference bitwise locations 0-7. Address {0} is invalid", bitAdr));

            WriteBitWithASingleRequest(dataType, db, startByteAdr, bitAdr, value);
        }

        /// <summary>
        /// Write a single bit to a DB with the specified index.
        /// <para>中文：以 0/1 形式写单个位，值只允许 0 或 1，内部转换为 bool 后调用重载。</para>
        /// </summary>
        /// <param name="dataType">Data type of the memory area, can be DB, Timer, Counter, Merker(Memory), Input, Output.</param>
        /// <param name="db">Address of the memory area (if you want to write DB1, this is set to 1). This must be set also for other memory area types: counters, timers,etc.</param>
        /// <param name="startByteAdr">Start byte address. If you want to write DB1.DBW200, this is 200.</param>
        /// <param name="bitAdr">The address of the bit. (0-7)</param>
        /// <param name="value">Value to write (0 or 1).</param>
        public void WriteBit(DataType dataType, int db, int startByteAdr, int bitAdr, int value)
        {
            if (value < 0 || value > 1)
                throw new ArgumentException("Value must be 0 or 1", nameof(value));

            WriteBit(dataType, db, startByteAdr, bitAdr, value == 1);
        }

        /// <summary>
        /// Takes in input an object and tries to parse it to an array of values. This can be used to write many data, all of the same type.
        /// You must specify the memory area type, memory are address, byte start address and bytes count.
        /// If the read was not successful, check LastErrorCode or LastErrorString.
        /// <para>中文：通用写入口。bitAdr 为 -1（默认）时按普通数据写，值为 bool/int/数组等由 Serialization 序列化；</para>
        /// <para>bitAdr >= 0 时按位写，此时 value 必须是 bool 或 0/1 的 int。</para>
        /// </summary>
        /// <param name="dataType">Data type of the memory area, can be DB, Timer, Counter, Merker(Memory), Input, Output.</param>
        /// <param name="db">Address of the memory area (if you want to read DB1, this is set to 1). This must be set also for other memory area types: counters, timers,etc.</param>
        /// <param name="startByteAdr">Start byte address. If you want to read DB1.DBW200, this is 200.</param>
        /// <param name="value">Bytes to write. The lenght of this parameter can't be higher than 200. If you need more, use recursion.</param>
        /// <param name="bitAdr">The address of the bit. (0-7)</param>
        public void Write(DataType dataType, int db, int startByteAdr, object value, int bitAdr = -1)
        {
            if (bitAdr != -1)
            {
                //Must be writing a bit value as bitAdr is specified
                if (value is bool boolean)
                {
                    WriteBit(dataType, db, startByteAdr, bitAdr, boolean);
                }
                else if (value is int intValue)
                {
                    if (intValue < 0 || intValue > 7)
                        throw new ArgumentOutOfRangeException(
                            string.Format(
                                "Addressing Error: You can only reference bitwise locations 0-7. Address {0} is invalid",
                                bitAdr), nameof(bitAdr));

                    WriteBit(dataType, db, startByteAdr, bitAdr, intValue == 1);
                }
                else
                    throw new ArgumentException("Value must be a bool or an int to write a bit", nameof(value));
            }
            else WriteBytes(dataType, db, startByteAdr, Serialization.SerializeValue(value));
        }

        /// <summary>
        /// Writes a single variable from the PLC, takes in input strings like "DB1.DBX0.0", "DB20.DBD200", "MB20", "T45", etc.
        /// If the write was not successful, check LastErrorCode LastErrorString.
        /// <para>中文：按地址字符串写入单个变量，地址解析规则与 Read(string) 相同。</para>
        /// </summary>
        /// <param name="variable">Input strings like "DB1.DBX0.0", "DB20.DBD200", "MB20", "T45", etc.</param>
        /// <param name="value">Value to be written to the PLC</param>
        public void Write(string variable, object value)
        {
            var adr = new PLCAddress(variable);
            Write(adr.DataType, adr.DbNumber, adr.StartByte, value, adr.BitNumber);
        }

        /// <summary>
        /// Writes a C# struct to a DB in the PLC
        /// <para>中文：把 C# 结构体按字段布局序列化成字节后写入 DB（内部同步等待异步实现完成）。</para>
        /// </summary>
        /// <param name="structValue">The struct to be written</param>
        /// <param name="db">Db address</param>
        /// <param name="startByteAdr">Start bytes on the PLC</param>
        public void WriteStruct(object structValue, int db, int startByteAdr = 0)
        {
            WriteStructAsync(structValue, db, startByteAdr).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Writes a C# class to a DB in the PLC
        /// <para>中文：把 C# 类实例按可写属性布局序列化成字节后写入 DB。</para>
        /// </summary>
        /// <param name="classValue">The class to be written</param>
        /// <param name="db">Db address</param>
        /// <param name="startByteAdr">Start bytes on the PLC</param>
        public void WriteClass(object classValue, int db, int startByteAdr = 0)
        {
            WriteClassAsync(classValue, db, startByteAdr).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 单次读请求：拼装 19 字节报文头 + 12 字节读参数，发送后校验响应并把数据拷贝到 buffer。
        /// 响应报文前 18 字节为头（12 字节 S7 头 + 2 字节参数头 + 4 字节结果头），数据从下标 18 开始。
        /// </summary>
        /// <param name="dataType">内存区类型（DB/Input/Output/Memory/Timer/Counter）。</param>
        /// <param name="db">区域编号，读 DB1 时传 1。</param>
        /// <param name="startByteAdr">起始字节偏移。</param>
        /// <param name="buffer">接收数据的缓冲区。</param>
        /// <param name="offset">写入 buffer 的起始位置。</param>
        /// <param name="count">本次读取的字节数。</param>
        /// <exception cref="PlcException">任何异常都会包装成 ErrorCode.ReadData。</exception>
        private void ReadBytesWithSingleRequest(DataType dataType, int db, int startByteAdr, byte[] buffer, int offset, int count)
        {
            try
            {
                // 处理流程：1) 拼装 S7 读请求报文 2) 发送 3) 接收响应 4) 校验响应 5) 解析数据
                //1.拼接报文
                // first create the header
                int packageSize = 19 + 12; // 19 header + 12 for 1 request
                var package = new System.IO.MemoryStream(packageSize);
                BuildHeaderPackage(package);
                // package.Add(0x02);  // datenart
                BuildReadDataRequestPackage(package, dataType, db, startByteAdr, count);

                var dataToSend = package.ToArray();

                //2.发送报文
                //3.接收报文
                var s7data = RequestTsdu(dataToSend);

                //4.验证报文
                AssertReadResponse(s7data, count);

                //5.解析报文
                Array.Copy(s7data, 18, buffer, offset, count);
            }
            catch (Exception exc)
            {
                throw new PlcException(ErrorCode.ReadData, exc);
            }
        }

        /// <summary>
        /// Write DataItem(s) to the PLC. Throws an exception if the response is invalid
        /// or when the PLC reports errors for item(s) written.
        /// <para>中文：一次请求写入多个 DataItem（S7 多变量写，功能码 0x05），</para>
        /// <para>若 PLC 对某些项返回错误，会汇总成 AggregateException 抛出。</para>
        /// </summary>
        /// <param name="dataItems">The DataItem(s) to write to the PLC.</param>
        public void Write(params DataItem[] dataItems)
        {
            AssertPduSizeForWrite(dataItems);

            var message = new ByteArray();
            var length = S7WriteMultiple.CreateRequest(message, dataItems);
            var response = RequestTsdu(message.Array, 0, length);

            S7WriteMultiple.ParseResponse(response, response.Length, dataItems);
        }

        /// <summary>单次写字节请求：拼装报文、发送，并校验 PLC 返回码。</summary>
        /// <param name="dataType">内存区类型。</param>
        /// <param name="db">区域编号。</param>
        /// <param name="startByteAdr">起始字节偏移。</param>
        /// <param name="value">源数据缓冲区。</param>
        /// <param name="dataOffset">从 value 的第几字节开始发送。</param>
        /// <param name="count">发送的字节数。</param>
        /// <exception cref="PlcException">任何异常都会包装成 ErrorCode.WriteData。</exception>
        private void WriteBytesWithASingleRequest(DataType dataType, int db, int startByteAdr, byte[] value, int dataOffset, int count)
        {
            try
            {
                var dataToSend = BuildWriteBytesPackage(dataType, db, startByteAdr, value, dataOffset, count);
                var s7data = RequestTsdu(dataToSend);

                ValidateResponseCode((ReadWriteErrorCode)s7data[14]);
            }
            catch (Exception exc)
            {
                throw new PlcException(ErrorCode.WriteData, exc);
            }
        }

        /// <summary>
        /// 拼装“写字节”S7 报文（功能码 0x05 Write Var）。
        /// 整体结构：TPKT(4) + COTP DT(3) + S7 头(10) + 参数区(14) + 数据区(count+4)。
        /// 参数区：功能码 1 + 项数 1 + Item 头 12（含区域类型、DB 号、位偏移）。
        /// </summary>
        /// <param name="dataType">内存区类型，写入报文中的区域标识字节。</param>
        /// <param name="db">DB 编号（非 DB 区域通常为 0）。</param>
        /// <param name="startByteAdr">起始字节偏移，实际按 位偏移 = startByteAdr * 8 编码。</param>
        /// <param name="value">待写入的数据缓冲区。</param>
        /// <param name="dataOffset">从 value 的第几字节开始取数据。</param>
        /// <param name="count">本次写入的字节数。</param>
        /// <returns>完整的可发送报文。</returns>
        private byte[] BuildWriteBytesPackage(DataType dataType, int db, int startByteAdr, byte[] value, int dataOffset, int count)
        {
            int varCount = count;
            // first create the header
            int packageSize = 35 + varCount;
            var package = new MemoryStream(new byte[packageSize]);

            package.WriteByte(3);
            package.WriteByte(0);
            //complete package size
            package.WriteByteArray(Int.ToByteArray((short)packageSize));
            package.WriteByteArray(new byte[] { 2, 0xf0, 0x80, 0x32, 1, 0, 0 });
            package.WriteByteArray(Word.ToByteArray((ushort)(varCount - 1)));
            package.WriteByteArray(new byte[] { 0, 0x0e });
            package.WriteByteArray(Word.ToByteArray((ushort)(varCount + 4)));
            package.WriteByteArray(new byte[] { 0x05, 0x01, 0x12, 0x0a, 0x10, 0x02 });
            package.WriteByteArray(Word.ToByteArray((ushort)varCount));
            package.WriteByteArray(Word.ToByteArray((ushort)(db)));
            package.WriteByte((byte)dataType);
            var overflow = (int)(startByteAdr * 8 / 0xffffU); // handles words with address bigger than 8191
            package.WriteByte((byte)overflow);
            package.WriteByteArray(Word.ToByteArray((ushort)(startByteAdr * 8)));
            package.WriteByteArray(new byte[] { 0, 4 });
            package.WriteByteArray(Word.ToByteArray((ushort)(varCount * 8)));

            // now join the header and the data
            package.Write(value, dataOffset, count);

            return package.ToArray();
        }

        /// <summary>
        /// 拼装“写单个位”S7 报文。与写字节的区别：传输类型为 Bit(0x01)，
        /// 位偏移 = startByteAdr * 8 + bitAdr，数据区长度为 3（返回码 + 位长 + 1 字节值）。
        /// </summary>
        /// <param name="dataType">内存区类型。</param>
        /// <param name="db">DB 编号。</param>
        /// <param name="startByteAdr">起始字节偏移。</param>
        /// <param name="bitValue">要写入的位值。</param>
        /// <param name="bitAdr">位号（0-7）。</param>
        /// <returns>完整的可发送报文。</returns>
        private byte[] BuildWriteBitPackage(DataType dataType, int db, int startByteAdr, bool bitValue, int bitAdr)
        {
            var value = new[] { bitValue ? (byte)1 : (byte)0 };
            int varCount = 1;
            // first create the header
            int packageSize = 35 + varCount;
            var package = new MemoryStream(new byte[packageSize]);

            package.WriteByte(3);
            package.WriteByte(0);
            //complete package size
            package.WriteByteArray(Int.ToByteArray((short)packageSize));
            package.WriteByteArray(new byte[] { 2, 0xf0, 0x80, 0x32, 1, 0, 0 });
            package.WriteByteArray(Word.ToByteArray((ushort)(varCount - 1)));
            package.WriteByteArray(new byte[] { 0, 0x0e });
            package.WriteByteArray(Word.ToByteArray((ushort)(varCount + 4)));
            package.WriteByteArray(new byte[] { 0x05, 0x01, 0x12, 0x0a, 0x10, 0x01 }); //ending 0x01 is used for writing a sinlge bit
            package.WriteByteArray(Word.ToByteArray((ushort)varCount));
            package.WriteByteArray(Word.ToByteArray((ushort)(db)));
            package.WriteByte((byte)dataType);
            var overflow = (int)(startByteAdr * 8 / 0xffffU); // handles words with address bigger than 8191
            package.WriteByte((byte)overflow);
            package.WriteByteArray(Word.ToByteArray((ushort)(startByteAdr * 8 + bitAdr)));
            package.WriteByteArray(new byte[] { 0, 0x03 }); //ending 0x03 is used for writing a sinlge bit
            package.WriteByteArray(Word.ToByteArray((ushort)(varCount)));

            // now join the header and the data
            package.WriteByteArray(value);

            return package.ToArray();
        }


        /// <summary>单次写位请求：拼装报文、发送并校验 PLC 返回码。</summary>
        /// <param name="dataType">内存区类型。</param>
        /// <param name="db">DB 编号。</param>
        /// <param name="startByteAdr">起始字节偏移。</param>
        /// <param name="bitAdr">位号（0-7）。</param>
        /// <param name="bitValue">要写入的位值。</param>
        /// <exception cref="PlcException">任何异常都会包装成 ErrorCode.WriteData。</exception>
        private void WriteBitWithASingleRequest(DataType dataType, int db, int startByteAdr, int bitAdr, bool bitValue)
        {
            try
            {
                var dataToSend = BuildWriteBitPackage(dataType, db, startByteAdr, bitValue, bitAdr);
                var s7data = RequestTsdu(dataToSend);

                ValidateResponseCode((ReadWriteErrorCode)s7data[14]);
            }
            catch (Exception exc)
            {
                throw new PlcException(ErrorCode.WriteData, exc);
            }
        }

        /// <summary>
        /// Reads multiple vars in a single request.
        /// You have to create and pass a list of DataItems and you obtain in response the same list with the values.
        /// Values are stored in the property "Value" of the dataItem and are already converted.
        /// If you don't want the conversion, just create a dataItem of bytes.
        /// The number of DataItems as well as the total size of the requested data can not exceed a certain limit (protocol restriction).
        /// <para>中文：一次请求读取多个变量（S7 多变量读），结果直接写回每个 DataItem 的 Value 属性。</para>
        /// <para>变量个数与总字节数受 PDU 限制，超过 MaxPDUSize 会在发送前抛出异常。</para>
        /// </summary>
        /// <param name="dataItems">List of dataitems that contains the list of variables that must be read.</param>
        public void ReadMultipleVars(List<DataItem> dataItems)
        {
            AssertPduSizeForRead(dataItems);

            try
            {
                // first create the header
                int packageSize = 19 + (dataItems.Count * 12);
                var package = new System.IO.MemoryStream(packageSize);
                BuildHeaderPackage(package, dataItems.Count);
                // package.Add(0x02);  // datenart
                foreach (var dataItem in dataItems)
                {
                    BuildReadDataRequestPackage(package, dataItem.DataType, dataItem.DB, dataItem.StartByteAdr, VarTypeToByteLength(dataItem.VarType, dataItem.Count));
                }

                var dataToSend = package.ToArray();
                var s7data = RequestTsdu(dataToSend);

                ValidateResponseCode((ReadWriteErrorCode)s7data[14]);

                ParseDataIntoDataItems(s7data, dataItems);
            }
            catch (Exception exc)
            {
                throw new PlcException(ErrorCode.ReadData, exc);
            }
        }

        /// <summary>发送整段报文并接收 TSDU 响应的简便重载。</summary>
        /// <param name="requestData">完整报文。</param>
        /// <returns>PLC 的 S7 响应报文。</returns>
        private byte[] RequestTsdu(byte[] requestData) => RequestTsdu(requestData, 0, requestData.Length);

        /// <summary>取当前网络流（未连接则抛异常）后发送报文并接收 TSDU 响应。</summary>
        /// <param name="requestData">报文缓冲区。</param>
        /// <param name="offset">发送起始偏移。</param>
        /// <param name="length">发送字节数。</param>
        /// <returns>PLC 的 S7 响应报文。</returns>
        private byte[] RequestTsdu(byte[] requestData, int offset, int length)
        {
            var stream = GetStreamIfAvailable();
            return NoLockRequestTsdu(stream, requestData, offset, length);
        }


        /// <summary>
        /// 同步收发核心实现（不加锁）：发送报文后阻塞等待完整 TSDU 响应。
        /// 通过注册取消回调，在取消时关闭连接以打断阻塞的读取；报文非法时也会关闭连接。
        /// </summary>
        /// <param name="stream">网络流。</param>
        /// <param name="requestData">报文缓冲区。</param>
        /// <param name="offset">发送起始偏移。</param>
        /// <param name="length">发送字节数。</param>
        /// <param name="cancellationToken">取消令牌，取消时通过 Close() 中断等待。</param>
        /// <returns>PLC 的 S7 响应报文。</returns>
        private byte[] NoLockRequestTsdu(Stream stream, byte[] requestData, int offset, int length,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                var closeOnCancellation = cancellationToken.Register(Close);
                using (closeOnCancellation)
                {
                    stream.Write(requestData, offset, length);
                    return COTP.TSDU.ReadSync(stream);
                }
            }
            catch (Exception exc)
            {
                if (exc is TPDUInvalidException || exc is TPKTInvalidException)
                {
                    Close();
                }
                throw;
            }
        }
    }
}
