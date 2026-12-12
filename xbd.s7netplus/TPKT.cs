using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace xbd.s7netplus
{

    /// <summary>
    /// Describes a TPKT Packet
    /// <para>中文说明：TPKT 是 ISO-on-TCP（RFC1006）之上的最外层封装，报文头固定 4 字节，
    /// 依次为：版本(1 字节) + 保留(1 字节) + 报文体长度(2 字节，大端序，长度值包含这 4 字节头本身)。
    /// 长度字段之后的全部字节即 TPKT 载荷，交给 COTP 层解析。</para>
    /// </summary>
    internal class TPKT
    {


        /// <summary>TPKT 版本号，S7 通信固定为 0x03（RFC1006 版本 3）。</summary>
        public byte Version;
        /// <summary>保留字节，固定为 0x00。</summary>
        public byte Reserved1;
        /// <summary>TPKT 报文总长度（含 4 字节 TPKT 头），由报文第 3、4 字节按大端序组合而来。</summary>
        public int Length;
        /// <summary>TPKT 载荷，即 COTP 层的 TPDU 原始字节（不含 4 字节头）。</summary>
        public byte[] Data;
        /// <summary>私有构造函数，只允许通过 <see cref="ReadSync"/> / <see cref="ReadAsync"/> 从网络流中解析出 TPKT 实例。</summary>
        /// <param name="version">TPKT 版本号，一般为 0x03。</param>
        /// <param name="reserved1">保留字节。</param>
        /// <param name="length">报文总长度（含头）。</param>
        /// <param name="data">TPKT 载荷（COTP 数据）。</param>
        private TPKT(byte version, byte reserved1, int length, byte[] data)
        {
            Version = version;
            Reserved1 = reserved1;
            Length = length;
            Data = data;
        }



        /// <summary>
        /// 同步读取一个完整的 TPKT 报文：先读 4 字节头得到长度，再按长度读取剩余载荷。
        /// 若对端提前断开导致读到的字节数不足，会抛出 <see cref="TPKTInvalidException"/>。
        /// </summary>
        /// <param name="stream">网络流（通常是 TcpClient 的 NetworkStream）。</param>
        /// <returns>解析完成的 TPKT 实例；调用方随后应交给 COTP 层处理。</returns>
        /// <exception cref="TPKTInvalidException">报文头不足 4 字节或载荷不完整时抛出。</exception>
        public static  TPKT ReadSync(Stream stream) // 同步版本：阻塞直到收齐一个 TPKT
        {
            var buf = new byte[4];
            // 先读 4 字节固定头：版本(1) + 保留(1) + 长度(2)；载荷长度 = 总长度 - 4
            int len =  stream.ReadExact(buf, 0, 4);
            if (len < 4) throw new TPKTInvalidException("TPKT is incomplete / invalid");

            var version = buf[0];
            var reserved1 = buf[1];
            var length = buf[2] * 256 + buf[3]; //BigEndian

            var data = new byte[length - 4];
            len =  stream.ReadExact(data, 0, data.Length);
            if (len < data.Length)
                throw new TPKTInvalidException("TPKT payload incomplete / invalid");

            return new TPKT
            (
                version: version,
                reserved1: reserved1,
                length: length,
                data: data
            );
        }

        /// <summary>
        /// Reads a TPKT from the socket Async
        /// </summary>
        /// <param name="stream">The stream to read from</param>
        /// <param name="cancellationToken"></param>
        /// <returns>Task TPKT Instace</returns>
        public static async Task<TPKT> ReadAsync(Stream stream, CancellationToken cancellationToken)
        {
            var buf = new byte[4];
            int len = await stream.ReadExactAsync(buf, 0, 4, cancellationToken).ConfigureAwait(false);
            if (len < 4) throw new TPKTInvalidException("TPKT is incomplete / invalid");

            var version = buf[0];
            var reserved1 = buf[1];
            var length = buf[2] * 256 + buf[3]; //BigEndian

            var data = new byte[length - 4];
            len = await stream.ReadExactAsync(data, 0, data.Length, cancellationToken).ConfigureAwait(false);
            if (len < data.Length)
                throw new TPKTInvalidException("TPKT payload incomplete / invalid");

            return new TPKT
            (
                version: version,
                reserved1: reserved1,
                length: length,
                data: data
            );
        }

        /// <summary>调试用字符串表示：输出版本、长度和载荷的十六进制文本。</summary>
        /// <returns>形如 "Version: 3 Length: 22 Data: ..." 的字符串。</returns>
        public override string ToString()
        {
            return string.Format("Version: {0} Length: {1} Data: {2}",
                Version,
                Length,
                BitConverter.ToString(Data)
                );
        }
    }
}
