using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace xbd.DataConvertLib
{
    /// <summary>
    /// UShortLib：16 位无符号整型（ushort / UInt16，范围 0~65535）与字节数组之间的互转。<br/>
    /// 常用于读取 PLC 的 WORD 类型（例如计数器、状态字），这类数据没有符号位，
    /// 同样的 0xFFFF 在 short 中是 -1，在 ushort 中则是 65535。
    /// </summary>
    /// <remarks>
    /// 字节序说明：<br/>
    /// x86 平台的 BitConverter 只按小端解释字节，所以这里先由 ByteArrayLib.Get2BytesFromByteArray
    /// 按 DataFormat 把字节重排好，再交给 BitConverter.ToUInt16 解析，
    /// 从而兼容 PLC 的大端（ABCD）与 x86 的小端（DCBA）数据。
    /// </remarks>
    [Description("UShort类型数据转换类")]
    public class UShortLib
    {
        /// <summary>
        /// 从字节数组的 start 位置截取 2 个字节，按 dataFormat 指定的字节序解析成 ushort。
        /// </summary>
        /// <param name="value">源字节数组，长度至少为 start+2。</param>
        /// <param name="start">起始字节下标，默认 0。</param>
        /// <param name="dataFormat">源数据的字节顺序，默认 ABCD（大端）。</param>
        /// <returns>解析出的 16 位无符号整数（0~65535）。</returns>
        /// <exception cref="ArgumentException">字节数组长度不足 start+2 时抛出。</exception>
        [Description("字节数组中截取转成16位无符号整型")]
        public static ushort GetUShortFromByteArray(byte[] value, int start = 0, DataFormat dataFormat = DataFormat.ABCD)
        {
            // 按 dataFormat 归一成小端顺序，供 x86 上的 BitConverter 使用
            byte[] data = ByteArrayLib.Get2BytesFromByteArray(value, start, dataFormat);
            // 无符号解析，不会把最高位当作符号位
            return BitConverter.ToUInt16(data, 0);
        }

        /// <summary>
        /// 把整个字节数组按每 2 字节一组，批量转换成 ushort 数组。
        /// </summary>
        /// <param name="value">源字节数组，长度必须是 2 的倍数。</param>
        /// <param name="type">每一组的字节顺序，默认 ABCD。</param>
        /// <returns>长度为 value.Length / 2 的 ushort 数组。</returns>
        /// <exception cref="ArgumentNullException">数组为 null，或长度不是偶数时抛出。</exception>
        [Description("将字节数组中截取转成16位无符号整型数组")]
        public static ushort[] GetUShortArrayFromByteArray(byte[] value, DataFormat type = DataFormat.ABCD)
        {
            if (value == null) throw new ArgumentNullException("检查数组长度是否为空");

            if (value.Length % 2 != 0) throw new ArgumentNullException("检查数组长度是否为偶数");

            ushort[] result = new ushort[value.Length / 2];

            // 每组 2 字节，逐个按 dataFormat 解析
            for (int i = 0; i < result.Length; i++)
            {
                result[i] = GetUShortFromByteArray(value, i * 2, type);
            }
            return result;
        }

        /// <summary>
        /// 把形如 "0 100 65535" 的字符串按分隔符拆开，逐个转换成 ushort 数组。
        /// </summary>
        /// <param name="value">待转换字符串，允许首尾空白。</param>
        /// <param name="spilt">分隔符，默认一个空格（参数名拼写为 spilt）。</param>
        /// <returns>ushort 数组；不含分隔符时返回长度为 1 的数组。</returns>
        /// <exception cref="ArgumentNullException">任一项为负数、格式错误或超过 65535 时抛出。</exception>
        [Description("将字符串转转成16位无符号整型数组")]
        public static ushort[] GetUShortArrayFromString(string value, string spilt = " ")
        {
            value = value.Trim();

            List<ushort> result = new List<ushort>();

            try
            {
                if (value.Contains(spilt))
                {
                    string[] str = value.Split(new string[] { spilt }, StringSplitOptions.RemoveEmptyEntries);

                    foreach (var item in str)
                    {
                        // 负数或超范围会抛 OverflowException，由下面的 catch 统一处理
                        result.Add(Convert.ToUInt16(item.Trim()));
                    }
                }
                else
                {
                    result.Add(Convert.ToUInt16(value.Trim()));
                }

                return result.ToArray();
            }
            catch (Exception ex)
            {
                throw new ArgumentNullException("数据转换失败：" + ex.Message);
            }
        }

        /// <summary>
        /// 修改 2 字节数组中的某一位，并返回修改后的 ushort 值。<br/>
        /// 该方法会直接修改传入的 value 数组（原地写入），然后按 dataFormat 解析。
        /// </summary>
        /// <param name="value">长度为 2 的字节数组，会被就地修改。</param>
        /// <param name="offset">位下标：0-7 修改低字节 value[1]，8-15 修改高字节 value[0]。</param>
        /// <param name="bitVal">目标位的值，true 置 1，false 清 0。</param>
        /// <param name="dataFormat">解析时使用的字节顺序，默认 ABCD。</param>
        /// <returns>按 dataFormat 解析出的 ushort 结果。</returns>
        /// <remarks>
        /// 位定位固定按“value[1] 为低字节、value[0] 为高字节”的大端布局处理，
        /// dataFormat 只影响最后的数值解析，不影响改位的位置。
        /// </remarks>
        [Description("设置字节数组某个位")]
        public static ushort SetBitValueFrom2ByteArray(byte[] value, int offset, bool bitVal, DataFormat dataFormat = DataFormat.ABCD)
        {
            // 低 8 位写在第二个字节，高 8 位写在第一个字节
            if (offset >= 0 && offset <= 7)
            {
                value[1] = ByteLib.SetbitValue(value[1], offset, bitVal);
            }
            else
            {
                value[0] = ByteLib.SetbitValue(value[0], offset - 8, bitVal);
            }
            return GetUShortFromByteArray(value, 0, dataFormat);
        }

        /// <summary>
        /// 修改 ushort 数值中的某一位，返回修改后的新 ushort（不修改入参）。
        /// </summary>
        /// <param name="value">原始 ushort 数值。</param>
        /// <param name="offset">位下标，0-15。</param>
        /// <param name="bitVal">目标位的值。</param>
        /// <param name="dataFormat">数值与字节互转时使用的字节顺序，默认 ABCD。</param>
        /// <returns>改位后的 ushort 结果。</returns>
        /// <remarks>
        /// 内部走“ushort → 字节数组 → 改位 → 再转回 ushort”的路径，
        /// 两次转换必须使用同一个 dataFormat，否则字节顺序会被翻转两次。
        /// </remarks>
        [Description("设置16位整型某个位")]
        public static ushort SetBitValueFromUShort(ushort value, int offset, bool bitVal, DataFormat dataFormat = DataFormat.ABCD)
        {
            byte[] data = ByteArrayLib.GetByteArrayFromUShort(value, dataFormat);

            return SetBitValueFrom2ByteArray(data, offset, bitVal, dataFormat);
        }

        /// <summary>
        /// 根据布尔点位的个数，计算需要占用多少个字节（向上取整到字节）。
        /// </summary>
        /// <param name="boolLength">布尔点位个数。</param>
        /// <returns>所需字节数，例如 8 → 1，9 → 2。</returns>
        [Description("通过布尔长度取整数")]
        public static ushort GetByteLengthFromBoolLength(int boolLength)
        {
            return boolLength % 8 == 0 ?(ushort)( boolLength / 8 ):(ushort)( boolLength / 8 + 1);
        }
    }
}
