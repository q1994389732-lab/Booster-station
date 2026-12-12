using xbd.s7netplus.Helper;
using xbd.s7netplus.Protocol.S7;
using xbd.s7netplus.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using DateTime = xbd.s7netplus.Types.DateTime;

namespace xbd.s7netplus
{
    public partial class Plc
    {
        /// <summary>
        /// Creates the header to read bytes from the PLC
        /// <para>中文：拼装 19 字节的 S7 请求报文头（读写请求共用）。布局依次为：</para>
        /// <para>TPKT: 版本 0x03 + 保留 0x00 + 总长度(2 字节，大端)；COTP: 0x02 + 0xF0(DT) + 0x80(EOT)；</para>
        /// <para>S7: 协议 ID 0x32 + ROSCTR 0x01(Job) + 冗余标识(2) + PDU 参考号(2) + 参数区长度(2) + 数据区长度(2) + 错误类/码(2)。</para>
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="amount"></param>
        /// <returns></returns>
        private static void BuildHeaderPackage(System.IO.MemoryStream stream, int amount = 1)
        {
            //header size = 19 bytes
            stream.WriteByteArray(new byte[] { 0x03, 0x00 }); // TPKT：版本 0x03 + 保留 0x00
            //complete package size
            stream.WriteByteArray(Types.Int.ToByteArray((short)(19 + (12 * amount))));
            stream.WriteByteArray(new byte[] { 0x02, 0xf0, 0x80, 0x32, 0x01, 0x00, 0x00, 0x00, 0x00 }); // COTP(0x02,0xF0 DT,0x80 EOT) + S7 协议ID 0x32 + Job 0x01 + 冗余标识 + PDU 参考号
            //data part size
            stream.WriteByteArray(Types.Word.ToByteArray((ushort)(2 + (amount * 12))));
            stream.WriteByteArray(new byte[] { 0x00, 0x00, 0x04 }); // 错误类 0x00 + 错误码 0x00 + 参数区长度 0x04
            //amount of requests
            stream.WriteByte((byte)amount);
        }

        /// <summary>
        /// Create the bytes-package to request data from the PLC. You have to specify the memory type (dataType),
        /// the address of the memory, the address of the byte and the bytes count.
        /// <para>中文：拼装单个读取项（12 字节）。布局：0x12(变量规格) + 0x0A(后续长度) + 0x10(寻址方式) +</para>
        /// <para>传输类型(Timer/Counter 用区域码，其它用 0x02) + 元素个数(2) + 区域编号/DB 号(2) +</para>
        /// <para>区域类型(1) + 位偏移高 3 位(1) + 位偏移低 16 位(2)。Timer/Counter 的偏移单位为“个”，其余为“位”。</para>
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="dataType">MemoryType (DB, Timer, Counter, etc.)</param>
        /// <param name="db">Address of the memory to be read</param>
        /// <param name="startByteAdr">Start address of the byte</param>
        /// <param name="count">Number of bytes to be read</param>
        /// <returns></returns>
        private static void BuildReadDataRequestPackage(System.IO.MemoryStream stream, DataType dataType, int db, int startByteAdr, int count = 1)
        {
            //single data req = 12
            stream.WriteByteArray(new byte[] { 0x12, 0x0a, 0x10 });
            switch (dataType)
            {
                case DataType.Timer:
                case DataType.Counter:
                    stream.WriteByte((byte)dataType);
                    break;
                default:
                    stream.WriteByte(0x02); // 传输类型 0x02 = BYTE/WORD/DWORD，按位寻址
                    break;
            }

            stream.WriteByteArray(Word.ToByteArray((ushort)(count)));
            stream.WriteByteArray(Word.ToByteArray((ushort)(db)));
            stream.WriteByte((byte)dataType);
            var overflow = (int)(startByteAdr * 8 / 0xffffU); // handles words with address bigger than 8191
            stream.WriteByte((byte)overflow);
            switch (dataType)
            {
                case DataType.Timer:
                case DataType.Counter:
                    stream.WriteByteArray(Types.Word.ToByteArray((ushort)(startByteAdr)));
                    break;
                default:
                    stream.WriteByteArray(Types.Word.ToByteArray((ushort)((startByteAdr) * 8)));
                    break;
            }
        }

