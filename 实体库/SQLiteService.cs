using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using xbd.PressurizationStationPro;

namespace xbd.PressurizationSationPro
{
    /// <summary>
    /// 数据库初始化服务。程序启动时调用一次，把 SQLite 连接字符串交给 SQLiteHelper 静态保存，
    /// 之后所有 SQLiteHelper 的静态方法都直接用这个连接串，不必层层传递。
    /// </summary>
    public class SQLiteService
    {
        /// <summary>
        /// 设置连接字符串
        /// </summary>
        /// <param name="connstr">如 "Data Source=D:\...\PressurizationSationProDB;Pooling=true"</param>
        public void SetConnectStr(string connstr)
        {
          SQLiteHelper.ConnString = connstr;
        }
    }
}
