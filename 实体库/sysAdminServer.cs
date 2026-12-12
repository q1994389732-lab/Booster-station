using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using xbd.PressurizationStationPro;

namespace xbd.PressurizationSationPro
{
    /// <summary>
    /// 用户管理服务：登录校验与用户列表查询，数据来自 SQLite 的 SysAdmin 表。
    /// </summary>
    public class sysAdminServer
    {
        /// <summary>
        /// 获取所有用户（用于登录窗体的用户名下拉框）。
        /// </summary>
        /// <returns>用户列表，没有数据时返回空列表而不是 null</returns>
        public List<sysAdmin> QuerySysadmin()
        {
            string sql = "select LoginID, LoginName ,LoginPWD, RoleName from sysAdmin ";
            List<sysAdmin> sysAdmins = new List<sysAdmin>();
            SQLiteDataReader dataReader = null;
            try
            {
                dataReader = SQLiteHelper.ExecuteReader(sql);
                while (dataReader.Read())
                {
                    sysAdmins.Add(new sysAdmin()
                    {
                        LoginID = Convert.ToInt32(dataReader["LoginID"]),
                        LoginName = dataReader["LoginName"].ToString(),
                        LoginPwd = dataReader["LoginPWD"].ToString(),
                        // RoleName 在库里存的是中文名称，转成枚举便于代码里做权限判断；
                        // 这里必须用容错解析，库里存了非法值（如 "123"）不能把整个登录界面带崩
                        RoleName = ToRoleName(dataReader["RoleName"])
                    });
                }
            }
            finally
            {
                // 无论是否异常都要关：ExecuteReader 用了 CloseConnection，读器一关连接才会释放
                if (dataReader != null && !dataReader.IsClosed) dataReader.Close();
            }
            return sysAdmins;
        }

        /// <summary>
        /// 把数据库里 RoleName 字段的文本转成枚举，做不抛异常的容错处理。
        /// 解析规则：
        ///   1）先按枚举名精确匹配（操作员 / 管理员 / 工程师）；
        ///   2）匹配不上再按关键字猜（含"管理"→管理员，含"工程"→工程师）；
        ///   3）仍然认不出来就按最小权限"操作员"处理，绝不抛异常中断登录。
        /// </summary>
        private static RoleName ToRoleName(object dbValue)
        {
            string text = dbValue == null ? string.Empty : dbValue.ToString().Trim();
            RoleName role;
            if (Enum.TryParse(text, out role) && Enum.IsDefined(typeof(RoleName), role))
            {
                return role;
            }
            if (text.Contains("管理")) return RoleName.管理员;
            if (text.Contains("工程")) return RoleName.工程师;
            return RoleName.操作员;   // 兜底：最小权限
        }
        /// <summary>
        /// 登入校验：用户名 + 密码匹配则返回带 ID 和角色的用户对象。
        /// </summary>
        /// <param name="sysadmin">只用到 LoginName 和 LoginPwd 两个字段</param>
        /// <returns>校验通过返回填充好的对象；不通过返回 null</returns>
        public sysAdmin AdminLogIn(sysAdmin sysadmin)
        {
            // 参数化查询，避免密码里带单引号导致语法错误或注入
            string sql = "select LoginID, RoleName from sysAdmin where LoginPWD=@LoginPWD and LoginName=@LoginName";
            SQLiteParameter[] parameter = new SQLiteParameter[]
            {
                new SQLiteParameter("@LoginName",sysadmin.LoginName),
                new SQLiteParameter("@LoginPWD",sysadmin.LoginPwd)
            };
            SQLiteDataReader dataReader = null;
            try
            {
                dataReader = SQLiteHelper.ExecuteReader(sql, parameter);
                if (dataReader.Read())   // 能读到行说明账号密码匹配
                {
                    sysadmin.LoginID = Convert.ToInt32(dataReader["LoginID"]);
                    sysadmin.RoleName = ToRoleName(dataReader["RoleName"]);
                }
                else
                {
                    sysadmin = null;   // 登录失败，返回 null 让调用方提示
                }
            }
            finally
            {
                if (dataReader != null && !dataReader.IsClosed) dataReader.Close();
            }
            return sysadmin;
        }

        public bool AddSysAdmin(sysAdmin sysAdmin)
        {
            StringBuilder stringBuilder = new StringBuilder();

            stringBuilder.Append("Insert into SysAdmin(LoginName,LoginPwd,RoleName) ");
            stringBuilder.Append("values(@LoginName,@LoginPwd,@RoleName)");

            SQLiteParameter[] parameters = new SQLiteParameter[]
            {
            new SQLiteParameter("@LoginName",sysAdmin.LoginName),
            new SQLiteParameter("@LoginPwd",sysAdmin.LoginPwd),
            new SQLiteParameter("@RoleName",sysAdmin.RoleName.ToString()),
            };

            return SQLiteHelper.ExecuteNonQuery(stringBuilder.ToString(), parameters) == 1;
        }
        public bool ModifySysAdmin(sysAdmin sysAdmin)
        {
            StringBuilder stringBuilder = new StringBuilder();

            stringBuilder.Append("Update SysAdmin set LoginName=@LoginName,LoginPwd=@LoginPwd,RoleName=@RoleName ");
            stringBuilder.Append("where LoginId=@LoginId");

            SQLiteParameter[] parameters = new SQLiteParameter[]
            {
            new SQLiteParameter("@LoginId",sysAdmin.LoginID),
            new SQLiteParameter("@LoginName",sysAdmin.LoginName),
            new SQLiteParameter("@LoginPwd",sysAdmin.LoginPwd),
            new SQLiteParameter("@RoleName",sysAdmin.RoleName.ToString()),
            };

            return SQLiteHelper.ExecuteNonQuery(stringBuilder.ToString(), parameters) == 1;
        }

        /// <summary>
        /// 删除用户，根据LoginId
        /// </summary>
        /// <param name="loginId"></param>
        /// <returns></returns>
        public bool DeleteSysAdmin(int loginId)
        {
            string sql = "Delete from SysAdmin where LoginId=@LoginId";

            SQLiteParameter[] parameters = new SQLiteParameter[]
            {
            new SQLiteParameter("@LoginId",loginId),
            };

            return SQLiteHelper.ExecuteNonQuery(sql, parameters) == 1;
        }
    }


}

