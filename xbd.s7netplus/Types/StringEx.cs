using System;

namespace xbd.s7netplus.Types
{
    /// <inheritdoc cref="S7String"/>
    /// <para>中文说明：已过时（Obsolete），仅保留向前兼容，所有方法都转发到 <see cref="S7String"/>。</para>
    [Obsolete("Please use S7String class")]
    public static class StringEx
    {
        /// <inheritdoc cref="S7String.FromByteArray(byte[])"/>
        public static string FromByteArray(byte[] bytes) => S7String.FromByteArray(bytes);

        /// <inheritdoc cref="S7String.ToByteArray(string, int)"/>
        public static byte[] ToByteArray(string value, int reservedLength) => S7String.ToByteArray(value, reservedLength);
    }
}
