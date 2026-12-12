using xbd.s7netplus.Protocol.S7;
using System;

namespace xbd.s7netplus.Types
{
    /// <summary>
    /// Create an instance of a memory block that can be read by using ReadMultipleVars
    /// <para>中文说明：多变量读写的基本单位，描述“读哪个区域、从第几字节开始、什么类型、多少个”。</para>
    /// <para>读取完成后结果写入 <see cref="Value"/>；Count 是元素个数而非字节数。</para>
    /// </summary>
    public class DataItem
    {
        /// <summary>
        /// Memory area to read 
        /// <para>中文：要读取的内存区（DB/Input/Output/Memory/Timer/Counter）。</para>
        /// </summary>
        public DataType DataType { get; set; }

        /// <summary>
        /// Type of data to be read (default is bytes)
        /// <para>中文：变量类型，默认 Byte；决定读取字节数与解码方式。</para>
        /// </summary>
        public VarType VarType { get; set; }

        /// <summary>
        /// Address of memory area to read (example: for DB1 this value is 1, for T45 this value is 45)
        /// <para>中文：区域编号，读 DB1 时为 1（定时器/计数器则为编号本身）。</para>
        /// </summary>
        public int DB { get; set; }

        /// <summary>
        /// Address of the first byte to read
        /// <para>中文：起始字节偏移（按字节计）。</para>
        /// </summary>
        public int StartByteAdr { get; set; }

        /// <summary>
        /// Addess of bit to read from StartByteAdr
        /// <para>中文：位号 0-7，仅 VarType 为 Bit 时有效。</para>
        /// </summary>
        public byte BitAdr { get; set; }

        /// <summary>
        /// Number of variables to read
        /// <para>中文：元素个数（不是字节数），读取字节数 = 元素个数 * 单元素长度。</para>
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// Contains the value of the memory area after the read has been executed
        /// <para>中文：读取完成后由库写入的已解码值（写操作时由调用方提供待写入值）。</para>
        /// </summary>
        public object Value { get; set; }

        /// <summary>
        /// Create an instance of DataItem
        /// </summary>
        public DataItem()
        {
            VarType = VarType.Byte;
            Count = 1;
        }

        /// <summary>
        /// Create an instance of <see cref="DataItem"/> from the supplied address.
        /// </summary>
        /// <param name="address">The address to create the DataItem for.</param>
        /// <returns>A new <see cref="DataItem"/> instance with properties parsed from <paramref name="address"/>.</returns>
        /// <remarks>The <see cref="Count" /> property is not parsed from the address.</remarks>
        public static DataItem FromAddress(string address)
        {
            PLCAddress.Parse(address, out var dataType, out var dbNumber, out var varType, out var startByte,
                out var bitNumber);

            return new DataItem
            {
                DataType = dataType,
                DB = dbNumber,
                VarType = varType,
                StartByteAdr = startByte,
                BitAdr = (byte) (bitNumber == -1 ? 0 : bitNumber)
            };
        }

        /// <summary>
        /// Create an instance of <see cref="DataItem"/> from the supplied address and value.
        /// </summary>
        /// <param name="address">The address to create the DataItem for.</param>
        /// <param name="value">The value to be applied to the DataItem.</param>
        /// <returns>A new <see cref="DataItem"/> instance with properties parsed from <paramref name="address"/> and the supplied value set.</returns>
        public static DataItem FromAddressAndValue<T>(string address, T value)
        {
            var dataItem = FromAddress(address);
            dataItem.Value = value;

            if (typeof(T).IsArray)
            {
                var array = ((Array)dataItem.Value);
                if ( array != null)
                {
                    dataItem.Count = array.Length;
                }
            }

            return dataItem;
        }

        /// <summary>把数据项转换为读请求使用的地址描述（自动把元素个数换算成字节长度）。</summary>
        /// <param name="dataItem">数据项。</param>
        /// <returns>供拼装读报文的地址对象。</returns>
        internal static DataItemAddress GetDataItemAddress(DataItem dataItem)
        {
            return new DataItemAddress(dataItem.DataType, dataItem.DB, dataItem.StartByteAdr, Plc.VarTypeToByteLength(dataItem.VarType, dataItem.Count));
        }
    }
}
