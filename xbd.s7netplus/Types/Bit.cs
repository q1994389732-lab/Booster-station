using System;
using System.Collections;

namespace xbd.s7netplus.Types
{
    /// <summary>
    /// Contains the conversion methods to convert Bit from S7 plc to C#.
    /// <para>中文说明：对应 PLC 的 BOOL/位地址，按“字节 + 位号(0-7)”解析；</para>
    /// <para>也可把字节数组整体转成 BitArray（每字节 8 位，低位在前）。</para>
    /// </summary>
    public static class Bit
    {
        /// <summary>
        /// Converts a Bit to bool
        /// </summary>
        public static bool FromByte(byte v, byte bitAdr)
        {
            return (v & (1 << bitAdr)) != 0;
        }

        /// <summary>
        /// Converts an array of bytes to a BitArray.
        /// </summary>
        /// <param name="bytes">The bytes to convert.</param>
        /// <returns>A BitArray with the same number of bits and equal values as <paramref name="bytes"/>.</returns>
        public static BitArray ToBitArray(byte[] bytes) => ToBitArray(bytes, bytes.Length * 8);

        /// <summary>
        /// Converts an array of bytes to a BitArray.
        /// </summary>
        /// <param name="bytes">The bytes to convert.</param>
        /// <param name="length">The number of bits to return.</param>
        /// <returns>A BitArray with <paramref name="length"/> bits.</returns>
        public static BitArray ToBitArray(byte[] bytes, int length)
        {
            if (length > bytes.Length * 8) throw new ArgumentException($"Not enough data in bytes to return {length} bits.", nameof(bytes));

            var bitArr = new BitArray(bytes);
            var bools = new bool[length];
            for (var i = 0; i < length; i++) bools[i] = bitArr[i];

            return new BitArray(bools);
        }
    }
}
