using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace xbd.DataConvertLib
{
    /// <summary>
    /// UIntLib：32 位无符号整型（uint / UInt32，范围 0~4294967295）与字节数组之间的互转。<br/>
    /// 适用于 PLC 的 UDINT 变量、累计流量、累计产量等不会为负的计数值。
    /// 与 IntLib 的区别仅在于最高位不再作为符号位，同样的 0xFFFFFFFF 在 int 中是 -1，在 uint 中是 4294967295。
    /// </summary>
    /// <remarks>
    /// 字节序说明：<br/>
    /// BitConverter 在 x86 上按小端解释，而 PLC 通常按大端存放，<br/>
    /// 所以先用 ByteArrayLib.Get4BytesFromByteArray 按 DataFormat 把字节重排成小端，<br/>
    /// 再用 BitConverter.ToUInt32 还原成无符号数值。
    /// </remarks>
    [Description("UInt类型数据转换类")]
    public class UIntLib
    {
        /// <summary>
        /// 从字节数组的 start 位置截取 4 个字节，按 dataFormat 指定的字节序解析成 uint。
        /// </summary>
        /// <param name="value">源字节数组，长度至少为 start+4。</param>
        /// <param name="start">起始字节下标，默认 0。</param>
        /// <param name="dataFormat">源数据的字节顺序，默认 ABCD（大端）。</param>
        /// <returns>解析出的 32 位无符号整数。</returns>
        /// <exception cref="ArgumentException">字节数组长度不足 start+4 时抛出。</exception>
        [Description("字节数组中截取转成32位无符号整型")]
        public static uint GetUIntFromByteArray(byte[] value, int start = 0, DataFormat dataFormat = DataFormat.ABCD)
        {
            // 先把 4 字节按 dataFormat 归一为小端顺序，对应关系见 ByteArrayLib.Get4BytesFromByteArray
            byte[] data = ByteArrayLib.Get4BytesFromByteArray(value, start, dataFormat);
            // 无符号解析，最高位不会被解释成负号
            return BitConverter.ToUInt32(data, 0);
        }

        /// <summary>
        /// 把整个字节数组按每 4 字节一组，批量转换成 uint 数组。
        /// </summary>
        /// <param name="value">源字节数组，长度必须是 4 的倍数。</param>
        /// <param name="dataFormat">每一组的字节顺序，默认 ABCD。</param>
        /// <returns>长度为 value.Length / 4 的 uint 数组。</returns>
        /// <exception cref="ArgumentNullException">数组为 null，或长度不是 4 的倍数时抛出。</exception>
        [Description("将字节数组中截取转成32位无符号整型数组")]
        public static uint[] GetUIntArrayFromByteArray(byte[] value, DataFormat dataFormat = DataFormat.ABCD)
        {
            if (value == null) throw new ArgumentNullException("检查数组长度是否为空");

            if (value.Length % 4 != 0) throw new ArgumentNullException("检查数组长度是否为4的倍数");

            uint[] values = new uint[value.Length / 4];

            // 每组 4 字节，按 dataFormat 逐个解析
            for (int i = 0; i < value.Length / 4; i++)
            {
                values[i] = GetUIntFromByteArray(value, 4 * i, dataFormat);
            }

            return values;
        }

        /// <summary>
        /// 把形如 "0 1000 4294967295" 的字符串按分隔符拆开，逐个转换成 uint 数组。
        /// </summary>
        /// <param name="value">待转换字符串，允许首尾空白。</param>
        /// <param name="spilt">分隔符，默认一个空格（参数名拼写为 spilt）。</param>
        /// <returns>uint 数组；不含分隔符时返回长度为 1 的数组。</returns>
        /// <exception cref="ArgumentNullException">任一项为负数、格式错误或超出 uint 范围时抛出。</exception>
        [Description("将字符串转转成32位无符号整型数组")]
        public static uint[] GetUIntArrayFromString(string value, string spilt = " ")
        {
            value = value.Trim();

            List<uint> result = new List<uint>();

            try
            {
                if (value.Contains(spilt))
                {
                    string[] str = value.Split(new string[] { spilt }, StringSplitOptions.RemoveEmptyEntries);

                    foreach (var item in str)
                    {
                        // 负数会抛 OverflowException，被下方 catch 捕获
                        result.Add(Convert.ToUInt32(item.Trim()));
                    }
                }
                else
                {
                    result.Add(Convert.ToUInt32(value.Trim()));
                }

                return result.ToArray();
            }
            catch (Exception ex)
            {
                throw new ArgumentNullException("数据转换失败：" + ex.Message);
            }
        }

        /// <summary>
        /// 根据布尔点位的个数，计算需要占用多少个字节（向上取整到字节）。
        /// </summary>
        /// <param name="boolLength">布尔点位个数。</param>
        /// <returns>所需字节数，例如 32 → 4，33 → 5。</returns>
        [Description("通过布尔长度取整数")]
        public static uint GetByteLengthFromBoolLength(int boolLength)
        {
            return boolLength % 8 == 0 ? (uint)(boolLength / 8) : (uint)(boolLength / 8 + 1);
        }
    }
}
