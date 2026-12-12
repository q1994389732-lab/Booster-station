using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace xbd.DataConvertLib
{
    /// <summary>
    /// BitLib：字节与“位”之间的相互转换工具类，用于解析/组装 PLC 的 BOOL 变量。<br/>
    /// 支持三种数据来源：单个 byte、2 字节（一个 WORD/INT）、以及任意 byte 数组（换算成 BitArray）。
    /// 既可以把某一位取出来变成 bool，也可以把一段字节转成 bool 数组。
    /// </summary>
    /// <remarks>
    /// 约定：位下标 offset 从 0 开始，0 表示最低位（LSB）。
    /// 2 字节相关方法带 isLittleEndian 参数，用来决定“哪个字节是低字节”，
    /// 与 S7 等大端设备通信时通常要传 false。
    /// 所有位下标都没有做范围校验，传入 0-7（2 字节时为 0-15）之外的值不会报错，但结果没有意义。
    /// </remarks>
    [Description("Bit类型数据转换类")]
    public class BitLib
    {
        /// <summary>
        /// 取出单个字节的指定位，转换成 bool。
        /// </summary>
        /// <param name="value">源字节。</param>
        /// <param name="offset">位下标，0-7，0 为最低位。</param>
        /// <remarks>偏移位0-7有效，否则结果不正确（不做校验，不会抛异常）。</remarks>
        /// <returns>该位为 1 返回 true，为 0 返回 false。</returns>
        [Description("返回某个字节的指定位")]
        public static bool GetBitFromByte(byte value, int offset)
        {
            // 1 << offset 生成只有目标位为 1 的掩码，与 value 相与后非 0 即表示该位为 1
            return (value & (1 << offset)) != 0;

            //return (data & (byte)Math.Pow(2, offset)) != 0;
        }

        /// <summary>
        /// 从一个“2 字节数组”中取出指定位，位下标范围 0-15。
        /// </summary>
        /// <param name="value">源字节数组，长度至少为 2，只使用前两个字节 value[0]、value[1]。</param>
        /// <param name="offset">位下标，0-15；0-7 落在低字节，8-15 落在高字节。</param>
        /// <param name="isLittleEndian">字节序开关。true（默认）表示小端：value[0] 是低字节；false 表示大端：value[0] 是高字节。</param>
        /// <remarks>偏移位0-15有效，否则结果不正确。</remarks>
        /// <returns>该位为 1 返回 true，否则返回 false。</returns>
        /// <exception cref="ArgumentException">数组长度小于 2 时抛出。</exception>
        [Description("获取字节数组(长度为2)中的指定位")]
        public static bool GetBitFrom2Bytes(byte[] value, int offset, bool isLittleEndian = true)
        {
            if (value.Length < 2) throw new ArgumentException("数组长度小于2");

            // 小端：低字节在前，所以 value[0] 当低字节、value[1] 当高字节
            if (isLittleEndian)
            {
                return GetBitFrom2Bytes(value[1], value[0], offset);
            }
            // 大端：高字节在前（如 S7 PLC 的 WORD），value[0] 当高字节
            else
            {
                return GetBitFrom2Bytes(value[0], value[1], offset);
            }
        }

        /// <summary>
        /// 直接按“高字节 + 低字节”两个 byte 取出指定位，位下标范围 0-15。
        /// </summary>
        /// <param name="high">高字节（对应位 8-15）。</param>
        /// <param name="low">低字节（对应位 0-7）。</param>
        /// <param name="offset">位下标，0-7 取 low 的位，8-15 取 high 的对应位。</param>
        /// <remarks>偏移位0-15有效，否则结果不正确。</remarks>
        /// <returns>该位为 1 返回 true，否则返回 false。</returns>
        [Description("获取高低字节的指定位")]
        public static bool GetBitFrom2Bytes(byte high, byte low, int offset)
        {
            // 0-7 位落在低字节上，直接取 low 的第 offset 位
            if (offset >= 0 && offset <= 7)
            {
                return GetBitFromByte(low, offset);
            }
            // 8-15 位落在高字节上，先减去 8 再按字节位取值
            else
            {
                return GetBitFromByte(high, offset - 8);
            }
        }

        /// <summary>
        /// 从字节数组的指定字节中取出指定位，即“先按下标取字节，再取位”。
        /// </summary>
        /// <param name="value">源字节数组。</param>
        /// <param name="start">字节下标，指定要取哪一个字节。</param>
        /// <param name="offset">该字节内的位下标，0-7。</param>
        /// <remarks>偏移位0-7有效，否则结果不正确。</remarks>
        /// <returns>该位为 1 返回 true，否则返回 false。</returns>
        /// <exception cref="ArgumentException">start 超出数组最后一个下标时抛出。</exception>
        [Description("返回字节数组中某个字节的指定位")]
        public static bool GetBitFromByteArray(byte[] value, int start, int offset)
        {
            // 只校验了上界；start 为负数时会由 value[start] 抛出 IndexOutOfRangeException
            if (start > value.Length - 1) throw new ArgumentException("数组长度不够或开始索引太大");

            return GetBitFromByte(value[start], offset);
        }

        /// <summary>
        /// 从字节数组中连续取 2 个字节（start、start+1）后，再取其中指定位，位下标 0-15。
        /// </summary>
        /// <param name="value">源字节数组，长度至少为 start+2。</param>
        /// <param name="start">起始字节下标，从该位置取 2 个字节。</param>
        /// <param name="offset">位下标，0-15。</param>
        /// <param name="isLittleEndian">字节序开关：true 表示小端（value[start] 为低字节），false 表示大端。</param>
        /// <remarks>偏移位0-15有效，否则结果不正确。</remarks>
        /// <returns>该位为 1 返回 true，否则返回 false。</returns>
        /// <exception cref="ArgumentException">剩余字节不足 2 个时抛出。</exception>
        [Description("返回字节数组中某2个字节的指定位")]
        public static bool GetBitFrom2BytesArray(byte[] value, int start, int offset, bool isLittleEndian = true)
        {
            // start 最大只能是 Length-2，否则不够 2 个字节
            if (start > value.Length - 2) throw new ArgumentException("数组长度不够或开始索引太大");

            // 先把相邻两个字节拷贝成临时数组，再交给按字节序解析的重载
            byte[] array = new byte[] { value[start], value[start + 1] };

            return GetBitFrom2Bytes(array, offset, isLittleEndian);
        }

        /// <summary>
        /// 把一个 short 数值转换成位视图后取出指定位，位下标 0-15。
        /// </summary>
        /// <param name="value">short 数值，内部按内存字节布局展开。</param>
        /// <param name="offset">位下标，0-15。</param>
        /// <param name="isLittleEndian">期望的字节序。true 表示按小端理解；false 表示按大端（PLC 习惯）理解。</param>
        /// <remarks>偏移位0-15有效，否则结果不正确。</remarks>
        /// <returns>该位为 1 返回 true，否则返回 false。</returns>
        [Description("根据一个Short返回指定位")]
        public static bool GetBitFromShort(short value, int offset, bool isLittleEndian = true)
        {
            // BitConverter.GetBytes 在 x86 上固定输出小端字节序，
            // 因此这里把 isLittleEndian 取反传给下层：调用方要大端时，下层按“小端语义”解析这份小端字节，
            // 整体效果等价于把字节顺序翻转。
            return GetBitFrom2Bytes(BitConverter.GetBytes(value), offset, !isLittleEndian);
        }

        /// <summary>
        /// 把一个 ushort 数值转换成位视图后取出指定位，位下标 0-15。
        /// </summary>
        /// <param name="value">ushort 数值，内部按内存字节布局展开。</param>
        /// <param name="offset">位下标，0-15。</param>
        /// <param name="isLittleEndian">期望的字节序；true 为小端，false 为大端（PLC 习惯）。</param>
        /// <remarks>偏移位0-15有效，否则结果不正确。</remarks>
        /// <returns>该位为 1 返回 true，否则返回 false。</returns>
        [Description("根据一个UShort返回指定位")]
        public static bool GetBitFromUShort(ushort value, int offset, bool isLittleEndian = true)
        {
            // 与 GetBitFromShort 同理：BitConverter 输出的是本机小端布局，故此处对字节序取反
            return GetBitFrom2Bytes(BitConverter.GetBytes(value), offset, !isLittleEndian);
        }

        /// <summary>
        /// 把字节数组整体展开成 bool 数组，取前 length 位（从第 0 位开始）。
        /// </summary>
        /// <param name="value">源字节数组。</param>
        /// <param name="length">要转换的位数，不能超过 value.Length * 8。</param>
        /// <returns>长度为 length 的 bool 数组，bools[0] 对应整个数组的第 0 位。</returns>
        [Description("将字节数组转换成布尔数组")]
        public static bool[] GetBitArrayFromByteArray(byte[] value,  int length)
        {
            // start 固定为 0 的简化重载
            return GetBitArrayFromByteArray(value,0,length);
        }


        /// <summary>
        /// 从字节数组的指定位偏移处开始，取 length 个位组成 bool 数组。
        /// </summary>
        /// <param name="value">源字节数组。</param>
        /// <param name="start">起始位下标（注意是按“位”计，不是按字节），从 0 开始。</param>
        /// <param name="length">要取出的位数。</param>
        /// <returns>bool 数组，长度为 length。</returns>
        /// <exception cref="ArgumentException">
        /// length 小于等于 0、start 为负数、或 start + length 超过总位数（value.Length * 8）时抛出。
        /// </exception>
        /// <remarks>
        /// 内部使用 BitArray，其位序为“字节 0 的 bit0 在最前”，与 GetBitFromByte(value, 0) 的语义一致。
        /// </remarks>
        [Description("将字节数组转换成布尔数组")]
        public static bool[] GetBitArrayFromByteArray(byte[] value, int start, int length)
        {
            if (length <= 0) throw new ArgumentException("长度必须为正数");

            if (start < 0) throw new ArgumentException("开始索引必须为非负数");

            // 总位数 = 字节数 * 8，超出范围直接报错
            if (start + length > value.Length * 8) throw new ArgumentException("数组长度不够或长度太大");

            var bitArr = new BitArray(value);

            var bools = new bool[length];

            // 从 start 位开始逐个拷出
            for (var i = 0; i < length; i++)
            {
                bools[i] = bitArr[i + start];
            }
            return bools;
        }

        /// <summary>
        /// 把整个字节数组全部展开成 bool 数组（位数 = 字节数 * 8）。
        /// </summary>
        /// <param name="value">源字节数组。</param>
        /// <returns>长度为 value.Length * 8 的 bool 数组。</returns>
        [Description("将字节数组转换成布尔数组")]
        public static bool[] GetBitArrayFromByteArray(byte[] value)
        {
            return GetBitArrayFromByteArray(value, value.Length * 8);
        }

        /// <summary>
        /// 把 1 个字节展开成 8 个 bool，bit0 在最前。
        /// </summary>
        /// <param name="value">源字节。</param>
        /// <returns>长度为 8 的 bool 数组。</returns>
        [Description("将一个字节转换成布尔数组")]
        public static bool[] GetBitArrayFromByte(byte value)
        {
            return GetBitArrayFromByteArray(new byte[] { value });
        }

        /// <summary>
        /// 从已有的 bool 数组中截取一段，等价于对 bool 数组做 Array.Copy。
        /// </summary>
        /// <param name="value">源 bool 数组。</param>
        /// <param name="start">起始下标。</param>
        /// <param name="length">截取长度。</param>
        /// <returns>新的 bool 数组，长度为 length。</returns>
        /// <exception cref="ArgumentException">start 为负、length 非正、或 start+length 超出源数组长度时抛出。</exception>
        [Description("根据位开始和长度截取布尔数组")]
        public static bool[] GetBitArrayFromBitArray(bool[] value, int start, int length)
        {
            if (start < 0) throw new ArgumentException("开始索引不能为负数");

            if (length <= 0) throw new ArgumentException("长度必须为正数");

            if (value.Length < (start + length)) throw new ArgumentException("数组长度不够或开始索引太大");

            bool[] result = new bool[length];

            Array.Copy(value, start, result, 0, length);

            return result;
        }

        /// <summary>
        /// 从 bool 数组中取指定下标的一个元素。
        /// </summary>
        /// <param name="value">源 bool 数组。</param>
        /// <param name="start">下标，从 0 开始。</param>
        /// <returns>该下标处的布尔值。</returns>
        /// <exception cref="ArgumentException">start 超出数组最后一个下标时抛出。</exception>
        [Description("从布尔数组中截取某个布尔")]
        public static bool GetBitFromBitArray(bool[] value, int start)
        {
            if (start > value.Length - 1) throw new ArgumentException("布尔数组长度不够或开始索引太大");

            return value[start];
        }


        /// <summary>
        /// 把形如 "1 0 1 1" 的字符串按分隔符拆开，逐个转成 bool 数组。
        /// </summary>
        /// <param name="value">待转换字符串，允许首尾有空白。</param>
        /// <param name="spilt">分隔符，默认一个空格（注意参数名拼写为 spilt，全库统一如此）。</param>
        /// <returns>bool 数组；字符串中不含分隔符时返回长度为 1 的数组。</returns>
        /// <remarks>
        /// 单项判定规则见 IsBoolean：只有 "1" 或 "true"（忽略大小写）算 true，
        /// 其余内容（包括 "0"、"false"、乱码）一律算 false。
        /// </remarks>
        [Description("将字符串按照指定的分隔符转换成布尔数组")]
        public static bool[] GetBitArrayFromBitArrayString(string value, string spilt = " ")
        {
            value = value.Trim();

            List<bool> result = new List<bool>();

            if (value.Contains(spilt))
            {
                // 去掉空项，避免连续分隔符产生空字符串
                string[] strings = value.Split(new string[] { spilt }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string item in strings)
                {
                    result.Add(IsBoolean(item));
                }
            }
            else
            {
                // 只有一个值，直接判定
                result.Add(IsBoolean(value));
            }

            return result.ToArray();
        }

        /// <summary>
        /// 判断字符串是否表示“真”。仅 "1" 和 "true"（不区分大小写）返回 true。
        /// </summary>
        /// <param name="value">布尔字符串。</param>
        /// <returns>"1" 或 "true" 返回 true，其它内容一律返回 false。</returns>
        [Description("判断是否为布尔")]
        public static bool IsBoolean(string value)
        {
            return value == "1" || value.ToLower() == "true";
        }
    }
}
