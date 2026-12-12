using System;
using System.IO;
using System.Runtime.InteropServices;

namespace xbd.s7netplus.Types
{
    /// <summary>
    /// 泛型数组与字节数组互转的通用助手（按 Marshal.SizeOf 计算每个元素的大小）。
    /// <para>中文说明：把逐个元素的转换委托给调用方传入的 converter，本身不涉及字节序。</para>
    /// </summary>
    internal static class TypeHelper
    {
        /// <summary>
        /// Converts an array of T to an array of bytes 
        /// <para>中文：把 T 数组逐元素转换后拼接成一个字节数组，长度为元素大小 * 元素个数。</para>
        /// </summary>
        /// <param name="value">待转换的数组。</param>
        /// <param name="converter">单个元素的转换函数。</param>
        /// <returns>拼接后的字节数组。</returns>
        public static byte[] ToByteArray<T>(T[] value, Func<T, byte[]> converter) where T : struct
        {
            var buffer = new byte[Marshal.SizeOf(default(T)) * value.Length];
            var stream = new MemoryStream(buffer);
            foreach (var val in value)
            {
                stream.Write(converter(val), 0, 4);
            }

            return buffer;
        }

        /// <summary>
        /// Converts an array of T repesented as S7 binary data to an array of T
        /// <para>中文：按元素大小切片后逐片转换成 T（字节序由 converter 负责）。</para>
        /// </summary>
        /// <param name="bytes">原始字节（S7 大端数据）。</param>
        /// <param name="converter">单个元素的转换函数。</param>
        /// <returns>转换后的数组。</returns>
        public static T[] ToArray<T>(byte[] bytes, Func<byte[], T> converter) where T : struct
        {
            var typeSize = Marshal.SizeOf(default(T));
            var entries = bytes.Length / typeSize;
            var values = new T[entries];

            for(int i = 0; i < entries; ++i)
            {
                var buffer = new byte[typeSize];
                Array.Copy(bytes, i * typeSize, buffer, 0, typeSize);
                values[i] = converter(buffer);
            }

            return values;
        }
    }
}