        /// <summary>
        /// Given a S7 variable type (Bool, Word, DWord, etc.), it converts the bytes in the appropriate C# format.
        /// <para>中文：把 PLC 返回的原始字节按 varType 解码。varCount 为 1 时返回标量（如 ushort、float），</para>
        /// <para>大于 1 时返回对应类型的数组；Bit 类型结合 bitAdr 取位，或返回 BitArray。未知类型返回 null。</para>
        /// </summary>
        /// <param name="varType"></param>
        /// <param name="bytes"></param>
        /// <param name="varCount"></param>
        /// <param name="bitAdr"></param>
        /// <returns></returns>
        private object ParseBytes(VarType varType, byte[] bytes, int varCount, byte bitAdr = 0)
        {
            if (bytes == null || bytes.Length == 0)
                return null;

            switch (varType)
            {
                case VarType.Byte:
                    if (varCount == 1)
                        return bytes[0];
                    else
                        return bytes;
                case VarType.Word:
                    if (varCount == 1)
                        return Word.FromByteArray(bytes);
                    else
                        return Word.ToArray(bytes);
                case VarType.Int:
                    if (varCount == 1)
                        return Int.FromByteArray(bytes);
                    else
                        return Int.ToArray(bytes);
                case VarType.DWord:
                    if (varCount == 1)
                        return DWord.FromByteArray(bytes);
                    else
                        return DWord.ToArray(bytes);
                case VarType.DInt:
                    if (varCount == 1)
                        return DInt.FromByteArray(bytes);
                    else
                        return DInt.ToArray(bytes);
                case VarType.Real:
                    if (varCount == 1)
                        return Types.Real.FromByteArray(bytes);
                    else
                        return Types.Real.ToArray(bytes);
                case VarType.LReal:
                    if (varCount == 1)
                        return Types.LReal.FromByteArray(bytes);
                    else
                        return Types.LReal.ToArray(bytes);

                case VarType.String:
                    return Types.String.FromByteArray(bytes);
                case VarType.S7String:
                    return S7String.FromByteArray(bytes);
                case VarType.S7WString:
                    return S7WString.FromByteArray(bytes);

                case VarType.Timer:
                    if (varCount == 1)
                        return Timer.FromByteArray(bytes);
                    else
                        return Timer.ToArray(bytes);
                case VarType.Counter:
                    if (varCount == 1)
                        return Counter.FromByteArray(bytes);
                    else
                        return Counter.ToArray(bytes);
                case VarType.Bit:
                    if (varCount == 1)
                    {
                        if (bitAdr > 7)
                            return null;
                        else
                            return Bit.FromByte(bytes[0], bitAdr);
                    }
                    else
                    {
                        return Bit.ToBitArray(bytes, varCount);
                    }
                case VarType.DateTime:
                    if (varCount == 1)
                    {
                        return DateTime.FromByteArray(bytes);
                    }
                    else
                    {
                        return DateTime.ToArray(bytes);
                    }
                case VarType.DateTimeLong:
                    if (varCount == 1)
                    {
                        return DateTimeLong.FromByteArray(bytes);
                    }
                    else
                    {
                        return DateTimeLong.ToArray(bytes);
                    }
                default:
                    return null;
            }
        }

