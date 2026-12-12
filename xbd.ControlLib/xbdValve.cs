using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace xbd.ControlLib
{
    /// <summary>
    /// 阀门控件：用图片表示管路中阀门的开/关状态，支持水平、垂直两种安装方向，
    /// 常用于 HMI 工艺流程图（P&amp;ID 图）中显示阀门开闭。
    /// </summary>
    public partial class xbdValve : UserControl
    {
        /// <summary>
        /// 构造函数：初始化控件及其子组件。
        /// </summary>
        public xbdValve()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 获取或设置阀门名称，通常显示为阀门编号（如 XV-101）。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("获取或设置阀门名称")]
        public string ValveName { get; set; }

        private bool state = false;

        /// <summary>
        /// 获取或设置阀门状态：true 为开阀（On），false 为关阀（Off），
        /// 赋值后会立即切换对应的阀门图片。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("获取或设置阀门状态")]
        public bool State
        {
            get { return state; }
            set
            {
                if (state != value)
                {
                    state = value;
                    UpdateImage(this.isVertical, state);
                }
            }
        }

        private bool isVertical = false;

        /// <summary>
        /// 获取或设置阀门图片的摆放方向：true 为垂直（竖管），false 为水平（横管）。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("获取或设置阀门的水平或垂直状态")]
        public bool IsVertical
        {
            get { return isVertical; }
            set
            {
                isVertical = value;
                UpdateImage(isVertical, this.state);
            }
        }

        /// <summary>
        /// 根据阀门方向与开闭状态，从资源中加载并设置控件的背景图片。
        /// </summary>
        /// <param name="isVertical">true 表示垂直方向，false 表示水平方向。</param>
        /// <param name="state">true 表示阀门打开，false 表示阀门关闭。</param>
        private void UpdateImage(bool isVertical, bool state)
        {
            if (isVertical)
            {
                // 垂直安装：按开/关状态选择竖管阀门的图片
                this.BackgroundImage = state ? Properties.Resources.VvalveOn : Properties.Resources.VvalveOff;
            }
            else
            {
                // 水平安装：按开/关状态选择横管阀门的图片
                this.BackgroundImage = state ? Properties.Resources.valveOn : Properties.Resources.valveOff;
            }
        }
    }
}
