using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using xbd.PressurizationStationPro;
using xbd.s7netplus;

namespace xbd.PressurizationStationPro
{
    /// <summary>
    /// 系统配置服务：把 Sysinfo 对象与磁盘上的 Sysinfo.ini 互相转换。
    /// 通过 Win32 的 ini 读写 API（IniConfigHelper）实现，不用 XML/JSON，
    /// 好处是现场工程师可以直接用记事本改配置。
    /// </summary>
    public class SysInfoService
    {
        /// <summary>
        /// 从指定 ini 文件读取系统配置。
        /// 每个键都给了默认值，所以即使 ini 缺项或首次运行，也能拿到可用配置继续启动。
        /// </summary>
        /// <param name="path">ini 文件完整路径（程序目录下的 Sysinfo.ini）</param>
        /// <returns>成功返回配置对象；文件/格式异常时返回 null（调用方据此提示"参数加载失败"）</returns>
        public Sysinfo GetSysinfoFromPath(string path)
        {
            try
            {
                Sysinfo sysinfo = new Sysinfo();

                // ---------- [通信参数] 段：连接 PLC 用 ----------
                sysinfo.IpAddress = IniConfigHelper.ReadIniData("通信参数", "ip地址", "192.168.10.100", path);
                // cpu类型 存的是枚举名字符串，忽略大小写解析回枚举
                sysinfo.CpuType = (CpuType)Enum.Parse(typeof(CpuType), IniConfigHelper.ReadIniData("通信参数", "cpu类型", "192.168.10.100", path), true);
                sysinfo.Rock = Convert.ToInt16(IniConfigHelper.ReadIniData("通信参数", "机架号", "192.168.10.100", path));
                sysinfo.Slot = Convert.ToInt16(IniConfigHelper.ReadIniData("通信参数", "插槽号", "192.168.10.100", path));

                // ---------- [系统参数] 段：界面行为 ----------
                sysinfo.AutoStart = IniConfigHelper.ReadIniData("系统参数", "开机启动", "1", path) == "1";   // "1"=开机自启
                sysinfo.ScreenTime = Convert.ToInt16(IniConfigHelper.ReadIniData("系统参数", "息屏时间", "192.168.10.100", path));   // 单位：秒
                sysinfo.LogoffTime = Convert.ToInt16(IniConfigHelper.ReadIniData("系统参数", "注销时间", "192.168.10.100", path));   // 单位：秒
                sysinfo.CameraTime = Convert.ToInt16(IniConfigHelper.ReadIniData("系统参数", "摄像头", "192.168.10.100", path));     // 摄像头设备序号
                return sysinfo;
            }
            catch (Exception)
            {
                // 值格式不对（例如 ip 位置写了非数字）时转换会抛异常，统一返回 null 由上层提示
                return null;
            }
           
        }

        /// <summary>
        /// 把配置对象写回 ini 文件。
        /// 用 &amp;= 逐项累积结果：任意一项写失败，最终就返回 false。
        /// </summary>
        /// <param name="sysinfo">要保存的配置</param>
        /// <param name="Path">ini 文件路径</param>
        /// <returns>全部写入成功返回 true</returns>
        public bool SetSysinfotoPath(Sysinfo sysinfo ,string Path   )
        {
            bool Result = true;
            // ---------- [通信参数] ----------
            Result &= IniConfigHelper.WriteIniData("通信参数", "ip地址", sysinfo.IpAddress, Path);
            Result &= IniConfigHelper.WriteIniData("通信参数", "cpu类型", sysinfo.CpuType.ToString(), Path);
            Result &= IniConfigHelper.WriteIniData("通信参数", "机架号", sysinfo.Rock.ToString(), Path);
            Result &= IniConfigHelper.WriteIniData("通信参数", "插槽号", sysinfo.Slot.ToString(), Path);

            // ---------- [系统参数] ----------
            // 开机启动在 ini 里用 "1"/"0" 表示，而不是 True/False
            Result &= IniConfigHelper.WriteIniData("系统参数", "开机启动", sysinfo.AutoStart?"1":"0", Path);
            Result &= IniConfigHelper.WriteIniData("系统参数", "息屏时间", sysinfo.ScreenTime.ToString(), Path);
            Result &= IniConfigHelper.WriteIniData("系统参数", "注销时间", sysinfo.LogoffTime.ToString(), Path);
            Result &= IniConfigHelper.WriteIniData("系统参数", "摄像头", sysinfo.CameraTime.ToString(), Path);

            return Result;
        }
    }
    
}
