using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using xbd.s7netplus.Internal;
using xbd.s7netplus.Protocol;
using xbd.s7netplus.Types;


namespace xbd.s7netplus
{
    /// <summary>
    /// Creates an instance of xbd.s7netplus driver
    /// <para>中文说明：Plc 是库对外的唯一入口，封装了 TCP 连接、COTP 连接建立（TSAP 协商）、
    /// S7 通信参数协商（PDU 大小）以及按内存区（DB/M/I/Q/T/C）读写数据。</para>
    /// <para>本类用 partial 拆成多个文件：PLC.cs（字段/属性/构造/公共校验）、PlcSynchronous.cs（同步读写）、
    /// PlcAsynchronous.cs（异步读写）、PLCHelpers.cs（S7 报文拼装与解析）。</para>
    /// <para>线程安全：同步接口不加锁，调用方需自行串行化；异步接口通过 TaskQueue 把请求排队，
    /// 保证同一时刻只有一个请求在等待 PLC 响应（S7 协议本身不支持请求/响应交叠）。</para>
    /// </summary>
    public partial class Plc : IDisposable
    {
        /// <summary>
        /// The default port for the S7 protocol.
        /// <para>中文：S7 协议默认端口 102（ISO-on-TCP / RFC1006）。</para>
        /// </summary>
        public const int DefaultPort = 102;

        /// <summary>
        /// The default timeout (in milliseconds) used for <see cref="P:ReadTimeout"/> and <see cref="P:WriteTimeout"/>.
        /// <para>中文：读写超时默认值 2000 毫秒。</para>
        /// </summary>
        public const int DefaultTimeout = 2000;

        // 请求队列：把并发的异步请求串行化，保证同一时刻只有一个请求在等待 PLC 响应，
        // 避免两个请求的响应报文互相串包（S7 协议不支持多请求并行）。
        private readonly TaskQueue queue = new TaskQueue();

        // TCP 连接对象。Close() 之后会被置 null，因为 TcpClient 关闭后不能再次使用。
        //TCP connection to device
        private TcpClient tcpClient;
        private NetworkStream _stream;

        // 读超时/写超时（毫秒），默认 2000ms，连接建立后写入 TcpClient 的 ReceiveTimeout/SendTimeout。
        private int readTimeout = DefaultTimeout; // default no timeout
        private int writeTimeout = DefaultTimeout; // default no timeout

        /// <summary>
        /// IP address of the PLC
        /// <para>中文：PLC 的 IP 地址，构造时传入，之后只读。</para>
        /// </summary>
        public string IP { get; }

        /// <summary>
        /// PORT Number of the PLC, default is 102
        /// <para>中文：PLC 的 TCP 端口，默认 102。</para>
        /// </summary>
        public int Port { get; }

        /// <summary>
        /// The TSAP addresses used during the connection request.
        /// <para>中文：COTP 连接请求中使用的本地/远端 TSAP 地址对；通常由 rack 和 slot 自动推导。</para>
        /// </summary>
        public TsapPair TsapPair { get; set; }

        /// <summary>
        /// CPU type of the PLC
        /// <para>中文：PLC 的 CPU 型号，用于选择默认 TSAP 以及部分兼容性处理。</para>
        /// </summary>
        public CpuType CPU { get; }

        /// <summary>
        /// Rack of the PLC
        /// <para>中文：机架号（0-15），参与计算远端 TSAP。</para>
        /// </summary>
        public Int16 Rack { get; }

        /// <summary>
        /// Slot of the CPU of the PLC
        /// <para>中文：CPU 所在槽号（0-15）。S7-300/400 常见为 2，S7-1200/1500 常见为 0 或 1。</para>
        /// </summary>
        public Int16 Slot { get; }

        /// <summary>
        /// Max PDU size this cpu supports
        /// <para>中文：PLC 在通信参数协商（Setup Communication）中答复的最大 PDU 长度，
        /// 决定单次请求能读写多少字节；构造时先置 240，连接成功后由协商结果覆盖。</para>
        /// </summary>
        public int MaxPDUSize { get; private set; }

        /// <summary>Gets or sets the amount of time that a read operation blocks waiting for data from PLC.</summary>
        /// <para>中文：读取超时（毫秒）。赋值时会同步写到 TcpClient.ReceiveTimeout；</para>
        /// <para>若当前未连接（tcpClient 为 null）则只记录值，待连接建立后生效。</para>
        /// <returns>A <see cref="T:System.Int32" /> that specifies the amount of time, in milliseconds, that will elapse before a read operation fails. The default value, <see cref="F:System.Threading.Timeout.Infinite" />, specifies that the read operation does not time out.</returns>
        public int ReadTimeout
        {
            get => readTimeout;
            set
            {
                readTimeout = value;
                if (tcpClient != null) tcpClient.ReceiveTimeout = readTimeout;
            }
        }

