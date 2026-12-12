namespace xbd.s7netplus.Protocol.S7
{
    /// <summary>
    /// Represents an area of memory in the PLC
    /// <para>中文说明：一次读请求中单个数据项的地址描述（区域类型 + DB 号 + 起始字节 + 字节长度），</para>
    /// <para>用于拼装 12 字节的读参数项。</para>
    /// </summary>
    internal class DataItemAddress
    {
        /// <summary>创建内存区域地址描述。</summary>
        /// <param name="dataType">内存区类型（DB/Input/Output/Memory/Timer/Counter）。</param>
        /// <param name="db">区域编号，DB1 则为 1。</param>
        /// <param name="startByteAddress">起始字节偏移。</param>
        /// <param name="byteLength">要读取的字节数。</param>
        public DataItemAddress(DataType dataType, int db, int startByteAddress, int byteLength)
        {
            DataType = dataType;
            DB = db;
            StartByteAddress = startByteAddress;
            ByteLength = byteLength;
        }


        /// <summary>
        /// Memory area to read 
        /// </summary>
        public DataType DataType { get; }

        /// <summary>
        /// Address of memory area to read (example: for DB1 this value is 1, for T45 this value is 45)
        /// </summary>
        public int DB { get; }

        /// <summary>
        /// Address of the first byte to read
        /// </summary>
        public int StartByteAddress { get; }

        /// <summary>
        /// Length of data to read
        /// </summary>
        public int ByteLength { get; }
    }
}
