using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniExcelLibs.Attributes;

namespace xbd.PressurizationSationPro
{
    /// <summary>
    /// 历史数据模型，一条记录对应 HistoryData 表的一行，也对应导出的 Excel 的一行。
    /// 属性名与数据库字段名保持一致，导出时靠 [ExcelColumnName] 把英文字段名换成中文表头。
    /// 注意：数值统一用 string 存储（保留两位小数的格式化结果），
    /// 这样既能原样展示，也能避免 SQLite 浮点精度带来的显示差异。
    /// </summary>
    public class HistoryData
    {
        /// <summary>记录时间（精确到秒）</summary>
        [ExcelColumnName("日期时间")]
        public DateTime insertTime { get; set; }
        /// <summary>进口压力（bar）</summary>
        [ExcelColumnName("进口压力")]
        public string PressureIn { get; set; }
        /// <summary>出口压力（bar）</summary>
        [ExcelColumnName("出口压力")]
        public string PressureOut { get; set; }
        /// <summary>进口温度 1（℃）</summary>
        [ExcelColumnName("进口温度1")]
        public string TempIn1 { get; set; }
        /// <summary>进口温度 2（℃）</summary>
        [ExcelColumnName("进口温度2")]
        public string TempIn2 { get; set; }
        /// <summary>出口温度（℃）</summary>
        [ExcelColumnName("出口温度")]
        public string TempOut { get; set; }
        /// <summary>1# 水箱压力（bar）</summary>
        [ExcelColumnName("水箱压力1")]
        public string PressureTank1 { get; set; }
        /// <summary>2# 水箱压力（bar）</summary>
        [ExcelColumnName("水箱压力2")]
        public string PressureTank2 { get; set; }
        /// <summary>1# 水箱液位（m）</summary>
        [ExcelColumnName("液位压力1")]
        public string LeverTank1 { get; set; }
        /// <summary>2# 水箱液位（m）</summary>
        [ExcelColumnName("液位压力2")]
        public string LeverTank2 { get; set; }
        /// <summary>水箱出口压力（bar）</summary>
        [ExcelColumnName("水箱出口压力")]
        public string pressureTankout { get; set; }
       
    }
}
