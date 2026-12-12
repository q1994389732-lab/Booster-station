using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using xbd.PressurizationStationPro;

namespace xbd.PressurizationSationPro
{
    /// <summary>
    /// 用户登录窗体。
    /// 打开时把 SysAdmin 表里的用户名全部填进下拉框；用户选名字 + 输密码后校验，
    /// 成功则写入 Program.CurrentUser 并返回 DialogResult.OK，供主窗体判断。
    /// </summary>
    public partial class FrmLogin : Form
    {
        /// <summary>构造函数：这里只挂 Load 事件，实际数据加载在 FrmLogin_Load 里做。</summary>
        public FrmLogin()
        {
            InitializeComponent();
            this.Load += FrmLogin_Load;
        }
        /// <summary>用户数据服务（查询用户列表、校验密码）</summary>
        private sysAdminServer sysAdminServer=new sysAdminServer();

        /// <summary>
        /// 加载用户名列表。
        /// 一个用户都没有说明数据库没初始化，需要提示联系管理员。
        /// </summary>
        private void FrmLogin_Load(object sender, EventArgs e)
        {
            try
            {
                var sysAdmin = sysAdminServer.QuerySysadmin();
                if (sysAdmin.Count > 0)
                {
                    foreach (var item in sysAdmin)
                    {

                        this.cmb_User.Items.Add(item.LoginName);   // 只显示名字，不暴露密码
                    }
                    this.cmb_User.SelectedIndex = 0;   // 默认选第一个，省一次点击
                }
                else
                {
                    new FrmMsgNoAck("没有可以使用的用户，请联系管理员", "登入提示").ShowDialog();
                }
            }
            catch (Exception ex)
            {
                // 数据库文件缺失、表结构不对、数据非法等异常，统一提示而不是让程序直接崩掉；
                // 同时把完整堆栈写进 Log\Error.log，便于定位
                Program.LogError("FrmLogin_Load", ex);
                new FrmMsgNoAck("读取用户数据失败：" + ex.Message, "登入提示").ShowDialog();
            }
        }

        /// <summary>
        /// "登入"按钮：先做输入校验，再交数据库校验账号密码。
        /// 校验通过后把用户对象放进 Program.CurrentUser（全局静态），主界面据此显示用户名。
        /// </summary>
        private void btn_Login_Click(object sender, EventArgs e)
        {
            if (this.cmb_User.Text.Trim().Length==0)
            {
                new FrmMsgNoAck("请选择用户", "登入提示").ShowDialog();
                return;
            }
            if (this.txt_PWD.Text.Trim().Length == 0)
            {
                new FrmMsgNoAck("请输入密码", "登入提示").ShowDialog();   // 原来误写成了"请选择用户"
                this.txt_PWD.Focus();
                return;
            }
            // 组装查询条件：只需要名字和密码
            sysAdmin sysadmin = new sysAdmin()
            {
                LoginName = this.cmb_User.Text.Trim(),
                LoginPwd = StringSecurityHelper.DESEncrypt(this.txt_PWD.Text.Trim())
            };
            try
            {
                sysadmin = sysAdminServer.AdminLogIn(sysadmin);
            }
            catch (Exception ex)
            {
                Program.LogError("FrmLogin.btn_Login_Click", ex);
                new FrmMsgNoAck("登入失败：" + ex.Message, "登入提示").ShowDialog();
                return;
            }
            if (sysadmin == null)
            {
                new FrmMsgNoAck("用户名或密码不正确", "登入提示").ShowDialog();
                return;
            }
            else
            {
                // 先写全局用户，再置 DialogResult 关闭窗体（保证 ShowDialog 返回时 CurrentUser 已有值）
                Program.CurrentUser = sysadmin;
                this.DialogResult = DialogResult.OK;
            }
        }

        /// <summary>
        /// 密码框按键：按回车直接提交登录，省得去点按钮。
        /// 原来条件写成 (e.KeyCode == Keys.Enter) &amp;&amp; (e.KeyCode == Keys.Space)，
        /// 一个键不可能同时是回车和空格，所以回车登录永远不生效，这里改成只判断 Enter。
        /// </summary>
        private void txt_PWD_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;   // 阻止回车继续传给窗体（避免触发系统的"确定"默认按钮）
                btn_Login_Click(null, null);
            }
        }

        /// <summary>右上角关闭</summary>
        private void lbl_Close_Click(object sender, EventArgs e)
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
