using System;

namespace xbd.s7netplus
{
//#if NET_FULL
//    [Serializable]
//#endif

    /// <summary>
    /// 库内统一对外抛出的业务异常，携带 <see cref="ErrorCode"/> 以便调用方按错误类别处理。
    /// <para>中文说明：读写数据、连接失败等最终都会包装成该异常抛出，内部保留原始异常便于排查。</para>
    /// </summary>
    public class PlcException : Exception
    {
        /// <summary>错误类别（连接错误、读失败、写失败等）。</summary>
        public ErrorCode ErrorCode { get; }
        /// <summary>用错误码构造异常，消息由错误码自动生成。</summary>
        /// <param name="errorCode">错误类别。</param>
        public PlcException(ErrorCode errorCode) : this(errorCode, $"PLC communication failed with error '{errorCode}'.")
        {
        }
        /// <summary>用错误码和内部异常构造，消息取自内部异常。</summary>
        /// <param name="errorCode">错误类别。</param>
        /// <param name="innerException">导致本次失败的原始异常。</param>
        public PlcException(ErrorCode errorCode, Exception innerException) : this(errorCode, innerException.Message,
            innerException)
        {
        }
        /// <summary>用错误码和自定义消息构造。</summary>
        /// <param name="errorCode">错误类别。</param>
        /// <param name="message">异常描述。</param>
        public PlcException(ErrorCode errorCode, string message) : base(message)
        {
            ErrorCode = errorCode;
        }

        /// <summary>用错误码、自定义消息和内部异常构造。</summary>
        /// <param name="errorCode">错误类别。</param>
        /// <param name="message">异常描述。</param>
        /// <param name="inner">导致本次失败的原始异常。</param>
        public PlcException(ErrorCode errorCode, string message, Exception inner) : base(message, inner)
        {
            ErrorCode = errorCode;
        }

#if NET_FULL

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected PlcException(System.Runtime.Serialization.SerializationInfo info,
            System.Runtime.Serialization.StreamingContext context) : base(info, context)
        {
            ErrorCode = (ErrorCode)info.GetInt32(nameof(ErrorCode));
        }
#endif
    }
}