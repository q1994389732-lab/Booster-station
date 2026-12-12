namespace xbd.s7netplus.Protocol
{
    /// <summary>
    /// 构造 COTP 连接请求报文（CR，Connect Request）。
    /// <para>中文说明：这是 S7 连接建立的第一步，报文中必须携带正确的本地 TSAP 与远端 TSAP，</para>
    /// <para>PLC 才会回连接确认（CC，0xD0）；TSAP 由机架号/槽号推导，是连接失败最常见的原因。</para>
    /// </summary>
    internal static class ConnectionRequest
    {
        /// <summary>
        /// 生成 COTP 连接请求报文。报文结构：TPKT 头(4) + COTP 固定部分(7) + 参数区(11)。
        /// </summary>
        /// <param name="tsapPair">本地与远端 TSAP 地址对，决定连接 PLC 的哪个 CPU/通信资源。</param>
        /// <returns>可直接发送的完整报文（含 TPKT 头）。</returns>
        public static byte[] GetCOTPConnectionRequest(TsapPair tsapPair)
        {
            byte[] bSend1 = {
                    3, 0, 0, 22, //TPKT：版本 3 + 保留 0 + 总长度 22（0x0016，含头自身）
                    17,     //COTP Header Length：COTP 头长度 17（不含本字节）
                    224,    //Connect Request：PDU 类型 0xE0 = CR（连接请求）
                    0, 0,   //Destination Reference
                    0, 46,  //Source Reference
                    0,      //Flags
                    193,    //Parameter Code (src-tasp)
                    2,      //Parameter Length
                    tsapPair.Local.FirstByte, tsapPair.Local.SecondByte,   //Source TASP
                    194,    //Parameter Code (dst-tasp)
                    2,      //Parameter Length
                    tsapPair.Remote.FirstByte, tsapPair.Remote.SecondByte,   //Destination TASP
                    192,    //Parameter Code (tpdu-size)
                    1,      //Parameter Length
                    10      //TPDU Size (2^10 = 1024)
                };

            return bSend1;
        }
    }
}
