using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace xbd.DataConvertLib
{
    /// <summary>
    /// MigrationLib：数值线性转换类，处理 PLC 原始值与工程值之间的换算。<br/>
    /// 现场常见的线性关系为：工程值 = 原始值 × scale + offset。<br/>
    /// 例如 PLC 里存的是 0~27648 的 ADC 码，对应 0~100 ℃，则 scale ≈ 0.0036169、offset = 0。<br/>
    /// 本类提供两个方向：GetMigrationValue 把原始值转成显示值，SetMigrationValue 把用户设定的显示值反算回原始值。
    /// </summary>
    /// <remarks>
    /// 所有方法都返回 OperateResult，用 IsSuccess/Message 表示成败，而不是抛异常，
    /// 这样界面层可以直接弹出 Message 提示，不会因为一个非法输入导致整个程序崩溃。
    /// </remarks>
    [Description("数值线性转换类")]
    public class MigrationLib
    {
        // 各数值类型的最大/最小值文本，仅用于拼接“设置范围：min-max”的错误提示
        private static string ByteMax = byte.MaxValue.ToString();
        private static string ByteMin = byte.MinValue.ToString();

        private static string ShortMax = short.MaxValue.ToString();
        private static string ShortMin = ushort.MinValue.ToString();

        private static string UShortMax = ushort.MaxValue.ToString();
        private static string UShortMin = ushort.MinValue.ToString();

        private static string IntMax = int.MaxValue.ToString();
        private static string IntMin = int.MinValue.ToString();

        private static string UIntMax = uint.MaxValue.ToString();
        private static string UIntMin = uint.MinValue.ToString();

        private static string FloatMax = float.MaxValue.ToString();
        private static string FloatMin = float.MinValue.ToString();

        private static string LongMax = long.MaxValue.ToString();
        private static string LongMin = long.MinValue.ToString();

        private static string ULongMax = ulong.MaxValue.ToString();
        private static string ULongMin = ulong.MinValue.ToString();

        private static string DoubleMax = double.MaxValue.ToString();
        private static string DoubleMin = double.MinValue.ToString();

        /// <summary>
        /// 根据数据类型拼出取值范围提示文本，用于转换失败时告诉用户该类型允许的区间。
        /// </summary>
        /// <param name="type">数据类型。</param>
        /// <returns>形如 "设置范围：0-255" 的提示；不支持的类型返回 "非有效值类型"。</returns>
        private static string GetErrorMsg(DataType type)
        {
            string result = string.Empty;

            switch (type)
            {
                case DataType.Byte:
                    result = "设置范围：" + ByteMin + "-" + ByteMax;
                    break;
                case DataType.Short:
                    result = "设置范围：" + ShortMin + "-" + ShortMax;
                    break;
                case DataType.UShort:
                    result = "设置范围：" + UShortMin + "-" + UShortMax;
                    break;
                case DataType.Int:
                    result = "设置范围：" + IntMin + "-" + IntMax;
                    break;
                case DataType.UInt:
                    result = "设置范围：" + UIntMin + "-" + UIntMax;
                    break;
                case DataType.Long:
                    result = "设置范围：" + LongMin + "-" + LongMax;
                    break;
                case DataType.ULong:
                    result = "设置范围：" + ULongMin + "-" + ULongMax;
                    break;
                case DataType.Float:
                    result = "设置范围：" + FloatMin + "-" + FloatMax;
                    break;
                case DataType.Double:
                    result = "设置范围：" + DoubleMin + "-" + DoubleMax;
                    break;
                default:
                    result = "非有效值类型";
                    break;
            }
            return result;
        }

        /// <summary>
        /// 获取线性转换结果：按“工程值 = 原始值 × scale + offset”把 PLC 原始值换算成界面显示值。
        /// </summary>
        /// <param name="value">原始值（装箱的 byte/short/ushort/int/uint/float/long/ulong/double），按运行时类型自动选择精度。</param>
        /// <param name="scale">线性系数（斜率）。</param>
        /// <param name="offset">线性偏移（截距）。</param>
        /// <returns>
        /// 成功时 IsSuccess = true，Content 为转换后的 object（整型/单精度类返回 float，64 位与 double 类返回 double）；
        /// 失败时 IsSuccess = false，Message 为 "转换出错：..."。
        /// </returns>
        /// <remarks>
        /// 1）scale 为 1 且 offset 为 0 时不做任何计算，原值直接返回，避免浮点误差；<br/>
        /// 2）计算结果会先 ToString("N4") 保留 4 位小数再转回数值，用于消除 0.30000000000000004 这类尾差；<br/>
        /// 3）不支持的类型（如 string/bool）原样返回，不报错。
        /// </remarks>
        [Description("获取线性转换结果")]
        public static OperateResult<object> GetMigrationValue(object value, float scale, float offset)
        {
            // 系数为 1、偏移为 0 时是恒等变换，直接返回，既省性能也避免浮点误差
            if (scale == 1.0 && offset == 0.0)
            {
                return OperateResult.CreateSuccessResult(value);
            }
            else
            {
                object val;
                try
                {
                    // 按装箱对象的运行时类型名分流，Name 得到的是 CLR 类型名（如 Int32、Single）
                    string type = value.GetType().Name;
                    switch (type.ToLower())
                    {
                        case "byte":
                        case "int16":
                        case "uint16":
                        case "int32":
                        case "uint32":
                        case "single":
                            // 32 位及以下用 float 计算，N4 保留 4 位小数后再转回 float
                            val = Convert.ToSingle((Convert.ToSingle(value) * scale +offset).ToString("N4"));
                            break;
                        case "int64":
                        case "uint64":
                        case "double":
                            // 64 位与 double 用 double 计算，避免精度丢失
                            val = Convert.ToDouble((Convert.ToDouble(value) * scale + offset).ToString("N4"));
                            break;
                        default:
                            // 非数值类型（string、bool 等）不参与换算
                            val = value;
                            break;
                    }
                    return OperateResult.CreateSuccessResult(val);
                }
                catch (Exception ex)
                {
                    // 溢出、类型不支持强转等异常统一转成失败结果，不向上抛
                    return new OperateResult<object>("转换出错：" + ex.Message);
                }

            }
        }

        /// <summary>
        /// 线性转换后的设定值：把用户输入的显示值反算成 PLC 原始值。<br/>
        /// 公式为“原始值 = (设定值 - offset) / scale”。
        /// </summary>
        /// <param name="set">用户输入的设定值字符串（来自输入框）。</param>
        /// <param name="type">目标数据类型，决定结果转换到哪种数值类型并做范围校验。</param>
        /// <param name="scale">线性系数（斜率），不能为 0。</param>
        /// <param name="offset">线性偏移（截距）。</param>
        /// <returns>
        /// 成功时 IsSuccess = true，Content 为转换后数值的字符串形式（可直接下发）；
        /// 失败时 IsSuccess = false，Message 为 "转换出错，设置范围：min-max"。
        /// </returns>
        /// <remarks>
        /// scale 为 1 且 offset 为 0 时走恒等分支，只按 type 做类型转换与范围校验；
        /// 否则先做除法反算再转换。字符串无法解析、数值越界都会进入失败分支，
        /// 因此调用方必须先判断 IsSuccess 再使用 Content。
        /// </remarks>
        [Description("线性转换后的设定值")]
        public static OperateResult<string> SetMigrationValue(string set, DataType type, float scale, float offset)
        {
            // 先构造一个“失败”结果，任何分支成功后再把 IsSuccess 改成 true
            OperateResult<string> result = new OperateResult<string>(false);
            if (scale == 1.0 && offset == 0.0)
            {
                try
                {
                    // 恒等分支：无需反算，按目标类型做一次转换 + 越界检查即可
                    switch (type)
                    {
                        case DataType.Byte:
                            result.Content = Convert.ToByte(set).ToString();
                            break;
                        case DataType.Short:
                            result.Content = Convert.ToInt16(set).ToString();
                            break;
                        case DataType.UShort:
                            result.Content = Convert.ToUInt16(set).ToString();
                            break;
                        case DataType.Int:
                            result.Content = Convert.ToInt32(set).ToString();
                            break;
                        case DataType.UInt:
                            result.Content = Convert.ToUInt32(set).ToString();
                            break;
                        case DataType.Long:
                            result.Content = Convert.ToInt64(set).ToString();
                            break;
                        case DataType.ULong:
                            result.Content = Convert.ToUInt64(set).ToString();
                            break;
                        case DataType.Float:
                            result.Content = Convert.ToSingle(set).ToString();
                            break;
                        case DataType.Double:
                            result.Content = Convert.ToDouble(set).ToString();
                            break;
                        default:
                            // 非数值类型不做转换，原样返回
                            result.Content = set;
                            break;
                    }
                    result.IsSuccess = true;
                    return result;
                }
                catch (Exception)
                {
                    // 格式错误或超出该类型范围
                    result.IsSuccess = false;
                    result.Message = "转换出错，" + GetErrorMsg(type);
                    return result;
                }
            }
            else
            {
                try
                {
                    // 反算分支：原始值 = (设定值 - offset) / scale
                    switch (type)
                    {
                        case DataType.Byte:
                            result.Content = Convert.ToByte((Convert.ToSingle(set) - offset) / scale).ToString();
                            break;
                        case DataType.Short:
                            result.Content = Convert.ToInt16((Convert.ToSingle(set) - offset) / scale).ToString();
                            break;
                        case DataType.UShort:
                            result.Content = Convert.ToUInt16((Convert.ToSingle(set) - offset) / scale).ToString();
                            break;
                        case DataType.Int:
                            result.Content = Convert.ToInt32((Convert.ToSingle(set) - offset) / scale).ToString();
                            break;
                        case DataType.UInt:
                            result.Content = Convert.ToUInt32((Convert.ToSingle(set) - offset) / scale).ToString();
                            break;
                        case DataType.Long:
                            result.Content = Convert.ToInt64((Convert.ToSingle(set) - offset) / scale).ToString();
                            break;
                        case DataType.ULong:
                            result.Content = Convert.ToUInt64((Convert.ToSingle(set) - offset) / scale).ToString();
                            break;
                        case DataType.Float:
                            result.Content = Convert.ToSingle((Convert.ToSingle(set) - offset) / scale).ToString();
                            break;
                        case DataType.Double:
                            result.Content = Convert.ToDouble((Convert.ToSingle(set) - offset) / scale).ToString();
                            break;
                        default:
                            result.Content = set;
                            break;
                    }
                    result.IsSuccess = true;
                    return result;
                }
                catch (Exception)
                {
                    // scale 为 0、输入非数字、结果越界都会走到这里
                    result.IsSuccess = false;
                    result.Message = "转换出错，" + GetErrorMsg(type);
                    return result;
                }
            }
        }

    }
}
