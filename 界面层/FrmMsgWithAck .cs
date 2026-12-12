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
    /// 双按钮确认框（"确定 + 取消"型消息）。
    /// 用于需要用户明确表态的场景，例如"确认要执行某危险操作吗"。
    /// 点确定返回 DialogResult.OK，点取消返回 DialogResult.Cancel，调用方据此分支。
    /// </summary>
    public partial class FrmMsgWithAck : Form
    {
        /// <summary>
        /// 构造函数：填充提示正文与标题。
        /// </summary>
        /// <param name="message">正文提示文字</param>
        /// <param name="title">对话框标题</param>
        public FrmMsgWithAck(string message ,string title)
        {
            InitializeComponent();
            this.TopMost = true;
            this.lbl_mes.Text = message;
            this.lbl_title.Text = title;
        }

        /// <summary>确定：返回 OK</summary>
        private void btn_ok_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        /// <summary>右上角关闭（等同于取消）</summary>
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

        /// <summary>取消：返回 Cancel</summary>
        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            this.DialogResult= DialogResult.Cancel;
        }
    }
}
