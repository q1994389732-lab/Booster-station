using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace xbd.s7netplus
{

    /// <summary>
    /// COTP Protocol functions and types
    /// <para>中文说明：COTP 是 ISO 8073 的连接控制层（Connection Oriented Transport Protocol），</para>
    /// <para>位于 TPKT 之上，负责建立、维持和释放 S7 连接。S7 通信只用到两种 PDU：</para>
    /// <para>连接确认（ConnectionConfirmed，0xD0）与数据传送（Data，0xF0）。</para>
    /// </summary>
    internal class COTP
    {
        /// <summary>
        /// COTP 报文类型。S7 通信只涉及数据传送（0xF0）与连接确认（0xD0）两种。
        /// </summary>
        public enum PduType : byte
        {
            /// <summary>DT（Data Transfer）：数据传送 PDU，承载 S7 协议数据，值为 0xF0。</summary>
            Data = 0xf0,
            /// <summary>CC（Connection Confirm）：连接确认 PDU，用于响应连接请求，值为 0xD0。</summary>
            ConnectionConfirmed = 0xd0
        }
        /// <summary>
        /// Describes a COTP TPDU (Transport protocol data unit)
        /// <para>中文说明：TPDU 是 COTP 层的传输协议数据单元，即一个 TPKT 载荷解析后的结果。</para>
        /// <para>TPDU 结构：COTP头长度(1 字节) + PDU类型(1 字节) + [DT 专用: EOT/序号(1 字节)] + 数据。</para>
        /// </summary>
        public class TPDU
        {
            /// <summary>底层 TPKT 报文实例，保留 4 字节头信息便于排错。</summary>
            public TPKT TPkt { get; }
            /// <summary>COTP 头长度，取自 TPKT 载荷第 1 字节（不含该长度字节自身）。</summary>
            public byte HeaderLength;
            /// <summary>PDU 类型，取自 TPKT 载荷第 2 字节，见 <see cref="PduType"/>。</summary>
            public PduType PDUType;
            /// <summary>TPDU 序号（0-127），用于多分段时的重组排序。</summary>
            public int TPDUNumber;
            /// <summary>TPDU 承载的业务数据（已剥离 COTP 头）；非 DT 类型时为空数组。</summary>
            public byte[] Data;
            /// <summary>是否为本次 TSDU 的最后一个分段（对应 EOT 标志位）。</summary>
            public bool LastDataUnit;

            /// <summary>
            /// 由已读出的 TPKT 报文解析出 COTP TPDU：第 1 字节为 COTP 头长度，第 2 字节为 PDU 类型。
            /// 只有 DT 类型才会填充 <see cref="Data"/> 与序号信息，其它类型（如连接确认）数据置为空数组。
            /// </summary>
            /// <param name="tPKT">已从网络流读出的 TPKT 报文。</param>
            public TPDU(TPKT tPKT)
            {
                TPkt = tPKT;

                HeaderLength = tPKT.Data[0]; // Header length excluding this length byte
                if (HeaderLength >= 2)
                {
                    PDUType = (PduType)tPKT.Data[1];
                    if (PDUType == PduType.Data) //DT Data
                    {
                        var flags = tPKT.Data[2]; // 第 3 字节：最高位 EOT（1=最后一段），低 7 位为 TPDU 序号
                        TPDUNumber = flags & 0x7F;
                        LastDataUnit = (flags & 0x80) > 0;
                        Data = new byte[tPKT.Data.Length - HeaderLength - 1]; // substract header length byte + header length；减 1 是因为该长度字节本身也占 1 字节
                        Array.Copy(tPKT.Data, HeaderLength + 1, Data, 0, Data.Length);
                        return;
                    }
                    //TODO: Handle other PDUTypes
                }
                Data = new byte[0];
            }

            /// <summary>
            /// Reads COTP TPDU (Transport protocol data unit) from the network stream
            /// See: https://tools.ietf.org/html/rfc905
            /// <para>中文说明：同步读取一个 COTP TPDU —— 先读 TPKT，再解析头长度与 PDU 类型；</para>
            /// <para>若收到长度为 0 的报文（对端未发送协议数据）则抛出 TPDUInvalidException。</para>
            /// </summary>
            /// <param name="stream">The socket to read from</param>
            /// <returns>COTP DPDU instance</returns>
            public  static TPDU ReadSync(Stream stream)
            {
                var tpkt =  TPKT.ReadSync(stream);
                if (tpkt.Length == 0)
                {
                    throw new TPDUInvalidException("No protocol data received");
                }
                return new TPDU(tpkt);
            }


            /// <summary>
            /// Reads COTP TPDU (Transport protocol data unit) from the network stream
            /// See: https://tools.ietf.org/html/rfc905
            /// <para>中文说明：ReadSync 的异步版本，内部 await TPKT.ReadAsync 读取一个 TPDU；</para>
            /// <para>取消令牌只作用于网络读取，取消后底层 IO 会中止。</para>
            /// </summary>
            /// <param name="stream">The socket to read from</param>
            /// <param name="cancellationToken"></param>
            /// <returns>COTP DPDU instance</returns>
            public static async Task<TPDU> ReadAsync(Stream stream, CancellationToken cancellationToken)
            {
                var tpkt = await TPKT.ReadAsync(stream, cancellationToken).ConfigureAwait(false);
                if (tpkt.Length == 0)
                {
                    throw new TPDUInvalidException("No protocol data received");
                }
                return new TPDU(tpkt);
            }

            /// <summary>调试用字符串表示：输出头长度、PDU 类型、序号、是否最后一段及数据十六进制文本。</summary>
            /// <returns>TPDU 的可读描述。</returns>
            public override string ToString()
            {
                return string.Format("Length: {0} PDUType: {1} TPDUNumber: {2} Last: {3} Segment Data: {4}",
                    HeaderLength,
                    PDUType,
                    TPDUNumber,
                    LastDataUnit,
                    BitConverter.ToString(Data)
                    );
            }

        }

        /// <summary>
        /// Describes a COTP TSDU (Transport service data unit). One TSDU consist of 1 ore more TPDUs
        /// <para>中文说明：TSDU 是一个完整的服务数据单元，可能被拆成多个 TPDU 分段；</para>
        /// <para>读到 LastDataUnit 为真的分段时表示本次业务数据接收完毕，需把各段数据拼接后返回。</para>
        /// </summary>
        public class TSDU
        {

            /// <summary>
            /// Reads the full COTP TSDU (Transport service data unit)
            /// See: https://tools.ietf.org/html/rfc905
            /// <para>中文说明：同步读取一个完整 TSDU —— 循环读 TPDU 分段，直到 LastDataUnit 为真，</para>
            /// <para>再把各段 Data 依次拼接到同一缓冲区后返回（即完整的 S7 报文）。</para>
            /// </summary>
            /// <param name="stream">The stream to read from</param>
            /// <returns>Data in TSDU</returns>
            public static  byte[] ReadSync(Stream stream)
            {
                var segment =  TPDU.ReadSync(stream);

                if (segment.LastDataUnit)
                {
                    return segment.Data;
                }

                // More segments are expected, prepare a buffer to store all data
                var buffer = new byte[segment.Data.Length];
                Array.Copy(segment.Data, buffer, segment.Data.Length);

                while (!segment.LastDataUnit)
                {
                    segment =  TPDU.ReadSync(stream);
                    var previousLength = buffer.Length;
                    Array.Resize(ref buffer, buffer.Length + segment.Data.Length);
                    Array.Copy(segment.Data, 0, buffer, previousLength, segment.Data.Length);
                }

                return buffer;
            }


            /// <summary>
            /// Reads the full COTP TSDU (Transport service data unit)
            /// See: https://tools.ietf.org/html/rfc905
            /// <para>中文说明：ReadSync 的异步版本，按分段循环 await 读取并拼接，直到 EOT 标志为真。</para>
            /// </summary>
            /// <param name="stream">The stream to read from</param>
            /// <param name="cancellationToken"></param>
            /// <returns>Data in TSDU</returns>
            public static async Task<byte[]> ReadAsync(Stream stream, CancellationToken cancellationToken)
            {
                var segment = await TPDU.ReadAsync(stream, cancellationToken).ConfigureAwait(false);

                if (segment.LastDataUnit)
                {
                    return segment.Data;
                }

                // More segments are expected, prepare a buffer to store all data
                var buffer = new byte[segment.Data.Length];
                Array.Copy(segment.Data, buffer, segment.Data.Length);

                while (!segment.LastDataUnit)
                {
                    segment = await TPDU.ReadAsync(stream, cancellationToken).ConfigureAwait(false);
                    var previousLength = buffer.Length;
                    Array.Resize(ref buffer, buffer.Length + segment.Data.Length);
                    Array.Copy(segment.Data, 0, buffer, previousLength, segment.Data.Length);
                }

                return buffer;
            }
        }
    }
}
