using AForge.Video.DirectShow;
using Microsoft.Win32;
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
using xbd.s7netplus;


namespace xbd.PressurizationSationPro
{
    /// <summary>
    /// 参数设置窗体，分两个页签：
    ///   · 通信参数：PLC 的 IP、CPU 型号、机架号、插槽号；
    ///   · 系统参数：开机自启、息屏时间、自动注销时间、摄像头设备。
    /// 保存时统一写入程序目录的 Sysinfo.ini，并同步更新内存里的 Sysinfo 对象，
    /// 这样主界面不用重启就能用上新配置。
    /// </summary>
    public partial class FrmParamSet : Form
    {
        /// <summary>
        /// 构造函数：初始化 CPU 型号下拉框、枚举本机摄像头、把现有配置回填到各个输入框。
        /// </summary>
        /// <param name="infoService">配置读写服务（由主窗体传入，复用同一个实例）</param>
        /// <param name="sysInfoPath">ini 文件路径</param>
        /// <param name="sysinfo">当前生效的配置对象（修改后主界面立即可见）</param>
        public FrmParamSet(SysInfoService infoService, string sysInfoPath, Sysinfo sysinfo)
        {
            InitializeComponent();
            this.infoService = infoService;
            this.sysInfoPath = sysInfoPath;
            this.sysinfo = sysinfo;

            // CPU 型号下拉框的数据源直接用枚举名（S7200/S7300/S7400/S71200/S71500 等）
            this.cmb_CpuType.DataSource = Enum.GetNames(typeof(CpuType));

            // 枚举本机所有摄像头，把设备名填进下拉框，索引即设备序号
            FilterInfoCollection InfoCollection = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            foreach (FilterInfo item in InfoCollection)
            {
                this.cmb_camera.Items.Add(item.Name);
            }

            // 回填现有配置（首次运行配置可能为空，所以先判 null）
            if (this.sysinfo != null)

            {
                this.txt_ipAddress.Text = this.sysinfo.IpAddress;
                this.cmb_CpuType.Text = this.sysinfo.CpuType.ToString();
                this.txt_Rock.Text = this.sysinfo.Rock.ToString();
                this.txt_Solt.Text = this.sysinfo.Slot.ToString();

                this.toggle_AUTOStart.Checked = this.sysinfo.AutoStart;
                this.txt_ScreenTime.Text = this.sysinfo.ScreenTime.ToString();
                this.txt_logoffTime.Text = this.sysinfo.LogoffTime.ToString();
                // 摄像头序号必须小于实际设备数量，否则 SelectedIndex 赋值会越界抛异常
                if(InfoCollection.Count >this.sysinfo.CameraTime)
                {
                    this.cmb_camera.SelectedIndex = this.sysinfo.CameraTime;
                }
               


            }
            // 注意：事件在回填之后才挂，否则回填 Checked 时会触发一次注册表写入
            this.toggle_AUTOStart.CheckedChanged += this.toggle_AUTOStart_CheckedChanged;
        }
        /// <summary>配置读写服务</summary>
        private SysInfoService infoService;
        /// <summary>ini 文件路径</summary>
        private string sysInfoPath;
        /// <summary>当前配置对象（与主窗体共享同一个引用）</summary>
        private Sysinfo sysinfo;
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

        /// <summary>
        /// "保存"通信参数：把界面上的值写回对象 → 落盘到 ini → 成功则关闭窗体返回 OK。
        /// </summary>
        private void btn_plcSet_Click(object sender, EventArgs e)
        {
            if (this.sysinfo == null)
            {
                this.sysinfo = new Sysinfo();
            }
            // 逐项取界面值（Trim 掉用户误输入的空格）
            this.sysinfo.IpAddress = this.txt_ipAddress.Text.Trim();
            this.sysinfo.CpuType = (CpuType)Enum.Parse(typeof(CpuType), this.cmb_CpuType.Text.Trim(), true);
            this.sysinfo.Rock = Convert.ToInt16(this.txt_Rock.Text.Trim());
            this.sysinfo.Slot = Convert.ToInt16(this.txt_Solt.Text.Trim());
            bool Result = infoService.SetSysinfotoPath(this.sysinfo, this.sysInfoPath);
            if (Result)
            {
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                new FrmMsgNoAck("通信参数写入失败！", "通信参数").ShowDialog();

            }

        }

        /// <summary>取消：不保存，返回 Cancel</summary>
        private void btn_plcCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        /// <summary>
        /// "保存"系统参数：开机启动、息屏时间、注销时间、摄像头序号写回 ini。
        /// </summary>
        private void btn_sysSet_Click(object sender, EventArgs e)
        {
            if (this.sysinfo == null)
            {
                this.sysinfo = new Sysinfo();
            }
            this.sysinfo.AutoStart = this.toggle_AUTOStart.Checked;

            this.sysinfo.LogoffTime = Convert.ToInt32(this.txt_logoffTime.Text.Trim());   // 单位：秒
            this.sysinfo.ScreenTime = Convert.ToInt32(this.txt_ScreenTime.Text.Trim());   // 单位：秒
            this.sysinfo.CameraTime = this.cmb_camera.SelectedIndex;                     // 下拉框索引 = 设备序号
            bool Result = infoService.SetSysinfotoPath(this.sysinfo, this.sysInfoPath);
            if (Result)
            {
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                new FrmMsgNoAck("通信参数写入失败！", "通信参数").ShowDialog();

            }
        }

        /// <summary>取消：不保存，返回 Cancel</summary>
        private void btn_sysCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        /// <summary>右上角关闭</summary>
        private void lab_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// "开机启动"开关切换时，立即写注册表生效（不必点保存）。
        /// </summary>
        private void toggle_AUTOStart_CheckedChanged(object sender, EventArgs e)
        {
            AutoStart(this.toggle_AUTOStart.Checked);
        }
        #region 开机启动
        /// <summary>  
        /// 修改程序在注册表中的键值  
        /// 原理：在 HKCU\Software\Microsoft\Windows\CurrentVersion\Run 下增删一个名为
        /// PressurizationStationPro 的字符串值，值为程序自身路径，Windows 登录时就会自动启动它。
        /// 用 HKCU 而不是 HKLM，避免需要管理员权限。
        /// </summary>  
        /// <param name="isAuto">true:开机启动,false:不开机自启</param> 
        private void AutoStart(bool isAuto = true)
        {
            if (isAuto == true)
            {
                RegistryKey R_local = Registry.CurrentUser;
                RegistryKey R_run = R_local.CreateSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run");
                R_run.SetValue("PressurizationStationPro", System.Windows.Forms.Application.ExecutablePath);   // 写程序完整路径
                R_run.Close();
                R_local.Close();
            }
            else
            {
                RegistryKey R_local = Registry.CurrentUser;
                RegistryKey R_run = R_local.CreateSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run");
                // 第二个参数 false 表示"值不存在时不抛异常"，可以安全重复执行
                R_run.DeleteValue("PressurizationStationPro", false);
                R_run.Close();
                R_local.Close();
            }
        }
        #endregion
    }



}
