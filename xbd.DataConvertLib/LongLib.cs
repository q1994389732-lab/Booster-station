using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace xbd.DataConvertLib
{
    /// <summary>
    /// LongLib：64 位有符号整型（long / Int64，范围约 ±9.22×10^18）与字节数组之间的互转。<br/>
    /// 用于 PLC 的 LINT 变量、累计电量/流量等大范围计数值。
    /// 一个 long 占 8 个字节，字节序处理方式与 4 字节类型相同，只是长度更长。
    /// </summary>
    /// <remarks>
    /// 字节序说明：<br/>
    /// x86 的 BitConverter.ToInt64 只接受小端字节序，而 PLC 的 LINT 一般是大端（ABCD）。<br/>
    /// 所以先经过 ByteArrayLib.Get8BytesFromByteArray 按 DataFormat 重排成小端，再解析。
    /// </remarks>
    [Description("Long类型数据转换类")]
    public class LongLib
    {
        /// <summary>
        /// 从字节数组的 start 位置截取 8 个字节，按 dataFormat 指定的字节序解析成 long。
        /// </summary>
        /// <param name="value">源字节数组，长度至少为 start+8。</param>
        /// <param name="start">起始字节下标，默认 0。</param>
        /// <param name="dataFormat">源数据的字节顺序，默认 ABCD（大端）。</param>
        /// <returns>解析出的 64 位有符号整数。</returns>
        /// <exception cref="ArgumentException">字节数组长度不足 start+8 时抛出。</exception>
        [Description("字节数组中截取转成64位整型")]
        public static long GetLongFromByteArray(byte[] value, int start = 0, DataFormat dataFormat = DataFormat.ABCD)
        {
            // ABCD 会把 8 个字节整体反转：原来的高字节落到末尾，正好是 x86 需要的小端顺序
            byte[] data = ByteArrayLib.Get8BytesFromByteArray(value, start, dataFormat);
            return BitConverter.ToInt64(data, 0);
        }

        /// <summary>
        /// 把整个字节数组按每 8 字节一组，批量转换成 long 数组。
        /// </summary>
        /// <param name="value">源字节数组，长度必须是 8 的倍数。</param>
        /// <param name="dataFormat">每一组的字节顺序，默认 ABCD。</param>
        /// <returns>长度为 value.Length / 8 的 long 数组。</returns>
        /// <exception cref="ArgumentNullException">数组为 null，或长度不是 8 的倍数时抛出。</exception>
        [Description("将字节数组中截取转成64位整型数组")]
        public static long[] GetLongArrayFromByteArray(byte[] value, DataFormat dataFormat = DataFormat.ABCD)
        {
            if (value == null) throw new ArgumentNullException("检查数组长度是否为空");

            if (value.Length % 8 != 0) throw new ArgumentNullException("检查数组长度是否为8的倍数");

            long[] values = new long[value.Length / 8];

            // 每组 8 字节，按 dataFormat 逐个解析
            for (int i = 0; i < value.Length / 8; i++)
            {
                values[i] = GetLongFromByteArray(value, 8 * i, dataFormat);
            }
            return values;
        }

        /// <summary>
        /// 把形如 "1000000 -1 9223372036854775807" 的字符串按分隔符拆开，逐个转换成 long 数组。
        /// </summary>
        /// <param name="value">待转换字符串，允许首尾空白。</param>
        /// <param name="spilt">分隔符，默认一个空格（参数名拼写为 spilt）。</param>
        /// <returns>long 数组；不含分隔符时返回长度为 1 的数组。</returns>
        /// <exception cref="ArgumentNullException">任一项格式错误或超出 long 范围时抛出。</exception>
        [Description("将字符串转转成64位整型数组")]
        public static long[] GetLongArrayFromString(string value, string spilt = " ")
        {
            value = value.Trim();

            List<long> result = new List<long>();

            try
            {
                if (value.Contains(spilt))
                {
                    string[] str = value.Split(new string[] { spilt }, StringSplitOptions.RemoveEmptyEntries);

                    foreach (var item in str)
                    {
                        result.Add(Convert.ToInt64(item.Trim()));
                    }
                }
                else
                {
                    result.Add(Convert.ToInt64(value.Trim()));
                }

                return result.ToArray();
            }
            catch (Exception ex)
            {
                throw new ArgumentNullException("数据转换失败：" + ex.Message);
            }

        }
    }
}
