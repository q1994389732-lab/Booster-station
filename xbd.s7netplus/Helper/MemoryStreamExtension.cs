
namespace xbd.s7netplus.Helper
{
    /// <summary>
    /// MemoryStream 的扩展方法集合。
    /// <para>中文说明：报文拼装时频繁需要“把整个 byte[] 写进去”，这里封装成一个调用。</para>
    /// </summary>
    internal static class MemoryStreamExtension
    {
        /// <summary>
        /// Helper function to write to whole content of the given byte array to a memory stream.
        /// 
        /// Writes all bytes in value from 0 to value.Length to the memory stream.
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="value"></param>
        public static void WriteByteArray(this System.IO.MemoryStream stream, byte[] value)
        {
            stream.Write(value, 0, value.Length);
        }
    }
}
