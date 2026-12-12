using System;
using System.Collections.Generic;
using xbd.s7netplus.Types;

namespace xbd.s7netplus.Protocol
{
    /// <summary>
    /// 多变量写（功能码 0x05，Write Var）的报文拼装与响应解析。
    /// <para>中文说明：一次请求可写多个 DataItem，每个数据项由一个 12 字节参数项和对应的数据块组成；</para>
    /// <para>响应中按顺序返回每个数据项的返回码，非 0xFF 的项会被汇总成 AggregateException。</para>
    /// </summary>
    internal static class S7WriteMultiple
    {
        /// <summary>
        /// 按数据项列表拼装多变量写报文并写入 message 缓冲区。
        /// 报文结构：报文头(19) + 每个数据项 12 字节参数 + 数据区（每项：返回码占位 1 + 传输类型 1 + 位长度 2 + 数据）。
        /// 奇数长度数据后补 1 字节对齐（最后一项除外）。
        /// </summary>
        /// <param name="message">输出缓冲区，方法内部会追加内容。</param>
        /// <param name="dataItems">待写入的数据项（Value 不能为 null）。</param>
        /// <returns>报文的实际长度（字节数）。</returns>
        /// <exception cref="ArgumentException">位地址的 BitAdr 大于 7 时抛出。</exception>
        public static int CreateRequest(ByteArray message, DataItem[] dataItems)
        {
            message.Add(Header.Template);

            message[Header.Offsets.ParameterCount] = (byte) dataItems.Length;
            var paramSize = dataItems.Length * Parameter.Template.Length;

            Serialization.SetWordAt(message, Header.Offsets.ParameterSize,
                (ushort) (2 + paramSize));

            var paramOffset = Header.Template.Length;
            var data = new ByteArray();

            var itemCount = 0;

            foreach (var item in dataItems)
            {
                itemCount++;
                message.Add(Parameter.Template);
                var value = Serialization.SerializeDataItem(item);
                var wordLen = item.Value is bool ? 1 : 2;

                message[paramOffset + Parameter.Offsets.WordLength] = (byte) wordLen;
                Serialization.SetWordAt(message, paramOffset + Parameter.Offsets.Amount, (ushort) value.Length);
                Serialization.SetWordAt(message, paramOffset + Parameter.Offsets.DbNumber, (ushort) item.DB);
                message[paramOffset + Parameter.Offsets.Area] = (byte) item.DataType;

                data.Add(0x00);
                if (item.Value is bool b)
                {
                    if (item.BitAdr > 7)
                        throw new ArgumentException(
                            $"Cannot read bit with invalid {nameof(item.BitAdr)} '{item.BitAdr}'.", nameof(dataItems));

                    Serialization.SetAddressAt(message, paramOffset + Parameter.Offsets.Address, item.StartByteAdr,
                        item.BitAdr);

                    data.Add(0x03);
                    data.AddWord(1);

                    data.Add(b ? (byte)1 : (byte)0);
                    if (itemCount != dataItems.Length) { 
                        data.Add(0);
                    }
                }
                else
                {
                    Serialization.SetAddressAt(message, paramOffset + Parameter.Offsets.Address, item.StartByteAdr, 0);

                    var len = value.Length;
                    data.Add(0x04);
                    data.AddWord((ushort) (len << 3));
                    data.Add(value);
                    
                    if ((len & 0b1) == 1 && itemCount != dataItems.Length)
                    {
                        data.Add(0);
                    }
                }

                paramOffset += Parameter.Template.Length;
            }

            message.Add(data.Array);

            Serialization.SetWordAt(message, Header.Offsets.MessageLength, (ushort) message.Length);
            Serialization.SetWordAt(message, Header.Offsets.DataLength, (ushort) (message.Length - paramOffset));

            return message.Length;
        }

