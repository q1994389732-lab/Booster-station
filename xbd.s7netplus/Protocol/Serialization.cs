using System;
using System.Collections.Generic;
using xbd.s7netplus.Types;

namespace xbd.s7netplus.Protocol
{
    /// <summary>
    /// S7 报文序列化辅助：把 C# 值转换成 PLC 字节序（大端），以及在报文中按偏移写入地址/字。
    /// <para>中文说明：所有多字节数值都是大端序（高字节在前），与 C# 的小端内存布局相反。</para>
    /// </summary>
    internal static class Serialization
    {
        /// <summary>从指定下标读取 2 字节并按大端序组合成 ushort。</summary>
        /// <param name="buf">报文缓冲区。</param>
        /// <param name="index">起始下标（高字节位置）。</param>
        /// <returns>组合后的 16 位无符号值。</returns>
        public static ushort GetWordAt(IList<byte> buf, int index)
        {
            return (ushort)((buf[index] << 8) + buf[index]);
        }

        /// <summary>
        /// 序列化一个 <see cref="DataItem"/> 的值：字符串按 S7String/S7WString/普通 Char 数组分别处理，
        /// 其它类型统一交给 SerializeValue。
        /// </summary>
        /// <param name="dataItem">待写入的数据项，Value 不能为 null。</param>
        /// <returns>大端序的字节序列。</returns>
        /// <exception cref="Exception">Value 为 null 时抛出。</exception>
        public static byte[] SerializeDataItem(DataItem dataItem)
        {
            if (dataItem.Value == null)
            {
                throw new Exception($"DataItem.Value is null, cannot serialize. StartAddr={dataItem.StartByteAdr} VarType={dataItem.VarType}");
            }

            if (dataItem.Value is string s)
            {
                switch (dataItem.VarType)
                {
                    case VarType.S7String:
                        return S7String.ToByteArray(s, dataItem.Count);
                    case VarType.S7WString:
                        return S7WString.ToByteArray(s, dataItem.Count);
                    default:
                        return Types.String.ToByteArray(s, dataItem.Count);
                }
            }
            return SerializeValue(dataItem.Value);
        }

        /// <summary>
        /// 按运行时类型把 C# 值转换成 S7 字节序列（大端序）。
        /// <para>支持 Boolean/Byte/Int16/UInt16/Int32/UInt32/Single/Double/DateTime 及对应数组、Byte[]、String。</para>
        /// </summary>
        /// <param name="value">待序列化的值。</param>
        /// <returns>可直接写入 DB 的字节序列。</returns>
        /// <exception cref="InvalidVariableTypeException">类型不被支持时抛出。</exception>
        public static byte[] SerializeValue(object value)
        {
            switch (value.GetType().Name)
            {
                case "Boolean":
                    return new[] { (byte)((bool)value ? 1 : 0) };
                case "Byte":
                    return Types.Byte.ToByteArray((byte)value);
                case "Int16":
                    return Types.Int.ToByteArray((Int16)value);
                case "UInt16":
                    return Types.Word.ToByteArray((UInt16)value);
                case "Int32":
                    return Types.DInt.ToByteArray((Int32)value);
                case "UInt32":
                    return Types.DWord.ToByteArray((UInt32)value);
                case "Single":
                    return Types.Real.ToByteArray((float)value);
                case "Double":
                    return Types.LReal.ToByteArray((double)value);
                case "DateTime":
                    return Types.DateTime.ToByteArray((System.DateTime)value);
                case "Byte[]":
                    return (byte[])value;
                case "Int16[]":
                    return Types.Int.ToByteArray((Int16[])value);
                case "UInt16[]":
                    return Types.Word.ToByteArray((UInt16[])value);
                case "Int32[]":
                    return Types.DInt.ToByteArray((Int32[])value);
                case "UInt32[]":
                    return Types.DWord.ToByteArray((UInt32[])value);
                case "Single[]":
                    return Types.Real.ToByteArray((float[])value);
                case "Double[]":
                    return Types.LReal.ToByteArray((double[])value);
                case "String":
                    // Hack: This is backwards compatible with the old code, but functionally it's broken
                    // if the consumer does not pay attention to string length.
                    var stringVal = (string)value;
                    return Types.String.ToByteArray(stringVal, stringVal.Length);
                case "DateTime[]":
                    return Types.DateTime.ToByteArray((System.DateTime[])value);
                case "DateTimeLong[]":
                    return Types.DateTimeLong.ToByteArray((System.DateTime[])value);
                // 未列出的类型无法映射到 S7 数据类型，直接抛出内部异常由上层包装
                default:
                    throw new InvalidVariableTypeException();
            }
        }

        /// <summary>
        /// 把“字节偏移 + 位号”换算成 S7 的 24 位位偏移（startByte * 8 + bitNumber），
        /// 并按大端序写入缓冲区的 index..index+2 三个字节。
        /// </summary>
        /// <param name="buffer">目标报文缓冲区。</param>
        /// <param name="index">写入位置（3 字节空间的起始下标）。</param>
        /// <param name="startByte">起始字节偏移。</param>
        /// <param name="bitNumber">位号（0-7，非位寻址传 0）。</param>
        public static void SetAddressAt(ByteArray buffer, int index, int startByte, byte bitNumber)
        {
            var start = startByte * 8 + bitNumber;
            buffer[index + 2] = (byte)start;
            start >>= 8;
            buffer[index + 1] = (byte)start;
            start >>= 8;
            buffer[index] = (byte)start;
        }

        /// <summary>把 16 位值按大端序写入缓冲区的 index、index+1 两个字节。</summary>
        /// <param name="buffer">目标报文缓冲区。</param>
        /// <param name="index">高字节写入位置。</param>
        /// <param name="value">要写入的值。</param>
        public static void SetWordAt(ByteArray buffer, int index, ushort value)
        {
            buffer[index] = (byte)(value >> 8);
            buffer[index + 1] = (byte)value;
        }
    }
}
