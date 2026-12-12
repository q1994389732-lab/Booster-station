using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace xbd.DataConvertLib
{
    /// <summary>
    /// DoubleLib：64 位双精度浮点数（double / Double，遵循 IEEE 754）与字节数组之间的互转。<br/>
    /// 用于 PLC 的 LREAL 变量，或上位机内部需要更高精度计算的场合。
    /// 一个 double 占 8 个字节，字节序处理方式与 float 相同，只是长度翻倍。
    /// </summary>
    /// <remarks>
    /// 字节序说明：<br/>
    /// .NET 的 BitConverter.ToDouble 在 x86/x64 上按小端读取，
    /// 而 PLC 的 LREAL 通常是大端（ABCD），因此必须先用
    /// ByteArrayLib.Get8BytesFromByteArray 按 DataFormat 重排成小端，再交给 BitConverter。
    /// </remarks>
    [Description("Double类型数据转换类")]
    public class DoubleLib
    {
        /// <summary>
        /// 从字节数组的 start 位置截取 8 个字节，按 dataFormat 指定的字节序解析成 double。
        /// </summary>
        /// <param name="value">源字节数组，长度至少为 start+8。</param>
        /// <param name="start">起始字节下标（起始位置），默认 0。</param>
        /// <param name="dataFormat">源数据的字节顺序，默认 ABCD（大端）。</param>
        /// <returns>解析出的双精度浮点数值。</returns>
        /// <exception cref="ArgumentException">字节数组长度不足 start+8 时抛出。</exception>
        [Description("将字节数组中某8个字节转换成Double类型")]
        public static double GetDoubleFromByteArray(byte[] value, int start = 0, DataFormat dataFormat = DataFormat.ABCD)
        {
            // 与 FloatLib 同理：PLC 大端 vs x86 小端，需要先做 8 字节重排，
            // 否则 IEEE 754 的阶码/尾数会整体错位，解析结果毫无意义
            byte[] data = ByteArrayLib.Get8BytesFromByteArray(value, start, dataFormat);
            return BitConverter.ToDouble(data, 0);
        }

        /// <summary>
        /// 把整个字节数组按每 8 字节一组，批量转换成 double 数组。
        /// </summary>
        /// <param name="value">源字节数组，长度必须是 8 的倍数。</param>
        /// <param name="dataFormat">每一组的字节顺序，默认 ABCD。</param>
        /// <returns>长度为 value.Length / 8 的 double 数组。</returns>
        /// <exception cref="ArgumentNullException">数组为 null，或长度不是 8 的倍数时抛出。</exception>
        [Description("将字节数组转换成Double数组")]
        public static double[] GetDoubleArrayFromByteArray(byte[] value, DataFormat dataFormat = DataFormat.ABCD)
        {
            if (value == null) throw new ArgumentNullException("检查数组长度是否为空");

            if (value.Length % 8 != 0) throw new ArgumentNullException("检查数组长度是否为8的倍数");

            double[] values = new double[value.Length / 8];

            // 每组 8 字节，按 dataFormat 逐个解析
            for (int i = 0; i < value.Length / 8; i++)
            {
                values[i] = GetDoubleFromByteArray(value, 8 * i, dataFormat);
            }

            return values;
        }

        /// <summary>
        /// 把形如 "1.234 -5.6 100" 的字符串按分隔符拆开，逐个转换成 double 数组。
        /// </summary>
        /// <param name="value">Double 字符串，允许首尾空白。</param>
        /// <param name="spilt">分隔符，默认一个空格（参数名拼写为 spilt）。</param>
        /// <returns>双精度浮点数组；不含分隔符时返回长度为 1 的数组。</returns>
        /// <exception cref="ArgumentNullException">任一项格式错误时抛出。</exception>
        [Description("将Double字符串转换成双精度浮点型数组")]
        public static double[] GetDoubleArrayFromString(string value, string spilt = " ")
        {
            value = value.Trim();

            List<double> result = new List<double>();

            try
            {
                if (value.Contains(spilt))
                {
                    string[] str = value.Split(new string[] { spilt }, StringSplitOptions.RemoveEmptyEntries);

                    foreach (var item in str)
                    {
                        result.Add(Convert.ToDouble(item.Trim()));
                    }
                }
                else
                {
                    result.Add(Convert.ToDouble(value.Trim()));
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
