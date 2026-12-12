using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace xbd.PressurizationStationPro
{
    /// <summary>
    /// INI 配置文件读写帮助类。
    /// 直接调用 Windows kernel32 的三个 API 操作 ini 文件，
    /// 好处是不依赖任何第三方库，生成的 ini 结构与现场工程师熟悉的格式完全一致（可直接用记事本编辑）。
    /// 文件结构约定为：
    ///   [通信参数]  ip地址=... / cpu类型=... / 机架号=... / 插槽号=...
    ///   [系统参数]  开机启动=... / 息屏时间=... / 注销时间=... / 摄像头=...
    /// </summary>
    public class IniConfigHelper
    {
        /// <summary>默认 ini 文件路径（当前版本各调用方都显式传路径，此字段保留兼容无参重载）</summary>
        private static string filePath = "";

        #region API函数声明

        /// <summary>
        /// 写入一个键值（对应 kernel32!WritePrivateProfileString）。
        /// 若 section/key 不存在会自动创建；返回 0 表示失败。
        /// </summary>
        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(string section, string key,
            string val, string filePath);

        /// <summary>
        /// 读取一个键值（ANSI 版本）。结果由 retVal 带回，找不到时返回 def。
        /// </summary>
        [DllImport("kernel32", EntryPoint = "GetPrivateProfileString")]
        private static extern long GetPrivateProfileString(string section, string key,
            string def, StringBuilder retVal, int size, string filePath);

        /// <summary>
        /// 读取一个键值（字节数组版本）。用于 ReadSections / ReadKeys 这种
        /// "一次取回多段/多键（以 \0 分隔的字符串块）"的场景。
        /// </summary>
        [DllImport("kernel32", EntryPoint = "GetPrivateProfileString")]
        private static extern uint GetPrivateProfileStringA(string section, string key,
            string def, Byte[] retVal, int size, string filePath);

        #endregion

        #region 读取Sections
        /// <summary>
        ///  ReadSections
        /// </summary>
        /// <param name="iniFilename">文件路径</param>
        /// <returns>集合</returns>
        public static List<string> ReadSections(string iniFilename)
        {
            List<string> result = new List<string>();
            Byte[] buf = new Byte[65536];
            // 传 section=null、key=null 表示"取所有段名"
            uint len = GetPrivateProfileStringA(null, null, null, buf, buf.Length, iniFilename);
            // 返回的是一串以 \0 结尾的字符串，这里按 \0 拆开逐段取出
            int j = 0;
            for (int i = 0; i < len; i++)
            {
                if (buf[i] == 0)
                {
                    result.Add(Encoding.Default.GetString(buf, j, i - j));   // 从上一个 \0 之后取到当前 \0
                    j = i + 1;                                              // 下一段的起点
                }
            }
            return result;
        }

        #endregion

        #region 读Keys
        /// <summary>
        /// ReadKeys
        /// </summary>
        /// <param name="SectionName">区域名称</param>
        /// <param name="iniFilename">路径</param>
        /// <returns>集合</returns>
        public static List<string> ReadKeys(string SectionName, string iniFilename)
        {
            List<string> result = new List<string>();
            Byte[] buf = new Byte[65536];
            // 传 section=SectionName、key=null 表示"取该段下的所有键名"
            uint len = GetPrivateProfileStringA(SectionName, null, null, buf, buf.Length, iniFilename);
            // 同 ReadSections：按 \0 分隔逐个切出键名
            int j = 0;
            for (int i = 0; i < len; i++)
            {
                if (buf[i] == 0)
                {
                    result.Add(Encoding.Default.GetString(buf, j, i - j));
                    j = i + 1;
                }
            }
            return result;
        }
        #endregion

        #region 读Ini文件

        /// <summary>
        ///  ReadIniData
        /// </summary>
        /// <param name="Section">区域</param>
        /// <param name="Key">键</param>
        /// <param name="NoText">默认值</param>
        /// <returns>返回值</returns>
        public static string ReadIniData(string Section, string Key, string Defaut)
        {
            return ReadIniData(Section, Key, Defaut, filePath);
        }

        /// <summary>
        ///  读取指定 ini 文件中某个键的值。
        /// </summary>
        /// <param name="Section">区域（如"通信参数"）</param>
        /// <param name="Key">键（如"ip地址"）</param>
        /// <param name="Default">默认值：键不存在时返回它，保证调用方一定能拿到可用的字符串</param>
        /// <param name="iniFilePath">ini 文件完整路径</param>
        /// <returns>读取到的值；文件不存在时返回空字符串</returns>
        public static string ReadIniData(string Section, string Key, string Default, string iniFilePath)
        {
            if (File.Exists(iniFilePath))
            {
                StringBuilder temp = new StringBuilder(1024);
                // 用 StringBuilder 接收结果，1024 是缓冲区字符数上限
                GetPrivateProfileString(Section, Key, Default, temp, 1024, iniFilePath);
                return temp.ToString();
            }
            else return string.Empty;   // 文件都没有，直接返回空串
        }

        #endregion

        #region 写Ini文件

        /// <summary>
        /// 写入键值到默认 ini 文件（使用类内 filePath 字段）。
        /// 当前版本的调用方都显式传路径，此重载保留作为便捷写法。
        /// </summary>
        /// <param name="Section">区域</param>
        /// <param name="Key">键</param>
        /// <param name="Value">值</param>
        /// <returns>是否成功</returns>
        public static bool WriteIniData(string Section, string Key, string Value)
        {
            return WriteIniData(Section, Key, Value, filePath);
        }

        /// <summary>
        /// 写入一个键值到指定 ini 文件。
        /// </summary>
        /// <param name="Section">区域（如"通信参数"）</param>
        /// <param name="Key">键（如"ip地址"）</param>
        /// <param name="Value">值</param>
        /// <param name="iniFilePath">路径</param>
        /// <returns>是否成功</returns>
        public static bool WriteIniData(string Section, string Key, string Value, string iniFilePath)
        {
            // API 返回写入的字符数，0 表示失败（通常是文件只读或路径无权限）
            long OpStation = WritePrivateProfileString(Section, Key, Value, iniFilePath);
            return OpStation != 0;
        }
        #endregion

    }
}
