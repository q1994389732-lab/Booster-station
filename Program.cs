using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace xbd.PressurizationSationPro
{
    /// <summary>
    /// 程序入口。负责四件事：
    /// 1）开启 Windows 视觉样式（让自定义控件和系统控件外观统一）；
    /// 2）初始化 SQLite 连接字符串（数据库文件放在程序目录的 DataBaes 文件夹下）；
    /// 3）先弹出登录窗体，登录成功才继续（登录失败/关闭登录窗则直接退出）；
    /// 4）启动主窗体 Frm。
    /// 另外这里放了两个全局静态状态：锁屏计时计数和当前登录用户，
    /// 因为各窗体都需要访问，放在 Program 里最省事。
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]   // 必须是 STA 线程，否则窗体、剪贴板、摄像头等 COM 组件会异常
        static void Main()
        {
            // ---------- 全局异常兜底（必须在任何窗体创建之前挂上）----------
            // 目的：程序里任何地方没人接的异常，都不再只弹一个"未处理的异常"对话框，
            // 而是把异常类型、消息、堆栈（含内部异常）全部写进 程序目录\Log\Error.log。
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => ReportError("界面线程异常", e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) => ReportError("后台线程异常", e.ExceptionObject as Exception);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                // SQLite 数据库路径：程序目录\DataBaes\PressurizationSationProDB
                // （文件夹名 "DataBaes" 是历史拼写，改动前要同步改部署目录）
                // 注意关键字是 FailIfMissing（原来写成 FaillfMissing 拼错了一个字母）
                string connstr = "Data Source=" + Application.StartupPath + "\\DataBaes\\PressurizationSationProDB;Pooling=true;FailIfMissing=False";
                new SQLiteService().SetConnectStr(connstr);   // 保存到 SQLiteHelper.ConnString

                // ---------- 第一步：登录 ----------
                // 登录窗必须在主界面之前弹出：ShowDialog 是模态调用，这里会阻塞到窗体关闭为止。
                // 只有登录成功（DialogResult.OK）才继续往下走；用户直接点"x"关掉登录窗则退出程序，
                // 避免"没登录也能看到主界面"的越权问题。
                using (FrmLogin login = new FrmLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                    {
                        return;   // 未登录 → 结束程序（不进入主界面）
                    }
                }

                // ---------- 第二步：进入主界面 ----------
                Application.Run(new Frm());                  // 启动消息循环，显示主界面
            }
            catch (Exception ex)
            {
                // 启动阶段（含登录窗构造、主窗体构造）抛出的异常，统一记录 + 提示，不留白屏闪退
                ReportError("启动异常", ex);
            }
        }

        /// <summary>
        /// 只写日志、不弹窗。供各个 catch 块在已经有自己的提示框时调用，把堆栈留下来。
        /// </summary>
        /// <returns>日志文件路径（写失败返回空串）</returns>
        public static string LogError(string tag, Exception ex)
        {
            try
            {
                string dir = Path.Combine(Application.StartupPath, "Log");
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                string logPath = Path.Combine(dir, "Error.log");

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("=====================================================");
                sb.AppendLine("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] " + tag);
                sb.AppendLine(ex == null ? "（异常对象为 null）" : ex.ToString());
                sb.AppendLine();
                File.AppendAllText(logPath, sb.ToString(), Encoding.UTF8);
                return logPath;
            }
            catch
            {
                // 连日志都写不进去（目录只读/磁盘满）时也不能再抛，否则会盖住原始异常
                return string.Empty;
            }
        }

        /// <summary>
        /// 写日志 + 弹窗提示。弹窗只放"类型：消息"，完整堆栈看日志文件。
        /// </summary>
        public static void ReportError(string tag, Exception ex)
        {
            string logPath = LogError(tag, ex);

            string msg = ex == null ? "发生未知异常（异常对象为 null）" : ex.GetType().Name + "：" + ex.Message;
            if (!string.IsNullOrEmpty(logPath))
            {
                msg += "\r\n\r\n完整堆栈已写入：\r\n" + logPath;
            }
            MessageBox.Show(msg, "程序异常（" + tag + "）", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        /// <summary>
        /// 锁屏时间
        /// 实际是"无操作计数器"：每次界面定时器 Tick 加 1，检测到鼠标键盘操作就清零；
        /// 加到"息屏时间对应的次数"就触发锁屏。
        /// </summary>
        public static int  TickCount { get; set; }

        /// <summary>
        /// 当前登录用户。null 表示未登录（此时受权限控制的功能不可用）。
        /// </summary>
        public static sysAdmin CurrentUser ;
    }
}
