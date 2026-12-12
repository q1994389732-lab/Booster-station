namespace xbd.s7netplus.Protocol
{
    /// <summary>
    /// Provides a representation of the Transport Service Access Point, or TSAP in short. TSAP's are used
    /// <para>中文说明：TSAP（传输服务访问点）用 2 字节标识 COTP 连接的两端，相当于“端口号”：</para>
    /// <para>远端 TSAP 一般编码了机架号与槽号（0x03, rack&lt;&lt;5 | slot），本地 TSAP 常见为 0x01,0x00。</para>
    /// to specify a client and server address. For most PLC types a default TSAP is available that allows
    /// connection from any IP and can be calculated using the rack and slot numbers.
    /// </summary>
    public struct Tsap
    {
        /// <summary>
        /// First byte of the TSAP.
        /// <para>中文：TSAP 第 1 字节。S7 常见取值 0x01（本地）或 0x03（远端 CPU）。</para>
        /// </summary>
        public byte FirstByte { get; set; }

        /// <summary>
        /// Second byte of the TSAP.
        /// <para>中文：TSAP 第 2 字节；远端 TSAP 中该字节 = (rack &lt;&lt; 5) | slot。</para>
        /// </summary>
        public byte SecondByte { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Tsap" /> class using the specified values.
        /// </summary>
        /// <param name="firstByte">The first byte of the TSAP.</param>
        /// <param name="secondByte">The second byte of the TSAP.</param>
        public Tsap(byte firstByte, byte secondByte)
        {
            FirstByte = firstByte;
            SecondByte = secondByte;
        }
    }
}