using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using xbd.s7netplus;

namespace xbd.PressurizationStationPro
{
    /// <summary>
    /// 系统配置模型，对应程序目录下的 Sysinfo.ini。
    /// 分两组：[通信参数] 决定怎么连 PLC，[系统参数] 决定界面行为（自启/息屏/注销/摄像头）。
    /// </summary>
    public class Sysinfo
    {
       /// <summary>
       /// cpu类型
       /// </summary>
        public CpuType CpuType { get; set; }
        /// <summary>
        /// ip地址
        /// </summary>
        public string IpAddress { get; set; } = "127.0.0.1";
        /// <summary>
        /// 机架号
        /// </summary>
        public short Rock { get; set; }
        /// <summary>
        /// 插口号
        /// </summary>
        public short Slot { get; set; }
        /// <summary>
        /// 是否开机启动
        /// </summary>
        public bool AutoStart { get; set; }
        /// <summary>
        /// 无操作息屏时间
        /// </summary>
        public int ScreenTime { get; set; }
        /// <summary>
        /// 自动注销
        /// </summary>
        public int LogoffTime { get; set; }
        /// <summary>
        /// 摄像头
        /// </summary>
        public int CameraTime { get; set; }

    }
}
