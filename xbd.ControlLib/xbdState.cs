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
    /// 运行状态指示控件：通过切换背景图片显示设备当前处于“运行”还是“停止”状态，
    /// 常用于 HMI 流程图或设备列表中直观标识设备状态。
    /// </summary>
    public partial class xbdState : UserControl
    {
        /// <summary>
        /// 构造函数：初始化控件及其子组件。
        /// </summary>
        public xbdState()
        {
            InitializeComponent();
        }

        private bool state = false;

        /// <summary>
        /// 获取或设置设备状态：true 为运行（显示 Run 图片），false 为停止（显示 Stop 图片）。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("获取或设置状态")]
        public bool State
        {
            get { return state; }
            set
            {
                if (state != value)
                {
                    state = value;
                    // 状态变化时切换背景图：运行 / 停止
                    this.BackgroundImage = state ? Properties.Resources.Run : Properties.Resources.Stop;
                }
            }
        }
    }
}
