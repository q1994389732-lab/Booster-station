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
using xbd.s7netplus.Types;

namespace xbd.PressurizationSationPro
{
    public partial class FrmUserManage : Form
    {
        public FrmUserManage()
        {
            InitializeComponent();
            this.dgv_User.AutoGenerateColumns = false;
            // 库里密码存的是 DES 密文，表格里要显示成明文，否则看到的是 "MB/F/Cluolg=" 这种乱码
            this.dgv_User.CellFormatting += Dgv_User_CellFormatting;
            this.Load += FrmUserManage_Load; 
        }

        /// <summary>把"用户密码"列显示成解密后的明文（只影响显示，不改数据源里的密文）</summary>
        private void Dgv_User_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == this.Column2.Index && e.Value != null)
            {
                string text = e.Value.ToString();
                if (text.Length > 0)
                {
                    e.Value = StringSecurityHelper.DESDecrypt(text);
                    e.FormattingApplied = true;
                }
            }
        }
        private sysAdminServer adminServer =new sysAdminServer();
        private List<sysAdmin>  sysAdmins = new List<sysAdmin>();

        private void FrmUserManage_Load(object sender, EventArgs e)
        {
            this.cmb_UserName.Items.AddRange(Enum.GetNames(typeof(RoleName)));
            RefreshUserList();
            if (sysAdmins.Count>0)
            {
                UpdateUserinfo(sysAdmins.First());
            }
        }
        private void RefreshUserList()
        {
            // 必须把查询结果赋给字段，原来只调了方法没接收返回值，
            // 导致 sysAdmins 永远是空列表 → 表格没有任何数据、"显示不出来"
            this.sysAdmins = adminServer.QuerySysadmin();
            if (sysAdmins.Count>0)
            {
                this.dgv_User.DataSource = null;
                this.dgv_User.DataSource = this.sysAdmins;
            }
            else
            {
                this.dgv_User.DataSource = null;
            }
        }
        private void UpdateUserinfo (sysAdmin sysAdmin)
        {
            this.txt_LoginName.Text = sysAdmin.LoginName;
            this.txt_loginPwd.Text =StringSecurityHelper.DESDecrypt( sysAdmin.LoginPwd);
            this.cmb_UserName.Text =sysAdmin.RoleName.ToString();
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

        private void dgv_User_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            DataGridViewHelper.DgvRowPostPaint(this.dgv_User ,e);
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            if (this.txt_LoginName.Text.Trim().Length==0)
            {
                new FrmMsgNoAck("用户密码不能为空", "添加用户").ShowDialog();
                return;
            }
            if (this.txt_loginPwd.Text.Trim().Length == 0)
            {
                new FrmMsgNoAck("用户密码不能为空", "添加用户").ShowDialog();
                return;
            }
            if (this.cmb_UserName.Text.Trim().Length == 0)
            {
                new FrmMsgNoAck("用户密码不能为空", "添加用户").ShowDialog();
                return;
            }

            if (sysAdmins.Where(c => c.LoginName == this.txt_LoginName.Text.Trim()).Count() > 0)
            {
                new FrmMsgNoAck("该用户名已存在，请更换！ ", "增加用户").ShowDialog();
                return;
            }
            // [3] 封装对象
            sysAdmin sysAdmin = new sysAdmin()
            {
                LoginName = this.txt_LoginName.Text.Trim(),
                LoginPwd = StringSecurityHelper.DESEncrypt(this.txt_loginPwd.Text.Trim()),
                RoleName = (RoleName)Enum.Parse(typeof(RoleName), this.cmb_UserName.Text)
            };

            // [4] 添加用户
            if (adminServer.AddSysAdmin(sysAdmin))
            {
                //刷新用户列表
                RefreshUserList();
            }
            else
            {
                new FrmMsgNoAck("添加用户失败，请检查！", "增加用户").ShowDialog();
                return;
            }
        }

        private void btn_modify_Click(object sender, EventArgs e)
        {
            if (this.txt_LoginName.Text.Trim().Length == 0)
            {
                new FrmMsgNoAck("用户密码不能为空", "添加用户").ShowDialog();
                return;
            }
            if (this.txt_loginPwd.Text.Trim().Length == 0)
            {
                new FrmMsgNoAck("用户密码不能为空", "添加用户").ShowDialog();
                return;
            }
            if (this.cmb_UserName.Text.Trim().Length == 0)
            {
                new FrmMsgNoAck("用户密码不能为空", "添加用户").ShowDialog();
                return;
            }
            // [3] 封装对象
            sysAdmin sysAdmin = new sysAdmin()
            {
                LoginID = sysAdmins[this.dgv_User.SelectedRows[0].Index].LoginID,
                LoginName = this.txt_LoginName.Text.Trim(),
                // 必须和登入校验保持一致：库里存的是 DES 密文，这里漏加密会导致改完密码就登不进去
                LoginPwd = StringSecurityHelper.DESEncrypt(this.txt_loginPwd.Text.Trim()),
                RoleName = (RoleName)Enum.Parse(typeof(RoleName), this.cmb_UserName.Text)
            };

            // [4] 修改用户（原来误调用了新增 AddSysAdmin，会把"修改"变成插入一条重复用户）
            if (adminServer.ModifySysAdmin(sysAdmin))
            {
                //刷新用户列表
                RefreshUserList();
            }
            else
            {
                new FrmMsgNoAck("添加用户失败，请检查！", "增加用户").ShowDialog();
                return;
            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (this.dgv_User.SelectedRows.Count > 0)
            {
                //int loginId = Convert.ToInt32(this.dgv_User.SelectedRows[0].Cells[3].Value);
                int loginId = sysAdmins[this.dgv_User.SelectedRows[0].Index].LoginID;

                if (adminServer.DeleteSysAdmin(loginId))
                {
                    //刷新用户列表
                    RefreshUserList();
                }
                else
                {
                    new FrmMsgNoAck("删除用户失败，请检查！ ", "删除用户").ShowDialog();
                    return;
                }
            }
        }

        private void dgv_User_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                UpdateUserinfo(sysAdmins[e.RowIndex]);
            }
        }

        private void dgv_User_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            
                if (e.RowIndex >= 0)
                {
                    if (e.ColumnIndex == 1 && e.Value != null)
                    {
                        e.Value = StringSecurityHelper.DESDecrypt(e.Value.ToString());
                    }
                }
            
        }

        private void lab_Exit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
