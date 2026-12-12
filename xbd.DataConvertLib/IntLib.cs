using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace xbd.DataConvertLib
{
    /// <summary>
    /// IntLib：32 位有符号整型（int / Int32，范围 -2147483648~2147483647）与字节数组之间的互转。<br/>
    /// 这是工业通讯里最常用的类型之一（D 寄存器、DINT 变量），
    /// 原始字节可能来自大端 PLC，也可能来自小端设备，由 DataFormat 指定后统一归一解析。
    /// </summary>
    /// <remarks>
    /// 字节序说明：<br/>
    /// x86 的 BitConverter 只按小端（低字节在前）解释，而 S7 等 PLC 的 DINT 是大端（高字节在前）。<br/>
    /// 因此本类先调用 ByteArrayLib.Get4BytesFromByteArray 把 4 个字节重排成小端顺序，
    /// 再交给 BitConverter.ToInt32，保证 ABCD 与 DCBA 两种来源都能得到正确数值。
    /// </remarks>
    [Description("Int类型数据转换类")]
    public class IntLib
    {
        /// <summary>
        /// 从字节数组的 start 位置截取 4 个字节，按 dataFormat 指定的字节序解析成 int。
        /// </summary>
        /// <param name="value">源字节数组，长度至少为 start+4。</param>
        /// <param name="start">起始字节下标，默认 0。</param>
        /// <param name="dataFormat">源数据的字节顺序，默认 ABCD（大端，PLC 常用）。</param>
        /// <returns>解析出的 32 位有符号整数。</returns>
        /// <exception cref="ArgumentException">字节数组长度不足 start+4 时抛出。</exception>
        [Description("字节数组中截取转成32位整型")]
        public static int GetIntFromByteArray(byte[] value, int start = 0, DataFormat dataFormat = DataFormat.ABCD)
        {
            // ABCD 会被整体反转为 DCBA（小端），正好符合 x86 的内存布局；
            // CDAB/BADC 则只做部分翻转，用于处理“字/字节错位”的设备
            byte[] data = ByteArrayLib.Get4BytesFromByteArray(value, start, dataFormat);
            return BitConverter.ToInt32(data, 0);
        }

        /// <summary>
        /// 把整个字节数组按每 4 字节一组，批量转换成 int 数组。
        /// </summary>
        /// <param name="value">源字节数组，长度必须是 4 的倍数。</param>
        /// <param name="dataFormat">每一组的字节顺序，默认 ABCD。</param>
        /// <returns>长度为 value.Length / 4 的 int 数组。</returns>
        /// <exception cref="ArgumentNullException">数组为 null，或长度不是 4 的倍数时抛出。</exception>
        [Description("将字节数组中截取转成32位整型数组")]
        public static int[] GetIntArrayFromByteArray(byte[] value, DataFormat dataFormat = DataFormat.ABCD)
        {
            if (value == null) throw new ArgumentNullException("检查数组长度是否为空");

            if (value.Length % 4 != 0) throw new ArgumentNullException("检查数组长度是否为4的倍数");

            int[] values = new int[value.Length / 4];

            // 每组 4 字节，按 dataFormat 逐个解析
            for (int i = 0; i < value.Length / 4; i++)
            {
                values[i] = GetIntFromByteArray(value, 4 * i, dataFormat);
            }

            return values;
        }

        /// <summary>
        /// 把形如 "1000 -5 2147483647" 的字符串按分隔符拆开，逐个转换成 int 数组。
        /// </summary>
        /// <param name="value">待转换字符串，允许首尾空白。</param>
        /// <param name="spilt">分隔符，默认一个空格（参数名拼写为 spilt）。</param>
        /// <returns>int 数组；不含分隔符时返回长度为 1 的数组。</returns>
        /// <exception cref="ArgumentNullException">任一项格式错误或超出 int 范围时抛出。</exception>
        [Description("将字符串转转成32位整型数组")]
        public static int[] GetIntArrayFromString(string value, string spilt = " ")
        {
            value = value.Trim();

            List<int> result = new List<int>();

            try
            {
                if (value.Contains(spilt))
                {
                    string[] str = value.Split(new string[] { spilt }, StringSplitOptions.RemoveEmptyEntries);

                    foreach (var item in str)
                    {
                        result.Add(Convert.ToInt32(item.Trim()));
                    }
                }
                else
                {
                    result.Add(Convert.ToInt32(value.Trim()));
                }

                return result.ToArray();
            }
            catch (Exception ex)
            {
                // 统一包装，保留原始错误信息便于现场排查是哪个数填错了
                throw new ArgumentNullException("数据转换失败：" + ex.Message);
            }
        }

        /// <summary>
        /// 根据布尔点位的个数，计算需要占用多少个字节（向上取整到字节）。
        /// </summary>
        /// <param name="boolLength">布尔点位个数。</param>
        /// <returns>所需字节数，例如 16 → 2，17 → 3。</returns>
        [Description("通过布尔长度取整数")]
        public static int GetByteLengthFromBoolLength(int boolLength)
        {
            return boolLength % 8 == 0 ? boolLength / 8 : boolLength / 8 + 1;
        }
    }
}
