using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace xbd.ControlLib
{
    /// <summary>
    /// 泵设备状态枚举：停止、运行、故障、备用。
    /// </summary>
    public  enum PumpState
    {
        停止,
        运行,
        故障,
        备用
    }

    /// <summary>
    /// 泵（电机）控件：根据泵状态显示对应的设备图片（停止/运行/故障/备用），
    /// 并支持双击触发点击事件，常用于 HMI 工艺流程图中表示泵的启停与报警状态。
    /// </summary>
    public partial class xbdMotor : UserControl
    {
        /// <summary>
        /// 构造函数：初始化控件及其子组件。
        /// </summary>
        public xbdMotor()
        {
            InitializeComponent();
        }

        private PumpState pumpState = 0;

        [Browsable(true), Category("自定义属性"), Description("获取或设置泵的设备状态")]
        /// <summary>
        /// 0：停止  1：运行  2：故障  3：备用
        /// 设置后会自动切换为对应状态的泵图片。
        /// </summary>
        public PumpState PumpState
        {
            get { return pumpState; }

            set
            {
                if (value != pumpState)
                {
                    pumpState = value;

                    switch (pumpState)
                    {
                        case PumpState.停止:
                            this.MainPic.Image = Properties.Resources.PumpStop;
                            break;
                        case PumpState.运行:
                            this.MainPic.Image = Properties.Resources.PumpRun;
                            break;
                        case PumpState.故障:
                            this.MainPic.Image = Properties.Resources.PumpFault;
                            break;
                        case PumpState.备用:
                            this.MainPic.Image = Properties.Resources.PumpSpare;
                            break;
                        default:
                            break;
                    }
                }
            }
        }

        /// <summary>
        /// 泵被双击时触发的事件，供上层弹出设备操作面板或切换控制权限。
        /// </summary>
        public event EventHandler PumpClickEvent;

        /// <summary>
        /// 图片双击处理：把双击动作转发为 <see cref="PumpClickEvent"/> 事件。
        /// </summary>
        /// <param name="sender">事件源（图片控件）。</param>
        /// <param name="e">事件参数。</param>
        private void MainPic_DoubleClick(object sender, EventArgs e)
        {
            PumpClickEvent?.Invoke(this, e);
        }
    }
}
