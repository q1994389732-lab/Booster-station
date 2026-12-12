using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace xbd.DataConvertLib
{
    /// <summary>
    /// ShortLib：16 位有符号整型（short / Int16，范围 -32768~32767）与字节数组之间的互转。<br/>
    /// 输入字节数组可以是 PLC 的大端（ABCD）布局，也可以是 x86 的小端（DCBA）布局，
    /// 由 DataFormat 参数指定，内部统一转换成 x86 小端后再交给 BitConverter 解析。
    /// 另外提供“批量转换”“字符串转换”“按位修改”等辅助方法。
    /// </summary>
    /// <remarks>
    /// 字节序说明：<br/>
    /// C# 的 BitConverter 在 x86/x64 上只认小端（低字节在低地址）。<br/>
    /// 所以本类先用 ByteArrayLib.Get2BytesFromByteArray 按 dataFormat 把字节重排成“小端顺序”，
    /// 再调用 BitConverter.ToInt16，从而屏蔽大小端差异。
    /// </remarks>
    [Description("Short类型数据转换类")]
    public class ShortLib
    {
        /// <summary>
        /// 从字节数组的 start 位置截取 2 个字节，按 dataFormat 指定的字节序解析成 short。
        /// </summary>
        /// <param name="value">源字节数组，长度至少为 start+2。</param>
        /// <param name="start">起始字节下标，默认 0。</param>
        /// <param name="dataFormat">源数据的字节顺序，默认 ABCD（大端，PLC 常用）。</param>
        /// <returns>解析出的 16 位有符号整数。</returns>
        /// <exception cref="ArgumentException">字节数组长度不足 start+2 时抛出。</exception>
        [Description("字节数组中截取转成16位整型")]
        public static short GetShortFromByteArray(byte[] value, int start = 0, DataFormat dataFormat = DataFormat.ABCD)
        {
            // 第一步：按 dataFormat 把 2 个字节重排成 x86 能直接读的小端顺序（ABCD/CDAB 会被反转）
            byte[] data = ByteArrayLib.Get2BytesFromByteArray(value, start, dataFormat);
            // 第二步：小端字节序交给 BitConverter 还原成 short
            return BitConverter.ToInt16(data, 0);
        }

        /// <summary>
        /// 把整个字节数组按每 2 字节一组，批量转换成 short 数组。
        /// </summary>
        /// <param name="value">源字节数组，长度必须是 2 的倍数。</param>
        /// <param name="type">每一组的字节顺序，默认 ABCD。</param>
        /// <returns>长度为 value.Length / 2 的 short 数组。</returns>
        /// <exception cref="ArgumentNullException">数组为 null，或长度不是偶数时抛出。</exception>
        [Description("将字节数组中截取转成16位整型数组")]
        public static short[] GetShortArrayFromByteArray(byte[] value, DataFormat type = DataFormat.ABCD)
        {
            if (value == null) throw new ArgumentNullException("检查数组长度是否为空");

            if (value.Length % 2 != 0) throw new ArgumentNullException("检查数组长度是否为偶数");

            short[] result = new short[value.Length / 2];

            // 每组 2 字节，按 dataFormat 逐个解析
            for (int i = 0; i < result.Length; i++)
            {
                result[i] = GetShortFromByteArray(value, i * 2, type);
            }
            return result;
        }

        /// <summary>
        /// 把形如 "100 -20 3000" 的字符串按分隔符拆开，逐个转换成 short 数组。
        /// </summary>
        /// <param name="value">待转换字符串，允许首尾空白。</param>
        /// <param name="spilt">分隔符，默认一个空格（参数名拼写为 spilt）。</param>
        /// <returns>short 数组；不含分隔符时返回长度为 1 的数组。</returns>
        /// <exception cref="ArgumentNullException">任一项无法转换成 short（格式错误或超出范围）时抛出，原始异常信息会拼在消息里。</exception>
        [Description("将字符串转转成16位整型数组")]
        public static short[] GetShortArrayFromString(string value, string spilt = " ")
        {
            value = value.Trim();

            List<short> result = new List<short>();

            try
            {
                if (value.Contains(spilt))
                {
                    // 去掉空项，避免连续分隔符产生空字符串
                    string[] str = value.Split(new string[] { spilt }, StringSplitOptions.RemoveEmptyEntries);

                    foreach (var item in str)
                    {
                        result.Add(Convert.ToInt16(item.Trim()));
                    }
                }
                else
                {
                    result.Add(Convert.ToInt16(value.Trim()));
                }

                return result.ToArray();
            }
            catch (Exception ex)
            {
                // 统一包装成 ArgumentNullException，保留原始错误描述
                throw new ArgumentNullException("数据转换失败：" + ex.Message);
            }
        }

        /// <summary>
        /// 修改 2 字节数组中的某一位，并返回修改后的 short 值。<br/>
        /// 注意：该方法会直接修改传入的 value 数组（原地写入），然后按 dataFormat 解析。
        /// </summary>
        /// <param name="value">长度为 2 的字节数组，会被就地修改。</param>
        /// <param name="offset">位下标：0-7 修改低字节 value[1]，8-15 修改高字节 value[0]。</param>
        /// <param name="bitVal">目标位的值，true 置 1，false 清 0。</param>
        /// <param name="dataFormat">解析时使用的字节顺序，默认 ABCD。</param>
        /// <returns>按 dataFormat 解析出的 short 结果。</returns>
        /// <remarks>
        /// 这里把 value[1] 当作低字节、value[0] 当作高字节，即按“大端布局”定位位；
        /// 与 dataFormat 参数只影响最后的解析，不影响改位的目标位置。
        /// </remarks>
        [Description("设置字节数组某个位")]
        public static short SetBitValueFrom2ByteArray(byte[] value, int offset, bool bitVal, DataFormat dataFormat = DataFormat.ABCD)
        {
            // 0-7 位属于低字节（数组第 2 个元素），8-15 位属于高字节（数组第 1 个元素）
            if (offset >= 0 && offset <= 7)
            {
                value[1] = ByteLib.SetbitValue(value[1], offset, bitVal);
            }
            else
            {
                value[0] = ByteLib.SetbitValue(value[0], offset - 8, bitVal);
            }
            return GetShortFromByteArray(value, 0, dataFormat);
        }

        /// <summary>
        /// 修改 short 数值中的某一位，返回修改后的新 short（不修改入参）。
        /// </summary>
        /// <param name="value">原始 short 数值。</param>
        /// <param name="offset">位下标，0-15。</param>
        /// <param name="bitVal">目标位的值。</param>
        /// <param name="dataFormat">数值与字节互转时使用的字节顺序，默认 ABCD。</param>
        /// <returns>改位后的 short 结果。</returns>
        /// <remarks>
        /// 实现方式是“short → 字节数组 → 改位 → 再解析回 short”，
        /// 因此两次转换必须使用同一个 dataFormat，否则字节会被二次翻转。
        /// </remarks>
        [Description("设置16位整型某个位")]
        public static short SetBitValueFromShort(short value, int offset, bool bitVal, DataFormat dataFormat = DataFormat.ABCD)
        {
            byte[] data = ByteArrayLib.GetByteArrayFromShort(value, dataFormat);

            return SetBitValueFrom2ByteArray(data, offset, bitVal, dataFormat);
        }

        /// <summary>
        /// 根据布尔点位的个数，计算需要占用多少个字节（向上取整到字节）。
        /// </summary>
        /// <param name="boolLength">布尔点位个数，例如 10 个 BOOL。</param>
        /// <returns>所需字节数，例如 10 → 2。</returns>
        [Description("通过布尔长度取整数")]
        public static short GetByteLengthFromBoolLength(int boolLength)
        {
            // 能被 8 整除则正好占 boolLength/8 个字节，否则多占 1 个字节
            return boolLength % 8 == 0 ? (short)(boolLength / 8) : (short)(boolLength / 8 + 1);
        }
    }
}
