using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace xbd.PressurizationSationPro
{
    /// <summary>
    /// 操作员账号模型，对应 SysAdmin 表。
    /// 登录成功后由 Program.CurrentUser 持有，界面据此判断权限。
    /// </summary>
    public class sysAdmin
    {
        /// <summary>主键 ID（自增）</summary>
        public int LoginID { get; set; }
        /// <summary>登录名，登录窗体下拉框里显示的就是它</summary>
        public string LoginName { get; set; }
        /// <summary>登录密码（明文存储，仅内网使用场景）</summary>
        public string LoginPwd { get; set; }
        /// <summary>角色：操作员 / 管理员 / 工程师</summary>
        public RoleName RoleName { get; set; }
    }
}
