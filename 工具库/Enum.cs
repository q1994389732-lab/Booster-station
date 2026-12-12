using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace xbd.PressurizationSationPro
{
    /// <summary>
    /// 用户角色枚举。枚举项直接用中文名，是为了和数据库 RoleName 字段里存的中文值一一对应，
    /// Enum.Parse 时不需要再维护一张映射表。
    /// 权限粒度：操作员 = 只允许监视与常规操作；管理员 = 可改系统参数；
    /// 工程师 = 可改通信参数（PLC 地址、机架、插槽等）。
    /// </summary>
    public enum RoleName
    {
        /// <summary>操作员</summary>
        操作员,
            /// <summary>管理员</summary>
            管理员,
            /// <summary>工程师</summary>
            工程师
        }

}
