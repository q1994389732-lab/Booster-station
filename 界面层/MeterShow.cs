using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace xbd.PressurizationSationPro
{
    /// <summary>
    /// 数字仪表小控件（主界面底部一排用的就是它）。
    /// 由三部分组成：参数名文字、数值文字、下方一个 xbdAnalogMeter 指针表。
    /// 做成 UserControl 是为了能在设计器里拖拽复用，并通过下面的自定义属性
    /// 在属性面板里直接配置名称、单位、量程，不用改代码。
    /// </summary>
    public partial class MeterShow : UserControl
    {
        /// <summary>初始化控件</summary>
        public MeterShow()
        {
            InitializeComponent();
        }
        /// <summary>参数名（默认"出水管温度"）</summary>
        private string paramName= "出水管温度";
        /// <summary>
        /// 参数名称。设置后会同步显示到控件左侧的文字标签上。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("设置或获取变量的名字")]
        public string ParamName
        {
            get { return paramName; }
            set { paramName = value; this.lbl_ParamName.Text = paramName; }
        }
        /// <summary>当前数值（默认 0）</summary>
        private float paramValue=0.0f;
        /// <summary>
        /// 当前数值。设置后自动按两位小数 + 单位显示到数值标签上。
        /// 主界面采集线程每次刷新都会给这个属性赋值。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("设置或获取变量的名字")]
        public float ParamValue
        {
            get { return paramValue; }
            set { paramValue =value;this.lbl_paramValue.Text=paramValue.ToString("F2") + unit; }
        }
        /// <summary>单位符号（默认温度 ℃，压力类控件在设计器里改成 bar）</summary>
        private string unit="℃";

        /// <summary>
        /// 单位符号。修改后立即刷新数值显示（数值本身不变，只重拼单位）。
        /// </summary>
        public string Unit
        {
            get { return unit; }
            set { unit = value; this.lbl_paramValue.Text = paramValue.ToString("F2") + unit; }
        }
        /// <summary>量程上限（默认 100）</summary>
        private float meterMax=100.0f;
        /// <summary>
        /// 表盘量程上限，会同步设置到内部指针表的最大值。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("设置或获取变量的名字")]
        public float MeterMax
        {
            get { return meterMax; }
            set { meterMax = value; this.meter_param.MaxValue = meterMax; }
        }
        /// <summary>量程下限（默认 100，实际使用时应按需设置，通常为 0）</summary>
        private float meterMin = 100.0f;
        /// <summary>
        /// 表盘量程下限。
        /// 注意：这里把 meterMax 赋给了 MinValue，看起来是笔误（本意应为 meterMin），
        /// 会导致下限被设成上限值。当前界面没用到该属性，所以暂未暴露问题。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("设置或获取变量的名字")]
        public float MeterMin
        {
            get { return meterMin; }
            set { meterMin = value; this.meter_param.MinValue = meterMax; }
        }


    }
}
