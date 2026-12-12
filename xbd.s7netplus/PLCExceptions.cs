using System;
#if NET_FULL
using System.Runtime.Serialization;    
#endif


namespace xbd.s7netplus
{
    /// <summary>
    /// 收到的字节数与协议预期不符时抛出（例如通信参数协商的响应过短）。
    /// <para>中文：属于内部异常，通常会被包装成 <see cref="PlcException"/> 抛出。</para>
    /// </summary>
    internal class WrongNumberOfBytesException : Exception
    {
        /// <summary>创建无消息的异常实例。</summary>
        public WrongNumberOfBytesException() : base()
        {
        }

        /// <summary>用指定消息创建异常实例。</summary>
        /// <param name="message">异常描述。</param>
        public WrongNumberOfBytesException(string message) : base(message)
        {
        }

        /// <summary>用指定消息和内部异常创建异常实例。</summary>
        /// <param name="message">异常描述。</param>
        /// <param name="innerException">导致本次失败的原始异常。</param>
        public WrongNumberOfBytesException(string message, Exception innerException) : base(message, innerException)
        {
        }

        #if NET_FULL
        protected WrongNumberOfBytesException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
        #endif
    }

    /// <summary>
    /// 地址字符串解析失败或地址越界时抛出（如位号大于 7、DB 地址格式错误）。
    /// </summary>
    internal class InvalidAddressException : Exception
    {
        /// <summary>创建无消息的异常实例。</summary>
        public InvalidAddressException() : base ()
        {
        }

        /// <summary>用指定消息创建异常实例。</summary>
        /// <param name="message">异常描述。</param>
        public InvalidAddressException(string message) : base(message)
        {
        }

        /// <summary>用指定消息和内部异常创建异常实例。</summary>
        /// <param name="message">异常描述。</param>
        /// <param name="innerException">导致本次失败的原始异常。</param>
        public InvalidAddressException(string message, Exception innerException) : base(message, innerException)
        {
        }

        #if NET_FULL
        protected InvalidAddressException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
        #endif
    }

    /// <summary>
    /// 序列化时遇到不支持的 C# 类型（无法映射到 S7 数据类型）时抛出。
    /// </summary>
    internal class InvalidVariableTypeException : Exception
    {
        /// <summary>创建无消息的异常实例。</summary>
        public InvalidVariableTypeException() : base()
        {
        }

        /// <summary>用指定消息创建异常实例。</summary>
        /// <param name="message">异常描述。</param>
        public InvalidVariableTypeException(string message) : base(message)
        {
        }

        /// <summary>用指定消息和内部异常创建异常实例。</summary>
        /// <param name="message">异常描述。</param>
        /// <param name="innerException">导致本次失败的原始异常。</param>
        public InvalidVariableTypeException(string message, Exception innerException) : base(message, innerException)
        {
        }

        #if NET_FULL
        protected InvalidVariableTypeException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
        #endif
    }

    /// <summary>
    /// TPKT 报文非法或不完整（4 字节头读不全、载荷长度与实际不符）时抛出。
    /// <para>中文：出现该异常通常说明连接已损坏，调用方会主动关闭连接。</para>
    /// </summary>
    internal class TPKTInvalidException : Exception
    {
        /// <summary>创建无消息的异常实例。</summary>
        public TPKTInvalidException() : base()
        {
        }

        /// <summary>用指定消息创建异常实例。</summary>
        /// <param name="message">异常描述。</param>
        public TPKTInvalidException(string message) : base(message)
        {
        }

        /// <summary>用指定消息和内部异常创建异常实例。</summary>
        /// <param name="message">异常描述。</param>
        /// <param name="innerException">导致本次失败的原始异常。</param>
        public TPKTInvalidException(string message, Exception innerException) : base(message, innerException)
        {
        }

        #if NET_FULL
        protected TPKTInvalidException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
        #endif
    }

    /// <summary>
    /// COTP TPDU 非法（例如收到长度为 0 的报文）时抛出。
    /// <para>中文：同样意味着连接不可继续使用，通常会触发 Close()。</para>
    /// </summary>
    internal class TPDUInvalidException : Exception
    {
        /// <summary>创建无消息的异常实例。</summary>
        public TPDUInvalidException() : base()
        {
        }

        /// <summary>用指定消息创建异常实例。</summary>
        /// <param name="message">异常描述。</param>
        public TPDUInvalidException(string message) : base(message)
        {
        }

        /// <summary>用指定消息和内部异常创建异常实例。</summary>
        /// <param name="message">异常描述。</param>
        /// <param name="innerException">导致本次失败的原始异常。</param>
        public TPDUInvalidException(string message, Exception innerException) : base(message, innerException)
        {
        }

#if NET_FULL
        protected TPDUInvalidException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
#endif
    }
}
