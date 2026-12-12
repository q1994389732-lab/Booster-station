using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace xbd.DataConvertLib
{
    /// <summary>
    /// ULongLib：64 位无符号整型（ulong / UInt64，范围 0~18446744073709551615）与字节数组之间的互转。<br/>
    /// 用于 PLC 的 ULINT 变量以及需要 8 字节计数的场景。
    /// 与 LongLib 的差别只在于最高位不参与符号判断。
    /// </summary>
    /// <remarks>
    /// 字节序说明：<br/>
    /// BitConverter.ToUInt64 在 x86 上按小端读取，而 PLC 多按大端存放，<br/>
    /// 因此先用 ByteArrayLib.Get8BytesFromByteArray 按 DataFormat 重排字节，再解析成数值。
    /// </remarks>
    [Description("ULong类型数据转换类")]
    public class ULongLib
    {
        /// <summary>
        /// 从字节数组的 start 位置截取 8 个字节，按 dataFormat 指定的字节序解析成 ulong。
        /// </summary>
        /// <param name="value">源字节数组，长度至少为 start+8。</param>
        /// <param name="start">起始字节下标，默认 0。</param>
        /// <param name="dataFormat">源数据的字节顺序，默认 ABCD（大端）。</param>
        /// <returns>解析出的 64 位无符号整数。</returns>
        /// <exception cref="ArgumentException">字节数组长度不足 start+8 时抛出。</exception>
        [Description("字节数组中截取转成64位无符号整型")]
        public static ulong GetULongFromByteArray(byte[] value, int start = 0, DataFormat dataFormat = DataFormat.ABCD)
        {
            // 先按 dataFormat 归一为小端顺序，再交给 BitConverter 做无符号解析
            byte[] data = ByteArrayLib.Get8BytesFromByteArray(value, start, dataFormat);
            return BitConverter.ToUInt64(data, 0);
        }

        /// <summary>
        /// 把整个字节数组按每 8 字节一组，批量转换成 ulong 数组。
        /// </summary>
        /// <param name="value">源字节数组，长度必须是 8 的倍数。</param>
        /// <param name="dataFormat">每一组的字节顺序，默认 ABCD。</param>
        /// <returns>长度为 value.Length / 8 的 ulong 数组。</returns>
        /// <exception cref="ArgumentNullException">数组为 null，或长度不是 8 的倍数时抛出。</exception>
        [Description("将字节数组中截取转成64位无符号整型数组")]
        public static ulong[] GetULongArrayFromByteArray(byte[] value, DataFormat dataFormat = DataFormat.ABCD)
        {
            if (value == null) throw new ArgumentNullException("检查数组长度是否为空");

            if (value.Length % 8 != 0) throw new ArgumentNullException("检查数组长度是否为8的倍数");

            ulong[] values = new ulong[value.Length / 8];

            // 每组 8 字节，按 dataFormat 逐个解析
            for (int i = 0; i < value.Length / 8; i++)
            {
                values[i] = GetULongFromByteArray(value, 8 * i, dataFormat);
            }
            return values;
        }

        /// <summary>
        /// 把形如 "0 1000000 18446744073709551615" 的字符串按分隔符拆开，逐个转换成 ulong 数组。
        /// </summary>
        /// <param name="value">待转换字符串，允许首尾空白。</param>
        /// <param name="spilt">分隔符，默认一个空格（参数名拼写为 spilt）。</param>
        /// <returns>ulong 数组；不含分隔符时返回长度为 1 的数组。</returns>
        /// <exception cref="ArgumentNullException">任一项为负数、格式错误或超出 ulong 范围时抛出。</exception>
        [Description("将字符串转转成64位无符号整型数组")]
        public static ulong[] GetULongArrayFromString(string value, string spilt = " ")
        {
            value = value.Trim();

            List<ulong> result = new List<ulong>();

            try
            {
                if (value.Contains(spilt))
                {
                    string[] str = value.Split(new string[] { spilt }, StringSplitOptions.RemoveEmptyEntries);

                    foreach (var item in str)
                    {
                        result.Add(Convert.ToUInt64(item.Trim()));
                    }
                }
                else
                {
                    result.Add(Convert.ToUInt64(value.Trim()));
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