        /// <summary>Gets or sets the amount of time that a write operation blocks waiting for data to PLC. </summary>
        /// <para>中文：写入超时（毫秒）。赋值时同步写到 TcpClient.SendTimeout。</para>
        /// <returns>A <see cref="T:System.Int32" /> that specifies the amount of time, in milliseconds, that will elapse before a write operation fails. The default value, <see cref="F:System.Threading.Timeout.Infinite" />, specifies that the write operation does not time out.</returns>
        public int WriteTimeout
        {
            get => writeTimeout;
            set
            {
                writeTimeout = value;

                if (tcpClient != null)
                    tcpClient.SendTimeout = writeTimeout;
            }
        }

        /// <summary>
        /// Gets a value indicating whether a connection to the PLC has been established.
        /// <para>中文：连接状态。注意该值只反映最近一次 IO 操作时 socket 的状态，
        /// 不能作为可靠的“当前是否在线”判断；断线后应捕获异常并重连。</para>
        /// </summary>
        /// <remarks>
        /// The <see cref="IsConnected"/> property gets the connection state of the Client socket as
        /// of the last I/O operation. When it returns <c>false</c>, the Client socket was either
        /// never  connected, or is no longer connected.
        ///
        /// <para>
        /// Because the <see cref="IsConnected"/> property only reflects the state of the connection
        /// as of the most recent operation, you should attempt to send or receive a message to
        /// determine the current state. After the message send fails, this property no longer
        /// returns <c>true</c>. Note that this behavior is by design. You cannot reliably test the
        /// state of the connection because, in the time between the test and a send/receive, the
        /// connection could have been lost. Your code should assume the socket is connected, and
        /// gracefully handle failed transmissions.
        /// </para>
        /// </remarks>
        public bool IsConnected => tcpClient?.Connected ?? false;

        /// <summary>
        /// Creates a PLC object with all the parameters needed for connections.
        /// For S7-1200 and S7-1500, the default is rack = 0 and slot = 0.
        /// You need slot > 0 if you are connecting to external ethernet card (CP).
        /// For S7-300 and S7-400 the default is rack = 0 and slot = 2.
        /// </summary>
        /// <param name="cpu">CpuType of the PLC (select from the enum)</param>
        /// <param name="ip">Ip address of the PLC</param>
        /// <param name="rack">rack of the PLC, usually it's 0, but check in the hardware configuration of Step7 or TIA portal</param>
        /// <param name="slot">slot of the CPU of the PLC, usually it's 2 for S7300-S7400, 0 for S7-1200 and S7-1500.
        ///  If you use an external ethernet card, this must be set accordingly.</param>
        public Plc(CpuType cpu, string ip, Int16 rack, Int16 slot)
            : this(cpu, ip, DefaultPort, rack, slot)
        {
        }

        /// <summary>
        /// Creates a PLC object with all the parameters needed for connections.
        /// For S7-1200 and S7-1500, the default is rack = 0 and slot = 0.
        /// You need slot > 0 if you are connecting to external ethernet card (CP).
        /// For S7-300 and S7-400 the default is rack = 0 and slot = 2.
        /// </summary>
        /// <param name="cpu">CpuType of the PLC (select from the enum)</param>
        /// <param name="ip">Ip address of the PLC</param>
        /// <param name="port">Port number used for the connection, default 102.</param>
        /// <param name="rack">rack of the PLC, usually it's 0, but check in the hardware configuration of Step7 or TIA portal</param>
        /// <param name="slot">slot of the CPU of the PLC, usually it's 2 for S7300-S7400, 0 for S7-1200 and S7-1500.
        ///  If you use an external ethernet card, this must be set accordingly.</param>
        public Plc(CpuType cpu, string ip, int port, Int16 rack, Int16 slot)
            : this(ip, port, TsapPair.GetDefaultTsapPair(cpu, rack, slot))
        {
            if (!Enum.IsDefined(typeof(CpuType), cpu))
                throw new ArgumentException(
                    $"The value of argument '{nameof(cpu)}' ({cpu}) is invalid for Enum type '{typeof(CpuType).Name}'.",
                    nameof(cpu));

            CPU = cpu;
            Rack = rack;
            Slot = slot;
        }

