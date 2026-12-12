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
    /// 单按钮提示框（"确定"型消息）。
    /// 项目里所有"查询失败 / 指令下发失败 / 写入失败"之类的提示都用它，
    /// 好处是样式和工业 HMI 界面统一，不用系统自带的 MessageBox。
    /// 与之对应的是 FrmMsgWithAck：那个有"确定 + 取消"两个按钮。
    /// </summary>
    public partial class FrmMsgNoAck : Form
    {
        /// <summary>
        /// 构造函数：把提示内容和标题填到界面上。
        /// </summary>
        /// <param name="message">正文提示文字</param>
        /// <param name="title">对话框标题（如"数据查询""设备控制"）</param>
        public FrmMsgNoAck(string message ,string title)
        {
            InitializeComponent();
            this.TopMost = true;      // 置顶，保证不会被主界面盖住
            this.lbl_mes.Text = message;
            this.lbl_title.Text = title;
        }

        /// <summary>确定：关闭并返回 OK</summary>
        private void btn_ok_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        /// <summary>右上角关闭</summary>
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
    }
}
