using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace xbd.s7netplus
{
    /// <summary>
    /// Extensions for Streams
    /// <para>中文说明：网络流读取辅助。TCP 是流式协议，一次 Read 不保证返回请求的字节数，</para>
    /// <para>所以必须循环读取直到凑满或对端关闭，否则解析 TPKT 长度时会读到半包数据。</para>
    /// </summary>
    public static class StreamExtensions
    {
        /// <summary>
        /// Reads bytes from the stream into the buffer until exactly the requested number of bytes (or EOF) have been read
        /// <para>中文：循环调用 Read 直到读满 count 字节或对端关闭（Read 返回 0），返回实际读到的字节数。</para>
        /// </summary>
        /// <param name="stream">the Stream to read from</param>
        /// <param name="buffer">the buffer to read into</param>
        /// <param name="offset">the offset in the buffer to read into</param>
        /// <param name="count">the amount of bytes to read into the buffer</param>
        /// <returns>returns the amount of read bytes</returns>
        public static int ReadExact(this Stream stream, byte[] buffer, int offset, int count)
        {
            int read = 0;
            int received;
            do
            {
                // 每次只把“还缺多少字节”作为读取长度，读到 0 说明对端已关闭连接
                received = stream.Read(buffer, offset + read, count - read);
                read += received;
            }
            while (read < count && received > 0);

            return read;
        }

        /// <summary>
        /// Reads bytes from the stream into the buffer until exactly the requested number of bytes (or EOF) have been read
        /// <para>中文：ReadExact 的异步版本，用 ReadAsync + await 循环读满；取消令牌可中断等待。</para>
        /// </summary>
        /// <param name="stream">the Stream to read from</param>
        /// <param name="buffer">the buffer to read into</param>
        /// <param name="offset">the offset in the buffer to read into</param>
        /// <param name="count">the amount of bytes to read into the buffer</param>
        /// <param name="cancellationToken"></param>
        /// <returns>returns the amount of read bytes</returns>
        public static async Task<int> ReadExactAsync(this Stream stream, byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        {
            int read = 0;
            int received;
            do
            {
                received = await stream.ReadAsync(buffer, offset + read, count - read, cancellationToken).ConfigureAwait(false);
                read += received;
            }
            while (read < count && received > 0);

            return read;
        }
    }
}