        /// <summary>
        /// Creates a PLC object with all the parameters needed for connections.
        /// For S7-1200 and S7-1500, the default is rack = 0 and slot = 0.
        /// You need slot > 0 if you are connecting to external ethernet card (CP).
        /// For S7-300 and S7-400 the default is rack = 0 and slot = 2.
        /// </summary>
        /// <param name="ip">Ip address of the PLC</param>
        /// <param name="tsapPair">The TSAP addresses used for the connection request.</param>
        public Plc(string ip, TsapPair tsapPair) : this(ip, DefaultPort, tsapPair)
        {
        }

        /// <summary>
        /// Creates a PLC object with all the parameters needed for connections. Use this constructor
        /// if you want to manually override the TSAP addresses used during the connection request.
        /// </summary>
        /// <param name="ip">Ip address of the PLC</param>
        /// <param name="port">Port number used for the connection, default 102.</param>
        /// <param name="tsapPair">The TSAP addresses used for the connection request.</param>
        public Plc(string ip, int port, TsapPair tsapPair)
        {
            if (string.IsNullOrEmpty(ip))
                throw new ArgumentException("IP address must valid.", nameof(ip));

            IP = ip;
            Port = port;
            MaxPDUSize = 240;
            TsapPair = tsapPair;
        }

        /// <summary>
        /// Close connection to PLC
        /// <para>中文：关闭与 PLC 的连接。TcpClient 关闭后不可复用，因此同时置为 null，
        /// 下次使用前必须重新 Open/OpenAsync。</para>
        /// </summary>
        public void Close()
        {
            if (tcpClient != null)
            {
                if (tcpClient.Connected) tcpClient.Close();
                tcpClient = null; // Can not reuse TcpClient once connection gets closed.
            }
        }

        /// <summary>
        /// 读取前的 PDU 长度校验：按 S7 协议估算一次读请求/响应所占字节数，超过 MaxPDUSize 直接抛异常。
        /// 请求侧：19 字节报文头 + 每个数据项 12 字节参数；
        /// 响应侧：14 字节报文头 + 每个数据项 4 字节结果头 + 实际数据（奇数长度补 1 字节对齐）。
        /// </summary>
        /// <param name="dataItems">待读取的数据项集合，Count 即一次请求中的变量个数。</param>
        /// <exception cref="Exception">估算的请求或响应长度超过 MaxPDUSize 时抛出。</exception>
        private void AssertPduSizeForRead(ICollection<DataItem> dataItems)
        {
            // send request limit: 19 bytes of header data, 12 bytes of parameter data for each dataItem
            var requiredRequestSize = 19 + dataItems.Count * 12;
            if (requiredRequestSize > MaxPDUSize) throw new Exception($"Too many vars requested for read. Request size ({requiredRequestSize}) is larger than protocol limit ({MaxPDUSize}).");

            // response limit: 14 bytes of header data, 4 bytes of result data for each dataItem and the actual data
            var requiredResponseSize = GetDataLength(dataItems) + dataItems.Count * 4 + 14;
            if (requiredResponseSize > MaxPDUSize) throw new Exception($"Too much data requested for read. Response size ({requiredResponseSize}) is larger than protocol limit ({MaxPDUSize}).");
        }

        /// <summary>
        /// 写入前的 PDU 长度校验：估算写请求占用的字节数，超过 MaxPDUSize 直接抛异常。
        /// 请求侧：12 字节报文头 + 每个数据项 18 字节（含数据区头部）。
        /// </summary>
        /// <param name="dataItems">待写入的数据项集合。</param>
        /// <exception cref="Exception">变量过多或数据量过大时抛出。</exception>
        private void AssertPduSizeForWrite(ICollection<DataItem> dataItems)
        {
            // 12 bytes of header data, 18 bytes of parameter data for each dataItem
            if (dataItems.Count * 18 + 12 > MaxPDUSize) throw new Exception("Too many vars supplied for write");

            // 12 bytes of header data, 16 bytes of data for each dataItem and the actual data
            if (GetDataLength(dataItems) + dataItems.Count * 16 + 12 > MaxPDUSize)
                throw new Exception("Too much data supplied for write");
        }

        /// <summary>把当前配置的读写超时应用到 TcpClient 上；未创建连接时直接返回。</summary>
        private void ConfigureConnection()
        {
            if (tcpClient == null)
            {
                return;
            }

            tcpClient.ReceiveTimeout = ReadTimeout;
            tcpClient.SendTimeout = WriteTimeout;
        }

