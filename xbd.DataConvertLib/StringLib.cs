using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace xbd.DataConvertLib
{
    /// <summary>
    /// StringLib：字符串与字节数组之间的互转工具类。<br/>
    /// 覆盖三类场景：<br/>
    /// 1）按指定编码（ASCII/GBK/UTF-8 等）把字节解码成字符串，或反向编码；<br/>
    /// 2）把字节数组转成 "01 FF A0" 形式的十六进制文本，便于日志与调试；<br/>
    /// 3）处理西门子 S7String 这种“带长度头”的特殊字符串格式。<br/>
    /// 另外提供把任意类型数组拼成带分隔符字符串的泛型方法。
    /// </summary>
    [Description("字符串类型数据转换类")]
    public class StringLib
    {

        /// <summary>
        /// 用 BitConverter 把字节数组的指定片段转成“连字符分隔”的十六进制字符串，如 "01-FF-A0"。
        /// </summary>
        /// <param name="value">源字节数组。</param>
        /// <param name="start">起始字节下标。</param>
        /// <param name="count">要转换的字节数。</param>
        /// <returns>形如 "01-FF-A0" 的字符串（分隔符固定为 '-'，不可自定义）。</returns>
        /// <exception cref="ArgumentException">start/count 超出数组范围时由 BitConverter 抛出。</exception>
        [Description("将字节数组转换成字符串")]
        public static string GetStringFromByteArrayByBitConvert(byte[] value, int start, int count)
        {
            return BitConverter.ToString(value, start, count);
        }

        /// <summary>
        /// 用 BitConverter 把整个字节数组转成“连字符分隔”的十六进制字符串。
        /// </summary>
        /// <param name="value">源字节数组。</param>
        /// <returns>形如 "01-FF-A0" 的字符串。</returns>
        [Description("将字节数组转换成字符串")]
        public static string GetStringFromByteArrayByBitConvert(byte[] value)
        {
            return BitConverter.ToString(value, 0, value.Length);
        }

        /// <summary>
        /// 按指定编码把字节数组的一段解码成字符串（例如 GBK 解析中文、ASCII 解析英文）。
        /// </summary>
        /// <param name="value">源字节数组。</param>
        /// <param name="start">起始字节下标。</param>
        /// <param name="count">要解码的字节数。</param>
        /// <param name="encoding">编码格式，如 Encoding.ASCII、Encoding.GetEncoding("GBK")。</param>
        /// <returns>解码后的字符串。</returns>
        /// <exception cref="ArgumentException">start/count 超出数组范围时抛出。</exception>
        [Description("将字节数组转换成带编码格式字符串")]
        public static string GetStringFromByteArrayByEncoding(byte[] value, int start, int count, Encoding encoding)
        {
            // 先截取目标片段，再交给编码器解码
            return encoding.GetString(ByteArrayLib.GetByteArrayFromByteArray(value, start, count));
        }

        /// <summary>
        /// 按指定编码把整个字节数组解码成字符串。
        /// </summary>
        /// <param name="value">源字节数组。</param>
        /// <param name="encoding">编码格式。</param>
        /// <returns>解码后的字符串。</returns>
        [Description("将字节数组转换成带编码格式字符串")]
        public static string GetStringFromByteArrayByEncoding(byte[] value,  Encoding encoding)
        {
            return encoding.GetString(ByteArrayLib.GetByteArrayFromByteArray(value, 0, value.Length));
        }

        /// <summary>
        /// 把字节数组的指定片段转成十六进制文本，每字节固定 2 位大写（如 "0A FF 10"）。
        /// </summary>
        /// <param name="value">源字节数组。</param>
        /// <param name="start">起始字节下标。</param>
        /// <param name="count">要转换的字节数。</param>
        /// <param name="segment">字节之间的连接符，默认一个空格；传空字符串则得到 "0AFF10"。</param>
        /// <returns>十六进制字符串，末尾不会残留连接符。</returns>
        [Description("根据起始地址和长度将字节数组转换成带16进制字符串")]
        public static string GetHexStringFromByteArray(byte[] value, int start, int count, string segment = " ")
        {
            byte[] b = ByteArrayLib.GetByteArrayFromByteArray(value, start, count);

            StringBuilder stringBuilder = new StringBuilder();

            foreach (var item in b)
            {
                // X2：至少两位、不足补 0 的大写十六进制
                if (segment.Length == 0)
                {
                    stringBuilder.Append(string.Format("{0:X2}", item));
                }
                else
                {
                    stringBuilder.Append(string.Format("{0:X2}{1}", item, segment));
                }
            }

            // 每字节都追加了连接符，最后会多出一个，这里把它截掉
            if (segment.Length != 0 && stringBuilder.Length > 1 && (stringBuilder.ToString().Substring(stringBuilder.Length - segment.Length) == segment))
            {
                stringBuilder.Remove(stringBuilder.Length - segment.Length, segment.Length);
            }

            return stringBuilder.ToString();
        }

        /// <summary>
        /// 把整个字节数组转成十六进制文本（重载：不需要指定 start/count）。
        /// </summary>
        /// <param name="source">源字节数组。</param>
        /// <param name="segment">字节之间的连接符，默认一个空格；传空字符串可得到紧凑格式。</param>
        /// <returns>十六进制字符串，末尾不带连接符。</returns>
        [Description("将整个字节数组转换成带16进制字符串")]
        public static string GetHexStringFromByteArray(byte[] source, string segment = " ")
        {
            return GetHexStringFromByteArray(source, 0, source.Length, segment);
        }

        /// <summary>
        /// 解析西门子 S7String 格式的字节数组（S7 的 string 是带长度头的定长字符串）。<br/>
        /// 内存布局：data[start] = 最大长度，data[start+1] = 实际长度，data[start+2 ...] = 字符内容。
        /// </summary>
        /// <param name="data">源字节数组，至少包含 start+2 个字节。</param>
        /// <param name="start">该 S7String 的起始字节下标（指向“最大长度”那个字节）。</param>
        /// <returns>解码后的字符串（按 GBK 解码）；实际长度为 0 时返回空字符串。</returns>
        /// <remarks>
        /// 固定按 GBK 解码，因为西门子中文字符串常用 GBK 编码。
        /// 该方法不做长度校验，data 过短或实际长度字段异常时会抛 IndexOutOfRange/ArgumentException。
        /// </remarks>
        [Description("将字节数组转换成西门子字符串")]
        public static string GetSiemensStringFromByteArray(byte[] data, int start)
        {
            // start+1 是“实际长度”字节，start 处是“最大长度”，此处只关心实际长度
            int valid = data[start+1];
            if (valid > 0)
            {
                // 字符内容从 start+2 开始，共 valid 个字节，按 GBK 解码
                return Encoding.GetEncoding("GBK").GetString(ByteArrayLib.GetByteArrayFromByteArray(data, start+2, valid));
            }
            else
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// 把任意类型数组的指定片段拼接成字符串（先截取，再调用无 start/length 的重载）。
        /// </summary>
        /// <typeparam name="T">数组元素类型，如 short、float、bool。</typeparam>
        /// <param name="value">源数组。</param>
        /// <param name="start">起始下标。</param>
        /// <param name="length">截取的元素个数。</param>
        /// <param name="segment">元素之间的连接符，默认一个空格。</param>
        /// <returns>拼接后的字符串，末尾不带连接符。</returns>
        /// <exception cref="ArgumentException">start 为负、length 非正、或 start+length 超出数组长度时抛出。</exception>
        [Description("根据起始地址和长度将各种类型数组转换成字符串")]
        public static string GetStringFromValueArray<T>(T[] value, int start, int length, string segment = " ")
        {

            if (start < 0) throw new ArgumentException("开始索引不能为负数");

            if (length <= 0) throw new ArgumentException("长度必须为正数");

            if (value.Length < (start + length)) throw new ArgumentException("字节数组长度不够或开始索引太大");

            T[] result = new T[length];

            Array.Copy(value, start, result, 0, length);

            return GetStringFromValueArray(result, segment);

        }

        /// <summary>
        /// 把整个任意类型数组的每个元素 ToString 后用连接符拼接。
        /// </summary>
        /// <typeparam name="T">数组元素类型。</typeparam>
        /// <param name="value">源数组；空数组返回空字符串。</param>
        /// <param name="segment">元素之间的连接符，默认一个空格；传空字符串则直接首尾相连。</param>
        /// <returns>拼接后的字符串。</returns>
        [Description("各种类型数组转换成字符串")]
        public static string GetStringFromValueArray<T>(T[] value, string segment = " ")
        {
            StringBuilder stringBuilder = new StringBuilder();

            if (value.Length > 0)
            {
                foreach (T item in value)
                {
                    if (segment.Length == 0)
                    {
                        stringBuilder.Append(item.ToString());
                    }
                    else
                    {
                        stringBuilder.Append(item.ToString() + segment.ToString());
                    }
                }
            }

            // 去掉末尾多追加的一个连接符
            if (segment.Length != 0 && stringBuilder.Length > 1 && (stringBuilder.ToString().Substring(stringBuilder.Length - segment.Length) == segment))
            {
                stringBuilder.Remove(stringBuilder.Length - segment.Length, segment.Length);
            }

            return stringBuilder.ToString();
        }

    }
}
