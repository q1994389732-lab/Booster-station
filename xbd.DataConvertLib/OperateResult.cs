using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace xbd.DataConvertLib
{
    /// <summary>
    /// OperateResult：统一的“操作结果”封装类，同时承载“成功与否 + 错误信息 + 错误码 + 业务数据”。<br/>
    /// 本库所有可能失败的操作都返回该类型（或其泛型版本），而不是抛异常。
    /// </summary>
    /// <remarks>
    /// 为什么用返回值而不是抛异常？<br/>
    /// 1）工业现场对稳定性要求极高：通讯超时、地址越界、用户输入非法都是“日常预期情况”，
    ///    如果每处都抛异常，一旦某层忘了 try/catch，就会冒泡到 UI 线程导致界面崩溃；<br/>
    /// 2）业务上需要“失败也能继续”：一条采集失败的记录不应中断整轮轮询，
    ///    用返回值判断可以让调用方自行决定是记录日志、跳过还是提示；<br/>
    /// 3）失败信息需要展示给操作工：Message 直接就是可读的中文提示，便于弹窗；<br/>
    /// 4）泛型子类还能在失败时返回空数据，避免调用方拿到 null 后解引用崩溃。<br/>
    /// 使用约定：调用方必须<b>先判断 IsSuccess</b>，为 true 再读取 Content，否则 Content 可能为默认值。
    /// </remarks>
    [Description("操作结果类")]
    public class OperateResult
    {
        /// <summary>
        /// 结果是否成功。true 表示操作已完成且数据有效；false 表示失败，此时应读取 Message。
        /// </summary>
        public bool IsSuccess { get; set; }
        /// <summary>
        /// 错误描述，用于直接展示给用户或写入日志。默认值 "UnKnown" 表示未提供具体原因。
        /// </summary>
        public string Message { get; set; } = "UnKnown";
        /// <summary>
        /// 错误代号，便于程序按码分类处理（如 0 = 成功、99999 = 通用失败）。默认 99999。
        /// </summary>
        public int ErrorCode { get; set; } = 99999;

        /// <summary>
        /// 无参构造：IsSuccess 默认为 false、Message 为 "UnKnown"、ErrorCode 为 99999，即“未成功的未知结果”。
        /// </summary>
        public OperateResult()
        {
        }

        /// <summary>
        /// 构造方法：只指定成败，不附带错误信息（失败时 Message 仍是 "UnKnown"）。
        /// </summary>
        /// <param name="isSuccess">操作是否成功</param>
        public OperateResult(bool isSuccess)
        {
            this.IsSuccess = isSuccess;
        }
        /// <summary>
        /// 构造方法：指定成败与提示信息，错误码保持默认 99999。
        /// </summary>
        /// <param name="isSuccess">操作是否成功</param>
        /// <param name="message">结果信息，失败时一般写失败原因</param>
        public OperateResult(bool isSuccess, string message)
        {
            this.IsSuccess = isSuccess;
            this.Message = message;
        }
        /// <summary>
        /// 构造方法：最完整的形式，成败、错误码、提示信息都可指定。
        /// </summary>
        /// <param name="isSuccess">操作是否成功</param>
        /// <param name="errorCode">错误代码</param>
        /// <param name="message">结果信息</param>
        public OperateResult(bool isSuccess, int errorCode, string message)
        {
            this.IsSuccess = isSuccess;
            this.ErrorCode = errorCode;
            this.Message = message;
        }

        /// <summary>
        /// 构造方法：只给提示信息。注意此时 IsSuccess 仍为默认的 false，等价于“创建了一个失败结果”。
        /// </summary>
        /// <param name="message">结果信息</param>
        public OperateResult(string message)
        {
            this.Message = message;
        }

        /// <summary>
        /// 构造方法：给错误码与提示信息。注意此时 IsSuccess 仍为默认的 false。
        /// </summary>
        /// <param name="errorCode">错误代码</param>
        /// <param name="message">结果信息</param>
        public OperateResult(int errorCode, string message)
        {
            this.ErrorCode = errorCode;
            this.Message = message;
        }



        /// <summary>
        /// 创建一个“成功”结果（不带数据）：IsSuccess = true、ErrorCode = 0、Message = "Success"。<br/>
        /// 适用于只关心成败、不需要返回值的操作，例如“写线圈”。
        /// </summary>
        /// <returns>成功结果对象</returns>
        public static OperateResult CreateSuccessResult()
        {
            return new OperateResult(true, 0, "Success");
        }

        /// <summary>
        /// 创建一个“失败”结果，并带上失败原因：IsSuccess = false、ErrorCode = 99999。<br/>
        /// 这是最常用的失败构造方式，Message 建议写成能直接给操作工看的中文。
        /// </summary>
        /// <param name="message">失败原因，如 "地址越界"</param>
        /// <returns>失败结果对象</returns>
        public static OperateResult CreateFailResult(string message)
        {
            return new OperateResult(false, 99999, message);
        }

        /// <summary>
        /// 创建一个“失败”结果，但不提供具体原因：Message 固定为 "UnKnown"、ErrorCode = 99999。<br/>
        /// 仅在确实无法得知失败原因时使用，否则优先用带 message 的重载。
        /// </summary>
        /// <returns>失败结果对象</returns>
        public static OperateResult CreateFailResult()
        {
            return new OperateResult(false, 99999, "UnKnown");
        }

        /// <summary>
        /// 创建一个“成功且带一个数据”的泛型结果：IsSuccess = true、ErrorCode = 0、Content = value。<br/>
        /// 适用于“读取一个寄存器值”这类需要返回业务数据的操作。
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="value">值</param>
        /// <returns>带一个数据的操作结果</returns>
        public static OperateResult<T> CreateSuccessResult<T>(T value)
        {
            return new OperateResult<T>(true, 0, "Success", value);
        }

        /// <summary>
        /// 由另一个失败结果“升级”为泛型失败结果，沿用对方的 ErrorCode 与 Message。<br/>
        /// 典型用法：底层返回 OperateResult 失败，上层需要返回 OperateResult&lt;T&gt; 时直接转换。
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="result">操作结果对象（通常是失败结果）</param>
        /// <returns>带一个数据的操作结果</returns>
        public static OperateResult<T> CreateFailResult<T>(OperateResult result)
        {
            return new OperateResult<T>(false, result.ErrorCode, result.Message);
        }

        /// <summary>
        /// 创建一个“失败且带一个数据类型”的泛型结果，只给原因，ErrorCode 固定 99999。<br/>
        /// 与上一个重载的区别：这里直接写原因，不需要先构造一个 OperateResult。
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="message">错误信息</param>
        /// <returns>带一个数据的操作结果</returns>
        public static OperateResult<T> CreateFailResult<T>(string message)
        {
            return new OperateResult<T>(false, 99999, message);
        }

        /// <summary>
        /// 创建一个“成功且带两个数据”的结果。<br/>
        /// 注意：该重载的 Message 传的是空字符串 ""（不是 "Success"），与单泛型版本略有区别。
        /// </summary>
        /// <typeparam name="T1">类型1</typeparam>
        /// <typeparam name="T2">类型2</typeparam>
        /// <param name="value1">值1</param>
        /// <param name="value2">值2</param>
        /// <returns>带二个数据的操作结果</returns>
        public static OperateResult<T1, T2> CreateSuccessResult<T1, T2>(T1 value1, T2 value2)
        {
            return new OperateResult<T1, T2>(true, 0, "", value1, value2);
        }

        /// <summary>
        /// 由另一个失败结果升级为“带两个数据”的失败结果，沿用对方的 ErrorCode 与 Message。
        /// </summary>
        /// <typeparam name="T1">类型1</typeparam>
        /// <typeparam name="T2">类型2</typeparam>
        /// <param name="result">操作结果</param>
        /// <returns>带二个数据的操作结果</returns>
        public static OperateResult<T1, T2> CreateFailResult<T1, T2>(OperateResult result)
        {
            return new OperateResult<T1, T2>(false, result.ErrorCode, result.Message);
        }

        /// <summary>
        /// 直接按原因创建“带两个数据”的失败结果，ErrorCode 固定 99999。
        /// </summary>
        /// <typeparam name="T1">类型1</typeparam>
        /// <typeparam name="T2">类型2</typeparam>
        /// <param name="message">错误信息</param>
        /// <returns>带二个数据的操作结果</returns>
        public static OperateResult<T1, T2> CreateFailResult<T1, T2>(string message)
        {
            return new OperateResult<T1, T2>(false, 99999, message);
        }


        /// <summary>
        /// 创建一个“成功且带三个数据”的结果，Message 为 "Success"。
        /// </summary>
        /// <typeparam name="T1">类型1</typeparam>
        /// <typeparam name="T2">类型2</typeparam>
        /// <typeparam name="T3">类型3</typeparam>
        /// <param name="value1">值1</param>
        /// <param name="value2">值2</param>
        /// <param name="value3">值3</param>
        /// <returns>带三个数据的操作结果</returns>
        public static OperateResult<T1, T2, T3> CreateSuccessResult<T1, T2, T3>(T1 value1, T2 value2, T3 value3)
        {
            return new OperateResult<T1, T2, T3>(true, 0, "Success", value1, value2, value3);
        }

        /// <summary>
        /// 由另一个失败结果升级为“带三个数据”的失败结果，沿用对方的 ErrorCode 与 Message。
        /// </summary>
        /// <typeparam name="T1">类型1</typeparam>
        /// <typeparam name="T2">类型2</typeparam>
        /// <typeparam name="T3">类型3</typeparam>
        /// <param name="result">操作结果</param>
        /// <returns>带三个数据的操作结果</returns>
        public static OperateResult<T1, T2, T3> CreateFailResult<T1, T2, T3>(OperateResult result)
        {
            return new OperateResult<T1, T2, T3>(false, result.ErrorCode, result.Message);
        }

        /// <summary>
        /// 直接按原因创建“带三个数据”的失败结果，ErrorCode 固定 99999。
        /// </summary>
        /// <typeparam name="T1">类型1</typeparam>
        /// <typeparam name="T2">类型2</typeparam>
        /// <typeparam name="T3">类型3</typeparam>
        /// <param name="message">错误信息</param>
        /// <returns>带三个数据的操作结果</returns>
        public static OperateResult<T1, T2, T3> CreateFailResult<T1, T2, T3>(string message)
        {
            return new OperateResult<T1, T2, T3>(false, 99999, message);
        }

        /// <summary>
        /// 创建一个“成功且带四个数据”的结果，Message 为 "Success"。
        /// </summary>
        /// <typeparam name="T1">类型1</typeparam>
        /// <typeparam name="T2">类型2</typeparam>
        /// <typeparam name="T3">类型3</typeparam>
        /// <typeparam name="T4">类型4</typeparam>
        /// <param name="value1">值1</param>
        /// <param name="value2">值2</param>
        /// <param name="value3">值3</param>
        /// <param name="value4">值4</param>
        /// <returns>带四个数据的操作结果</returns>
        public static OperateResult<T1, T2, T3, T4> CreateSuccessResult<T1, T2, T3, T4>(T1 value1, T2 value2, T3 value3, T4 value4)
        {
            return new OperateResult<T1, T2, T3, T4>(true, 0, "Success", value1, value2, value3, value4);
        }


        /// <summary>
        /// 由另一个失败结果升级为“带四个数据”的失败结果，沿用对方的 ErrorCode 与 Message。
        /// </summary>
        /// <typeparam name="T1">类型1</typeparam>
        /// <typeparam name="T2">类型2</typeparam>
        /// <typeparam name="T3">类型3</typeparam>
        /// <typeparam name="T4">类型4</typeparam>
        /// <param name="result">操作结果</param>
        /// <returns>带四个数据的操作结果</returns>
        public static OperateResult<T1, T2, T3, T4> CreateFailResult<T1, T2, T3, T4>(OperateResult result)
        {
            return new OperateResult<T1, T2, T3, T4>(false, result.ErrorCode, result.Message);
        }

        /// <summary>
        /// 直接按原因创建“带四个数据”的失败结果，ErrorCode 固定 99999。
        /// </summary>
        /// <typeparam name="T1">类型1</typeparam>
        /// <typeparam name="T2">类型2</typeparam>
        /// <typeparam name="T3">类型3</typeparam>
        /// <typeparam name="T4">类型4</typeparam>
        /// <param name="message">错误信息</param>
        /// <returns>带四个数据的操作结果</returns>
        public static OperateResult<T1, T2, T3, T4> CreateFailResult<T1, T2, T3, T4>(string message)
        {
            return new OperateResult<T1, T2, T3, T4>(false, 99999, message);
        }

        /// <summary>
        /// 创建一个“成功且带五个数据”的结果，Message 为 "Success"。
        /// </summary>
        /// <typeparam name="T1">类型1</typeparam>
        /// <typeparam name="T2">类型2</typeparam>
        /// <typeparam name="T3">类型3</typeparam>
        /// <typeparam name="T4">类型4</typeparam>
        /// <typeparam name="T5">类型5</typeparam>
        /// <param name="value1">值1</param>
        /// <param name="value2">值2</param>
        /// <param name="value3">值3</param>
        /// <param name="value4">值4</param>
        /// <param name="value5">值5</param>
        /// <returns>带五个数据的操作结果</returns>
        public static OperateResult<T1, T2, T3, T4, T5> CreateSuccessResult<T1, T2, T3, T4, T5>(T1 value1, T2 value2, T3 value3, T4 value4, T5 value5)
        {
            return new OperateResult<T1, T2, T3, T4, T5>(true, 0, "Success", value1, value2, value3, value4, value5);
        }

        /// <summary>
        /// 由另一个失败结果升级为“带五个数据”的失败结果，沿用对方的 ErrorCode 与 Message。
        /// </summary>
        /// <typeparam name="T1">类型1</typeparam>
        /// <typeparam name="T2">类型2</typeparam>
        /// <typeparam name="T3">类型3</typeparam>
        /// <typeparam name="T4">类型4</typeparam>
        /// <typeparam name="T5">类型5</typeparam>
        /// <param name="result">操作结果</param>
        /// <returns>带五个数据的操作结果</returns>
        public static OperateResult<T1, T2, T3, T4, T5> CreateFailResult<T1, T2, T3, T4, T5>(OperateResult result)
        {
            return new OperateResult<T1, T2, T3, T4, T5>(false, result.ErrorCode, result.Message);
        }

        /// <summary>
        /// 直接按原因创建“带五个数据”的失败结果，ErrorCode 固定 99999。
        /// </summary>
        /// <typeparam name="T1">类型1</typeparam>
        /// <typeparam name="T2">类型2</typeparam>
        /// <typeparam name="T3">类型3</typeparam>
        /// <typeparam name="T4">类型4</typeparam>
        /// <typeparam name="T5">类型5</typeparam>
        /// <param name="message">错误信息</param>
        /// <returns>带五个数据的操作结果</returns>
        public static OperateResult<T1, T2, T3, T4, T5> CreateFailResult<T1, T2, T3, T4, T5>(string message)
        {
            return new OperateResult<T1, T2, T3, T4, T5>(false, 99999, message);
        }
    }

    /// <summary>
    /// 带一个数据的操作结果类：在成功/失败信息之外，额外携带一个业务数据 Content。<br/>
    /// 例如“读取温度”成功时 Content 就是温度值；失败时 Content 保持默认值（引用类型为 null，值类型为 0）。
    /// </summary>
    /// <typeparam name="T">类型</typeparam>
    public class OperateResult<T> : OperateResult
    {
        /// <summary>
        ///  数据：仅在 IsSuccess 为 true 时有业务意义。调用前请务必判断 IsSuccess。
        /// </summary>
        public T Content { get; set; }
        /// <summary>
        /// 构造方法：不带任何参数，等价于一个“未成功的未知结果”。
        /// </summary>
        public OperateResult() : base()
        {

        }
        /// <summary>
        /// 构造方法：只指定成败。
        /// </summary>
        /// <param name="isSuccess">操作是否成功</param>
        public OperateResult(bool isSuccess) : base(isSuccess)
        {
        }
        /// <summary>
        /// 构造方法：只指定提示信息（IsSuccess 默认为 false）。
        /// </summary>
        /// <param name="message">错误信息</param>
        public OperateResult(string message) : base(message)
        {
        }
        /// <summary>
        /// 构造方法：指定错误码与提示信息（IsSuccess 默认为 false）。
        /// </summary>
        /// <param name="errorCode">错误代码</param>
        /// <param name="message">错误信息</param>
        public OperateResult(int errorCode, string message) : base(errorCode, message)
        {
        }

        /// <summary>
        /// 构造方法：指定成败、错误码与提示信息，不带数据。
        /// </summary>
        /// <param name="isSuccess">是否成功</param>
        /// <param name="errorCode">错误代码</param>
        /// <param name="message">错误信息</param>
        public OperateResult(bool isSuccess, int errorCode, string message) : base(isSuccess, errorCode, message)
        {

        }

        /// <summary>
        /// 构造方法：最完整的形式，成败、错误码、提示信息与业务数据一起指定。<br/>
        /// CreateSuccessResult&lt;T&gt; 内部就是调用这个构造函数。
        /// </summary>
        /// <param name="isSuccess">是否成功</param>
        /// <param name="errorCode">错误代码</param>
        /// <param name="message">错误信息</param>
        /// <param name="content">数据</param>
        public OperateResult(bool isSuccess, int errorCode, string message, T content) : base(isSuccess, errorCode, message)
        {
            this.Content = content;
        }



    }

    /// <summary>
    /// 带二个数据的操作结果类：成功时可同时返回两个业务数据（Content1、Content2）。<br/>
    /// 适用于需要成对返回的场景，例如“读到了值 + 同时返回该值的采集时间戳”。
    /// </summary>
    /// <typeparam name="T1">类型1</typeparam>
    /// <typeparam name="T2">类型2</typeparam>
    public class OperateResult<T1, T2> : OperateResult
    {
        /// <summary>
        /// 构造方法：不带任何参数，等价于一个“未成功的未知结果”。
        /// </summary>
        public OperateResult() : base()
        {
        }
        /// <summary>
        /// 构造方法：只指定成败。
        /// </summary>
        /// <param name="isSuccess">操作是否成功</param>
        public OperateResult(bool isSuccess) : base(isSuccess)
        {

        }

        /// <summary>
        /// 构造方法：只指定提示信息（IsSuccess 默认为 false）。
        /// </summary>
        /// <param name="message">错误信息</param>
        public OperateResult(string message) : base(message)
        {

        }

        /// <summary>
        /// 构造方法：指定错误码与提示信息（IsSuccess 默认为 false）。
        /// </summary>
        /// <param name="errorCode">错误代码</param>
        /// <param name="message">错误信息</param>
        public OperateResult(int errorCode, string message) : base(errorCode, message)
        {

        }

        /// <summary>
        /// 构造方法：指定成败、错误码与提示信息，不带数据。
        /// </summary>
        /// <param name="isSuccess">是否成功</param>
        /// <param name="errorCode">错误代码</param>
        /// <param name="message">错误信息</param>
        public OperateResult(bool isSuccess, int errorCode, string message) : base(isSuccess, errorCode, message)
        {

        }

        /// <summary>
        /// 构造方法：最完整的形式，成败、错误码、提示信息与两个业务数据一起指定。
        /// </summary>
        /// <param name="isSuccess">是否成功</param>
        /// <param name="errorCode">错误代码</param>
        /// <param name="message">错误信息</param>
        /// <param name="content1">数据1</param>
        /// <param name="content2">数据2</param>
        public OperateResult(bool isSuccess, int errorCode, string message, T1 content1, T2 content2) : base(isSuccess, errorCode, message)
        {
            this.Content1 = content1;
            this.Content2 = content2;
        }

        /// <summary>
        /// 数据1：仅在 IsSuccess 为 true 时有业务意义。
        /// </summary>
        public T1 Content1 { get; set; }

        /// <summary>
        /// 数据2：仅在 IsSuccess 为 true 时有业务意义。
        /// </summary>
        public T2 Content2 { get; set; }

    }

    /// <summary>
    /// 带三个数据的操作结果类：成功时可同时返回三个业务数据。
    /// </summary>
    /// <typeparam name="T1">类型1</typeparam>
    /// <typeparam name="T2">类型2</typeparam>
    /// <typeparam name="T3">类型3</typeparam>
    public class OperateResult<T1, T2, T3> : OperateResult
    {
        /// <summary>
        /// 构造方法：不带任何参数，等价于一个“未成功的未知结果”。
        /// </summary>
        public OperateResult() : base()
        {
        }
        /// <summary>
        /// 构造方法：只指定成败。
        /// </summary>
        /// <param name="isSuccess">操作是否成功</param>
        public OperateResult(bool isSuccess) : base(isSuccess)
        {

        }

        /// <summary>
        /// 构造方法：只指定提示信息（IsSuccess 默认为 false）。
        /// </summary>
        /// <param name="message">错误信息</param>
        public OperateResult(string message) : base(message)
        {

        }

        /// <summary>
        /// 构造方法：指定错误码与提示信息（IsSuccess 默认为 false）。
        /// </summary>
        /// <param name="errorCode">错误代码</param>
        /// <param name="message">错误信息</param>
        public OperateResult(int errorCode, string message) : base(errorCode, message)
        {

        }

        /// <summary>
        /// 构造方法：指定成败、错误码与提示信息，不带数据。
        /// </summary>
        /// <param name="isSuccess">是否成功</param>
        /// <param name="errorCode">错误代码</param>
        /// <param name="message">错误信息</param>
        public OperateResult(bool isSuccess, int errorCode, string message) : base(isSuccess, errorCode, message)
        {

        }

        /// <summary>
        /// 构造方法：最完整的形式，成败、错误码、提示信息与三个业务数据一起指定。
        /// </summary>
        /// <param name="isSuccess">是否成功</param>
        /// <param name="errorCode">错误代码</param>
        /// <param name="message">错误信息</param>
        /// <param name="content1">数据1</param>
        /// <param name="content2">数据2</param>
        /// <param name="content3">数据3</param>
        public OperateResult(bool isSuccess, int errorCode, string message, T1 content1, T2 content2, T3 content3) : base(isSuccess, errorCode, message)
        {
            this.Content1 = content1;
            this.Content2 = content2;
            this.Content3 = content3;
        }

        /// <summary>
        /// 数据1：仅在 IsSuccess 为 true 时有业务意义。
        /// </summary>
        public T1 Content1 { get; set; }

        /// <summary>
        /// 数据2：仅在 IsSuccess 为 true 时有业务意义。
        /// </summary>
        public T2 Content2 { get; set; }

        /// <summary>
        /// 数据3：仅在 IsSuccess 为 true 时有业务意义。
        /// </summary>
        public T3 Content3 { get; set; }

    }


    /// <summary>
    /// 带四个数据的操作结果类：成功时可同时返回四个业务数据。
    /// </summary>
    /// <typeparam name="T1">类型1</typeparam>
    /// <typeparam name="T2">类型2</typeparam>
    /// <typeparam name="T3">类型3</typeparam>
    /// <typeparam name="T4">类型4</typeparam>
    public class OperateResult<T1, T2, T3, T4> : OperateResult
    {
        /// <summary>
        /// 构造方法：不带任何参数，等价于一个“未成功的未知结果”。
        /// </summary>
        public OperateResult() : base()
        {
        }
        /// <summary>
        /// 构造方法：只指定成败。
        /// </summary>
        /// <param name="isSuccess">操作是否成功</param>
        public OperateResult(bool isSuccess) : base(isSuccess)
        {

        }

        /// <summary>
        /// 构造方法：只指定提示信息（IsSuccess 默认为 false）。
        /// </summary>
        /// <param name="message">错误信息</param>
        public OperateResult(string message) : base(message)
        {

        }

        /// <summary>
        /// 构造方法：指定错误码与提示信息（IsSuccess 默认为 false）。
        /// </summary>
        /// <param name="errorCode">错误代码</param>
        /// <param name="message">错误信息</param>
        public OperateResult(int errorCode, string message) : base(errorCode, message)
        {

        }

        /// <summary>
        /// 构造方法：指定成败、错误码与提示信息，不带数据。
        /// </summary>
        /// <param name="isSuccess">是否成功</param>
        /// <param name="errorCode">错误代码</param>
        /// <param name="message">错误信息</param>
        public OperateResult(bool isSuccess, int errorCode, string message) : base(isSuccess, errorCode, message)
        {

        }

        /// <summary>
        /// 构造方法：最完整的形式，成败、错误码、提示信息与四个业务数据一起指定。
        /// </summary>
        /// <param name="isSuccess">是否成功</param>
        /// <param name="errorCode">错误代码</param>
        /// <param name="message">错误信息</param>
        /// <param name="content1">数据1</param>
        /// <param name="content2">数据2</param>
        /// <param name="content3">数据3</param>
        /// <param name="content4">数据4</param>
        public OperateResult(bool isSuccess, int errorCode, string message, T1 content1, T2 content2, T3 content3, T4 content4) : base(isSuccess, errorCode, message)
        {
            this.Content1 = content1;
            this.Content2 = content2;
            this.Content3 = content3;
            this.Content4 = content4;
        }

        /// <summary>
        /// 数据1：仅在 IsSuccess 为 true 时有业务意义。
        /// </summary>
        public T1 Content1 { get; set; }

        /// <summary>
        /// 数据2：仅在 IsSuccess 为 true 时有业务意义。
        /// </summary>
        public T2 Content2 { get; set; }

        /// <summary>
        /// 数据3：仅在 IsSuccess 为 true 时有业务意义。
        /// </summary>
        public T3 Content3 { get; set; }

        /// <summary>
        /// 数据4：仅在 IsSuccess 为 true 时有业务意义。
        /// </summary>
        public T4 Content4 { get; set; }

    }

    /// <summary>
    /// 带五个数据的操作结果类：成功时可同时返回五个业务数据。
    /// </summary>
    /// <typeparam name="T1">类型1</typeparam>
    /// <typeparam name="T2">类型2</typeparam>
    /// <typeparam name="T3">类型3</typeparam>
    /// <typeparam name="T4">类型4</typeparam>
    /// <typeparam name="T5">类型5</typeparam>
    public class OperateResult<T1, T2, T3, T4, T5> : OperateResult
    {
        /// <summary>
        /// 构造方法：不带任何参数，等价于一个“未成功的未知结果”。
        /// </summary>
        public OperateResult() : base()
        {
        }
        /// <summary>
        /// 构造方法：只指定成败。
        /// </summary>
        /// <param name="isSuccess">操作是否成功</param>
        public OperateResult(bool isSuccess) : base(isSuccess)
        {
        }

        /// <summary>
        /// 构造方法：只指定提示信息（IsSuccess 默认为 false）。
        /// </summary>
        /// <param name="message">错误信息</param>
        public OperateResult(string message) : base(message)
        {
        }

        /// <summary>
        /// 构造方法：指定错误码与提示信息（IsSuccess 默认为 false）。
        /// </summary>
        /// <param name="errorCode">错误代码</param>
        /// <param name="message">错误信息</param>
        public OperateResult(int errorCode, string message) : base(errorCode, message)
        {

        }

        /// <summary>
        /// 构造方法：指定成败、错误码与提示信息，不带数据。
        /// </summary>
        /// <param name="isSuccess">是否成功</param>
        /// <param name="errorCode">错误代码</param>
        /// <param name="message">错误信息</param>
        public OperateResult(bool isSuccess, int errorCode, string message) : base(isSuccess, errorCode, message)
        {

        }

        /// <summary>
        /// 构造方法：最完整的形式，成败、错误码、提示信息与五个业务数据一起指定。
        /// </summary>
        /// <param name="isSuccess">是否成功</param>
        /// <param name="errorCode">错误代码</param>
        /// <param name="message">错误信息</param>
        /// <param name="content1">数据1</param>
        /// <param name="content2">数据2</param>
        /// <param name="content3">数据3</param>
        /// <param name="content4">数据4</param>
        /// <param name="content5">数据5</param>
        public OperateResult(bool isSuccess, int errorCode, string message, T1 content1, T2 content2, T3 content3, T4 content4, T5 content5) : base(isSuccess, errorCode, message)
        {
            this.Content1 = content1;
            this.Content2 = content2;
            this.Content3 = content3;
            this.Content4 = content4;
            this.Content5 = content5;
        }

        /// <summary>
        /// 数据1：仅在 IsSuccess 为 true 时有业务意义。
        /// </summary>
        public T1 Content1 { get; set; }

        /// <summary>
        /// 数据2：仅在 IsSuccess 为 true 时有业务意义。
        /// </summary>
        public T2 Content2 { get; set; }

        /// <summary>
        /// 数据3：仅在 IsSuccess 为 true 时有业务意义。
        /// </summary>
        public T3 Content3 { get; set; }

        /// <summary>
        /// 数据4：仅在 IsSuccess 为 true 时有业务意义。
        /// </summary>
        public T4 Content4 { get; set; }

        /// <summary>
        /// 数据5：仅在 IsSuccess 为 true 时有业务意义。
        /// </summary>
        public T5 Content5 { get; set; }


    }

}
