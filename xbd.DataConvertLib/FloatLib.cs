using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace xbd.DataConvertLib
{
    /// <summary>
    /// FloatLib：32 位单精度浮点数（float / Single，遵循 IEEE 754）与字节数组之间的互转。<br/>
    /// 用于 PLC 的 REAL 变量（如温度、压力、流量等模拟量）。<br/>
    /// 浮点数在内存中并不是“十进制数值”，而是符号位 + 8 位阶码 + 23 位尾数的二进制位模式，
    /// 必须依赖 BitConverter 按正确的字节序还原，不能自己用除法拼。
    /// </summary>
    /// <remarks>
    /// 字节序说明：<br/>
    /// x86 的 BitConverter.ToSingle 只接受小端字节序；S7 等 PLC 的 REAL 是大端（ABCD）。<br/>
    /// 因此本类先由 ByteArrayLib.Get4BytesFromByteArray 按 DataFormat 把 4 个字节重排成小端，
    /// 再解析成 float，避免“数值明显不对/变成极小值”的经典大小端问题。
    /// </remarks>
    [Description("Float类型数据转换类")]
    public class FloatLib
    {
        /// <summary>
        /// 从字节数组的 start 位置截取 4 个字节，按 dataFormat 指定的字节序解析成 float。
        /// </summary>
        /// <param name="value">源字节数组，长度至少为 start+4。</param>
        /// <param name="start">起始字节下标，默认 0。</param>
        /// <param name="dataFormat">源数据的字节顺序，默认 ABCD（大端，PLC 的 REAL 常用）。</param>
        /// <returns>解析出的单精度浮点数。</returns>
        /// <exception cref="ArgumentException">字节数组长度不足 start+4 时抛出。</exception>
        [Description("将字节数组中某4个字节转换成Float类型")]
        public static float GetFloatFromByteArray(byte[] value, int start = 0, DataFormat dataFormat = DataFormat.ABCD)
        {
            // 字节序问题（重点）：
            // S7/Modbus 等 PLC 侧的 REAL 通常是 Big-Endian（ABCD，高字节在前），
            // 而 x86/x64 的 CPU 与 .NET 的 BitConverter 都是 Little-Endian（低字节在前）。
            // 如果直接把 PLC 的 4 个字节丢给 BitConverter.ToSingle，会得到完全错误的数值，
            // 所以这里先按 dataFormat 做字节重排（ABCD 会整体反转成 DCBA），再解析。
            byte[] b = ByteArrayLib.Get4BytesFromByteArray(value, start, dataFormat);
            // 此时 b 已是小端顺序，BitConverter 能正确还原 IEEE 754 单精度值
            return BitConverter.ToSingle(b, 0);
        }

        /// <summary>
        /// 把整个字节数组按每 4 字节一组，批量转换成 float 数组。
        /// </summary>
        /// <param name="value">源字节数组，长度必须是 4 的倍数。</param>
        /// <param name="dataFormat">每一组的字节顺序，默认 ABCD。</param>
        /// <returns>长度为 value.Length / 4 的 float 数组。</returns>
        /// <exception cref="ArgumentNullException">数组为 null，或长度不是 4 的倍数时抛出。</exception>
        [Description("将字节数组转换成Float数组")]
        public static float[] GetFloatArrayFromByteArray(byte[] value, DataFormat dataFormat = DataFormat.ABCD)
        {
            if (value == null) throw new ArgumentNullException("检查数组长度是否为空");

            if (value.Length % 4 != 0) throw new ArgumentNullException("检查数组长度是否为4的倍数");

            float[] values = new float[value.Length / 4];

            // 每组 4 字节，按 dataFormat 逐个解析
            for (int i = 0; i < value.Length / 4; i++)
            {
                values[i] = GetFloatFromByteArray(value, 4 * i, dataFormat);
            }

            return values;
        }

        /// <summary>
        /// 把形如 "1.5 -0.25 100" 的字符串按分隔符拆开，逐个转换成 float 数组。
        /// </summary>
        /// <param name="value">Float 字符串，允许首尾空白。</param>
        /// <param name="spilt">分隔符，默认一个空格（参数名拼写为 spilt）。</param>
        /// <returns>单精度浮点数组；不含分隔符时返回长度为 1 的数组。</returns>
        /// <exception cref="ArgumentNullException">任一项格式错误（如写了非法字符）时抛出。</exception>
        /// <remarks>使用当前区域文化解析，小数点符号需与系统区域设置一致。</remarks>
        [Description("将Float字符串转换成单精度浮点型数组")]
        public static float[] GetFloatArrayFromString(string value, string spilt = " ")
        {
            value = value.Trim();

            List<float> result = new List<float>();

            try
            {
                if (value.Contains(spilt))
                {
                    string[] str = value.Split(new string[] { spilt }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (var item in str)
                    {
                        result.Add(Convert.ToSingle(item.Trim()));
                    }
                }
                else
                {
                    result.Add(Convert.ToSingle(value.Trim()));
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