        /// <summary>
        /// 解析多变量写的响应：先检查整体错误码（报文下标 10-11），再逐项检查返回码（从下标 14 开始）。
        /// 有任何一项失败时，把所有失败项汇总为 AggregateException 抛出。
        /// </summary>
        /// <param name="message">PLC 返回的完整报文。</param>
        /// <param name="length">报文有效长度。</param>
        /// <param name="dataItems">请求时使用的数据项列表，用于拼装错误信息。</param>
        /// <exception cref="Exception">报文过短或整体错误码非 0 时抛出。</exception>
        /// <exception cref="AggregateException">部分数据项写入失败时抛出。</exception>
        public static void ParseResponse(byte[] message, int length, DataItem[] dataItems)
        {
            if (length < 12) throw new Exception("Not enough data received to parse write response.");

            var messageError = Serialization.GetWordAt(message, 10);
            if (messageError != 0)
                throw new Exception($"Write failed with error {messageError}.");

            if (length < 14 + dataItems.Length)
                throw new Exception("Not enough data received to parse individual item responses.");

            IList<byte> itemResults = new ArraySegment<byte>(message, 14, dataItems.Length);

            List<Exception> errors = null;

            for (int i = 0; i < dataItems.Length; i++)
            {
                try
                {
                    Plc.ValidateResponseCode((ReadWriteErrorCode)itemResults[i]);
                }
                catch(Exception e)
                {
                    if (errors == null) errors = new List<Exception>();
                    errors.Add(new Exception($"Write of dataItem {dataItems[i]} failed: {e.Message}."));
                }

            }

            if (errors != null)
                throw new AggregateException(
                    $"Write failed for {errors.Count} items. See the innerExceptions for details.", errors);
        }

        /// <summary>多变量写请求的报文头模板（19 字节）及其关键字段偏移。</summary>
        private static class Header
        {
            /// <summary>报文头模板（19 字节），长度与计数等字段在运行时回填。</summary>
            public static byte[] Template { get; } =
            {
                0x03, 0x00, 0x00, 0x00, // TPKT：版本 3 + 保留 0 + 长度（运行时回填）
                0x02, 0xf0, 0x80, // ISO DT
                0x32, // S7 protocol ID
                0x01, // JobRequest
                0x00, 0x00, // Reserved
                0x05, 0x00, // PDU reference
                0x00, 0x0e, // Parameters length
                0x00, 0x00, // Data length
                0x05, // Function: Write var（功能码 0x05 = 多变量写）
                0x00, // Number of items to write
            };

            /// <summary>报文中需要回填的字段偏移：总长度、参数区长度、数据区长度、数据项个数。</summary>
            public static class Offsets
            {
                /// <summary>报文总长度字段的偏移（TPKT 长度）。</summary>
                public const int MessageLength = 2;
                /// <summary>参数区长度字段的偏移。</summary>
                public const int ParameterSize = 13;
                /// <summary>数据区长度字段的偏移。</summary>
                public const int DataLength = 15;
                /// <summary>数据项个数（参数区首字节）的偏移。</summary>
                public const int ParameterCount = 18;
            }
        }

        /// <summary>单个数据项的 12 字节参数模板（S7ANY 寻址）及其字段偏移。</summary>
        private static class Parameter
        {
            /// <summary>单个数据项的 12 字节参数模板，各字段在运行时按实际地址回填。</summary>
            public static byte[] Template { get; } =
            {
                0x12, // Spec：变量规格，0x12 表示后面是 S7ANY 寻址
                0x0a, // Length of remaining bytes：后续还有 10 字节
                0x10, // Addressing mode：按位寻址（地址以位为单位）
                0x02, // Transport size
                0x00, 0x00, // Number of elements
                0x00, 0x00, // DB number
                0x84, // Area type：0x84 = DB 区（其它区域见 DataType 枚举）
                0x00, 0x00, 0x00 // Area offset
            };

            public static class Offsets
            {
                /// <summary>传输类型/字长字段的相对偏移。</summary>
                public const int WordLength = 3;
                /// <summary>元素个数字段的相对偏移。</summary>
                public const int Amount = 4;
                /// <summary>DB 号字段的相对偏移。</summary>
                public const int DbNumber = 6;
                /// <summary>区域类型字段的相对偏移。</summary>
                public const int Area = 8;
                /// <summary>地址（位偏移 3 字节）字段的相对偏移。</summary>
                public const int Address = 9;
            }
        }
    }
}
