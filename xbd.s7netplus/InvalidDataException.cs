using System;

namespace xbd.s7netplus
{
    //#if NET_FULL
    //    [Serializable]
    //#endif


    /// <summary>
    /// InvalidDataException
    /// <para>中文说明：收到的报文内容不符合协议预期时抛出（例如连接确认报文的类型字节不对）。</para>
    /// <para>异常中保留原始报文、出错位置和期望值，便于定位是 PLC 响应异常还是协议实现问题。</para>
    /// </summary>
    public class InvalidDataException : Exception
    {
        /// <summary>收到的完整原始报文（便于排查）。</summary>
        public byte[] ReceivedData { get; }
        /// <summary>出错字节在原始报文中的下标。</summary>
        public int ErrorIndex { get; }
        /// <summary>该位置本应出现的字节值。</summary>
        public byte ExpectedValue { get; }

        /// <summary>
        /// 构造异常，并把“期望值 / 实际值 / 位置”拼进异常消息。
        /// </summary>
        /// <param name="message"></param>
        /// <param name="receivedData"></param>
        /// <param name="errorIndex"></param>
        /// <param name="expectedValue"></param>
        public InvalidDataException(string message, byte[] receivedData, int errorIndex, byte expectedValue)
            : base(FormatMessage(message, receivedData, errorIndex, expectedValue))
        {
            ReceivedData = receivedData;
            ErrorIndex = errorIndex;
            ExpectedValue = expectedValue;
        }

#if NET_FULL

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected InvalidDataException(System.Runtime.Serialization.SerializationInfo info,
            System.Runtime.Serialization.StreamingContext context) : base(info, context)
        {
            ReceivedData = (byte[])info.GetValue(nameof(ReceivedData), typeof(byte[]));
            ErrorIndex = info.GetInt32(nameof(ErrorIndex));
            ExpectedValue = info.GetByte(nameof(ExpectedValue));
        }
#endif

        /// <summary>拼接异常消息：说明期望在第几个字节看到什么值、实际收到什么值。</summary>
        /// <param name="message">调用方提供的上下文描述。</param>
        /// <param name="receivedData">收到的报文。</param>
        /// <param name="errorIndex">出错字节下标。</param>
        /// <param name="expectedValue">期望的字节值。</param>
        /// <returns>完整的异常消息。</returns>
        /// <exception cref="ArgumentOutOfRangeException">errorIndex 超出报文长度时抛出。</exception>
        private static string FormatMessage(string message, byte[] receivedData, int errorIndex, byte expectedValue)
        {
            if (errorIndex >= receivedData.Length)
                throw new ArgumentOutOfRangeException(nameof(errorIndex),
                    $"{nameof(errorIndex)} {errorIndex} is outside the bounds of {nameof(receivedData)} with length {receivedData.Length}.");

            return $"{message} Invalid data received. Expected '{expectedValue}' at index {errorIndex}, " +
                $"but received {receivedData[errorIndex]}. See the {nameof(ReceivedData)} property " +
                "for the full message received.";
        }
    }
}