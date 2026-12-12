
namespace xbd.s7netplus.Protocol
{
    /// <summary>
    /// S7 读/写响应中的返回码（位于响应报文第 15 字节，下标 14）。
    /// <para>中文说明：0xFF 表示成功，其它值分别表示硬件故障、地址越界、对象不存在等，</para>
    /// <para>由 Plc.ValidateResponseCode 翻译成可读异常。</para>
    /// </summary>
    internal enum ReadWriteErrorCode : byte
    {
        /// <summary>保留值 0x00，正常响应不会出现。</summary>
        Reserved = 0x00,
        /// <summary>0x01：PLC 硬件故障。</summary>
        HardwareFault = 0x01,
        /// <summary>0x03：无权访问该对象（例如 DB 被设置为不可访问、或需要密码）。</summary>
        AccessingObjectNotAllowed = 0x03,
        /// <summary>0x05：地址越界（DB 不存在或偏移超出 DB 长度）。</summary>
        AddressOutOfRange = 0x05,
        /// <summary>0x06：数据类型不受支持。</summary>
        DataTypeNotSupported = 0x06,
        /// <summary>0x07：数据类型与 PLC 侧定义不一致。</summary>
        DataTypeInconsistent = 0x07,
        /// <summary>0x0A：对象不存在（DB 未创建或编号错误）。</summary>
        ObjectDoesNotExist = 0x0a,
        /// <summary>0xFF：读写成功。</summary>
        Success = 0xff
    }
}
