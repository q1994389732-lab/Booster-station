using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace xbd.PressurizationSationPro
{
    /// <summary>
    /// 阀门操作的二次确认窗体。
    /// 在主界面双击阀门图元时弹出，显示"是否确定要打开/关闭×××阀？"，
    /// 用户点确定才真正下发 PLC 指令，避免误触导致工艺异常。
    /// </summary>
    public partial class FrmValveControl : Form
    {
        /// <summary>
        /// 构造函数：保存上下文，并根据阀门当前状态生成"下一步动作"的提示文字。
        /// </summary>
        /// <param name="valveName">阀门名称（"进水阀"/"出水阀"），用于决定调用哪个控制方法</param>
        /// <param name="state">阀门当前状态（true=已打开）</param>
        /// <param name="dataServer">PLC 数据服务，用于下发指令</param>
        public FrmValveControl(string valveName, bool state, plcDataServer dataServer)
        {
            InitializeComponent();
            this.TopMost = true;      // 置顶，防止被主界面遮住
            this.valveName = valveName;
            this.state = state;
            this.dataServer = dataServer;
            // 当前是"开"则提示要"关闭"，反之提示"打开"
            this.lbl_mes.Text = "是否确定要" + (this.state ? "关闭" : "打开") + valveName + "?";
        }
        /// <summary>阀门当前状态（true=已打开）</summary>
        private bool state = false;
        /// <summary>PLC 数据服务引用（主窗体传入，共用同一个连接）</summary>
        private plcDataServer dataServer;
        /// <summary>阀门名称，switch 时用来区分是进水阀还是出水阀</summary>
        private string valveName = String.Empty;

        /// <summary>
        /// "确定"按钮：按阀门名分发到对应的控制方法。
        /// 目标状态取 !state（当前开就关，当前关就开）；未连接 PLC 时直接提示，不下发。
        /// </summary>
        private void btn_ok_Click(object sender, EventArgs e)
        {
            if (dataServer.isConnceted)
            {
                bool result = true;
                switch (valveName)
                {
                    case "进水阀":
                        result = dataServer.ValveinControl(!this.state);   // 取反 = 目标状态
                        break;
                    case "出水阀":
                        result = dataServer.ValveoutControl(!this.state);
                        break;
                    default:
                        // 图元没设 ValveName 时会走到这里，提示而不是静默失败
                        new FrmMsgNoAck("未知阀门名请检查", "请检查阀门控制").ShowDialog();
                        break;
                }
                if (result)
                {
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    // 写 PLC 失败（超时/断线），提示用户
                    new FrmMsgNoAck("阀门控制失败请检查", "请检查阀门控制").ShowDialog();
                }
            }
            else
            {
                new FrmMsgNoAck("plc连接失败请检查", "请检查阀门控制").ShowDialog();
            }
        }


        /// <summary>右上角关闭（等于取消）</summary>
        private void lab_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #region 无边框拖动 
        // 窗体无系统标题栏，用标题区域（Panel）的按下/移动事件模拟拖动窗口。

        /// <summary>按下时记录的鼠标客户区坐标</summary>
        private Point mPoint;
        private void Panel_MouseDown(object sender, MouseEventArgs e)
        {
            mPoint = new Point(e.X, e.Y);
        }

        private void Panel_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Location = new Point(this.Location.X + e.X - mPoint.X, this.Location.Y + e.Y - mPoint.Y);
            }
        }
        #endregion

        /// <summary>
        /// "取消"按钮。
        /// 注意：这里返回的是 OK 而不是 Cancel，是历史遗留写法。
        /// 调用方（主界面 CommonValve_DoubleClick）没有判断返回值，所以暂时没有影响；
        /// 若以后要根据返回值做事，需要先改成 DialogResult.Cancel。
        /// </summary>
        private void btn_cancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }
    }
}