        /// <summary>计算一组数据项实际占用的总字节数，奇数长度按 S7 规则补 1 字节对齐。</summary>
        /// <param name="dataItems">数据项集合。</param>
        /// <returns>对齐后的总字节数。</returns>
        private int GetDataLength(IEnumerable<DataItem> dataItems)
        {
            // Odd length variables are 0-padded
            return dataItems.Select(di => VarTypeToByteLength(di.VarType, di.Count))
                .Sum(len => (len & 1) == 1 ? len + 1 : len);
        }

        /// <summary>
        /// 校验读响应报文是否完整：长度至少 15 字节，第 14 字节（下标 14）为返回码，
        /// 且总长度需满足 dataLength + 18（12 字节报文头 + 2 字节参数头 + 4 字节结果头）。
        /// </summary>
        /// <param name="s7Data">从 PLC 收到的完整 S7 报文。</param>
        /// <param name="dataLength">本次期望读取的数据字节数。</param>
        /// <exception cref="PlcException">报文为空、长度不足或返回码非成功时抛出。</exception>
        private static void AssertReadResponse(byte[] s7Data, int dataLength)
        {
            //验证报文
            var expectedLength = dataLength + 18;

            PlcException NotEnoughBytes() =>
                new PlcException(ErrorCode.WrongNumberReceivedBytes,
                    $"Received {s7Data.Length} bytes: '{BitConverter.ToString(s7Data)}', expected {expectedLength} bytes.")
            ;

            if (s7Data == null)
                throw new PlcException(ErrorCode.WrongNumberReceivedBytes, "No s7Data received.");

            if (s7Data.Length < 15) throw NotEnoughBytes();

            ValidateResponseCode((ReadWriteErrorCode)s7Data[14]);

            if (s7Data.Length < expectedLength) throw NotEnoughBytes();
        }

        /// <summary>
        /// 把 S7 读/写响应中的返回码翻译成可读异常。0xFF 表示成功；其余按错误码抛出带说明的异常。
        /// </summary>
        /// <param name="statusCode">响应报文中的返回码，通常取 s7data[14]。</param>
        /// <exception cref="Exception">返回码表示失败或为未知值时抛出，消息中包含具体错误原因。</exception>
        internal static void ValidateResponseCode(ReadWriteErrorCode statusCode)
        {
            switch (statusCode)
            {
                case ReadWriteErrorCode.ObjectDoesNotExist:
                    throw new Exception("Received error from PLC: Object does not exist.");
                case ReadWriteErrorCode.DataTypeInconsistent:
                    throw new Exception("Received error from PLC: Data type inconsistent.");
                case ReadWriteErrorCode.DataTypeNotSupported:
                    throw new Exception("Received error from PLC: Data type not supported.");
                case ReadWriteErrorCode.AccessingObjectNotAllowed:
                    throw new Exception("Received error from PLC: Accessing object not allowed.");
                case ReadWriteErrorCode.AddressOutOfRange:
                    throw new Exception("Received error from PLC: Address out of range.");
                case ReadWriteErrorCode.HardwareFault:
                    throw new Exception("Received error from PLC: Hardware fault.");
                case ReadWriteErrorCode.Success:
                    break;
                default:
                    throw new Exception($"Invalid response from PLC: statusCode={(byte)statusCode}.");
            }
        }

        /// <summary>取得当前网络流；若尚未连接（_stream 为 null）则抛出 PlcException(ConnectionError)。</summary>
        /// <returns>可读写的网络流。</returns>
        /// <exception cref="PlcException">未连接时抛出。</exception>
        private Stream GetStreamIfAvailable()
        {
            if (_stream == null)
            {
                throw new PlcException(ErrorCode.ConnectionError, "Plc is not connected");
            }

            return _stream;
        }

        #region IDisposable Support
        private bool disposedValue = false; // To detect redundant calls

        /// <summary>
        /// Dispose Plc Object
        /// </summary>
        /// <param name="disposing"></param>
        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    Close();
                }

                // TODO: free unmanaged resources (unmanaged objects) and override a finalizer below.
                // TODO: set large fields to null.

                disposedValue = true;
            }
        }

        // TODO: override a finalizer only if Dispose(bool disposing) above has code to free unmanaged resources.
        // ~Plc() {
        //   // Do not change this code. Put cleanup code in Dispose(bool disposing) above.
        //   Dispose(false);
        // }

        // This code added to correctly implement the disposable pattern.
        void IDisposable.Dispose()
        {
            // Do not change this code. Put cleanup code in Dispose(bool disposing) above.
            Dispose(true);
            // TODO: uncomment the following line if the finalizer is overridden above.
            // GC.SuppressFinalize(this);
        }
        #endregion

    }
}
