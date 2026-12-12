using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace xbd.DataConvertLib
{
    /// <summary>
    /// ByteLib：单字节（byte）级别的操作工具类。<br/>
    /// 主要提供两类能力：<br/>
    /// 1）按位读写：把 byte 的某一位取出来 / 置 0 或置 1，对应 PLC 中的 BOOL 变量；<br/>
    /// 2）从字节数组中取出指定下标的一个字节，或把 8 个 bool 打包成 1 个 byte。
    /// </summary>
    /// <remarks>
    /// 本类只处理 1 个字节（8 位），不涉及多字节的字节序问题；
    /// 需要按大端/小端解析 2/4/8 字节时，请使用 ByteArrayLib、ShortLib、IntLib 等类。
    /// </remarks>
    [Description("Byte类型数据转换类")]
    public class ByteLib
    {
        /// <summary>
        /// 将字节中的某个位赋值（把第 offset 位置 1 或清 0，其余位保持不变）。
        /// </summary>
        /// <param name="value">原始字节，其余位以它为基准。</param>
        /// <param name="offset">位下标，0 表示最低位（LSB），7 表示最高位（MSB）。超出 0-7 时结果无意义。</param>
        /// <param name="bitValue">目标位的值：true 表示置 1，false 表示清 0。</param>
        /// <returns>修改后的新字节；入参 value 本身不会被修改（byte 为值类型）。</returns>
        /// <remarks>
        /// bitValue 为 true 时使用“按位或”置位（value | 2^offset）；
        /// 为 false 时使用“按位与取反”清零（value &amp; ~2^offset）。
        /// </remarks>
        [Description("将字节中的某个位赋值")]
        public static byte SetbitValue(byte value, int offset, bool bitValue)
        {
            // bitValue 为真：把第 offset 位置 1（或运算，不影响其它位）
            // bitValue 为假：把第 offset 位清 0（与 ~掩码 运算，不影响其它位）
            return bitValue ? (byte)(value | (byte)Math.Pow(2, offset)) : (byte)(value & ~(byte)Math.Pow(2, offset));
        }

        /// <summary>
        /// 从字节数组中截取指定下标的一个字节。
        /// </summary>
        /// <param name="value">源字节数组，长度必须大于 start。</param>
        /// <param name="start">起始字节下标，从 0 开始。</param>
        /// <returns>该下标处的字节值。</returns>
        /// <exception cref="ArgumentException">当 start 超过数组最后一个下标时抛出，不会返回默认值。</exception>
        [Description("从字节数组中截取某个字节")]
        public static byte GetByteFromByteArray(byte[] value, int start)
        {
            // 越界检查：只校验了“下标越界”，未校验 start 为负数（负数会在下面取值时抛出 IndexOutOfRange）
            if (start > value.Length - 1) throw new ArgumentException("字节数组长度不够或开始索引太大");

            return value[start];
        }

        /// <summary>
        /// 将 8 个 bool 打包成 1 个字节，用于把一组 BOOL 点位合并后写入 PLC。
        /// </summary>
        /// <param name="value">布尔数组，长度必须恰好为 8，value[0] 对应最低位 bit0。</param>
        /// <returns>打包后的字节，其中 bit i = value[i]。</returns>
        /// <exception cref="ArgumentNullException">当数组长度不等于 8 时抛出。</exception>
        [Description("将布尔数组转换成字节数组")]
        public static byte GetByteFromBoolArray(bool[] value)
        {
            // 一个字节只有 8 位，长度不匹配就直接报错，避免静默丢数据
            if (value.Length != 8) throw new ArgumentNullException("检查数组长度是否为8");

            byte result = 0;

            //遍历当前字节的每个位赋值
            for (int i = 0; i < 8; i++)
            {
                result = SetbitValue(result, i, value[i]);
            }
            return result;
        }
    }
}