        /// <summary>
        /// Given a S7 <see cref="VarType"/> (Bool, Word, DWord, etc.), it returns how many bytes to read.
        /// <para>中文：把“元素个数”换算成“字节数”，是读写分包与报文长度计算的基础。规则：</para>
        /// <para>Bit 每 8 个占 1 字节；Byte/String 1 字节/元素；Word/Int/Timer/Counter 2 字节；</para>
        /// <para>DWord/DInt/Real 4 字节；LReal/DateTime 8 字节；DateTimeLong 12 字节；</para>
        /// <para>S7String 额外带 2 字节头并按偶数字节补齐，S7WString 每字符 2 字节且额外带 4 字节头。</para>
        /// </summary>
        /// <param name="varType"></param>
        /// <param name="varCount"></param>
        /// <returns>Byte lenght of variable</returns>
        internal static int VarTypeToByteLength(VarType varType, int varCount = 1)
        {
            switch (varType)
            {
                case VarType.Bit:
                    return (varCount + 7) / 8;
                case VarType.Byte:
                    return (varCount < 1) ? 1 : varCount;
                case VarType.String:
                    return varCount;
                case VarType.S7String:
                    return ((varCount + 2) & 1) == 1 ? (varCount + 3) : (varCount + 2);
                case VarType.S7WString:
                    return (varCount * 2) + 4;
                case VarType.Word:
                case VarType.Timer:
                case VarType.Int:
                case VarType.Counter:
                    return varCount * 2;
                case VarType.DWord:
                case VarType.DInt:
                case VarType.Real:
                    return varCount * 4;
                case VarType.LReal:
                case VarType.DateTime:
                    return varCount * 8;
                case VarType.DateTimeLong:
                    return varCount * 12;
                default:
                    return 0;
            }
        }

        /// <summary>
        /// 返回 S7 通信参数协商报文（Setup Communication，功能码 0xF0）。
        /// 关键字段：最后 2 字节 0x03 0xC0 表示请求 960 字节的 PDU（0x03C0）；
        /// 报文中的 0x00 0x03 0x00 0x03 为 3 个并行作业数。
        /// </summary>
        /// <returns>固定内容的协商请求报文。</returns>
        private byte[] GetS7ConnectionSetup()
        {
            return new byte[] {  3, 0, 0, 25, 2, 240, 128, 50, 1, 0, 0, 255, 255, 0, 8, 0, 0, 240, 0, 0, 3, 0, 3,
                    3, 192 // Use 960 PDU size
            };
        }

        /// <summary>
        /// 解析多变量读的响应，把每个数据项的值写回 DataItem.Value。
        /// 每项结构：返回码(1) + 传输类型(1) + 长度(2) + 数据；从下标 14 开始逐项推进，
        /// 返回码不是 0xFF 时抛 PlcException(WrongNumberReceivedBytes)。
        /// </summary>
        /// <param name="s7data">PLC 返回的完整 S7 报文。</param>
        /// <param name="dataItems">请求时使用的数据项列表，解析结果写入其 Value 属性。</param>
        /// <exception cref="PlcException">某一项返回码非成功时抛出。</exception>
        private void ParseDataIntoDataItems(byte[] s7data, List<DataItem> dataItems)
        {
            // 下标 14 是第一个数据项结果头的起点（12 字节 S7 头 + 2 字节参数头之后）
            int offset = 14;
            foreach (var dataItem in dataItems)
            {
                // check for Return Code = Success
                if (s7data[offset] != 0xff)
                    throw new PlcException(ErrorCode.WrongNumberReceivedBytes);

                // to Data bytes
                offset += 4;

                int byteCnt = VarTypeToByteLength(dataItem.VarType, dataItem.Count);
                dataItem.Value = ParseBytes(
                    dataItem.VarType,
                    s7data.Skip(offset).Take(byteCnt).ToArray(),
                    dataItem.Count,
                    dataItem.BitAdr
                );

                // next Item
                offset += byteCnt;

                // Always align to even offset
                if (offset % 2 != 0)
                    offset++;
            }
        }

        /// <summary>
        /// 按地址列表拼装完整的“多变量读”报文：19 字节报文头 + 每项 12 字节参数。
        /// 总长度 = 19 + 12 * 项数，其中报文头中的长度字段在 BuildHeaderPackage 里按项数算出。
        /// </summary>
        /// <param name="dataItems">待读取的内存区域列表（区域类型、DB 号、起始字节、字节长度）。</param>
        /// <returns>可直接发送的完整报文。</returns>
        private static byte[] BuildReadRequestPackage(IList<DataItemAddress> dataItems)
        {
            int packageSize = 19 + (dataItems.Count * 12);
            var package = new System.IO.MemoryStream(packageSize);

            BuildHeaderPackage(package, dataItems.Count);

            foreach (var dataItem in dataItems)
            {
                BuildReadDataRequestPackage(package, dataItem.DataType, dataItem.DB, dataItem.StartByteAddress, dataItem.ByteLength);
            }

            return package.ToArray();
        }
    }
}
