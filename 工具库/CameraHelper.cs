using AForge.Controls;
using AForge.Video.DirectShow;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace xbd.PressurizationStationPro
{
    /// <summary>
    /// 摄像头帮助类（基于 AForge.NET）。
    /// 负责枚举本机摄像头、把指定序号的摄像头画面显示到 VideoSourcePlayer 控件上，
    /// 以及关闭时正确释放设备句柄。
    /// 使用流程：new → StartCamera() → 显示中 → 窗体关闭时 StopCamera()。
    /// 注意：StartCamera 会抛异常（设备被占用/驱动异常），调用方需要处理。
    /// </summary>
    public class CameraHelper
    {
        /// <summary>
        /// 构造函数。
        /// </summary>
        /// <param name="cameraIndex">摄像头设备序号（从 0 开始，对应 Sysinfo.CameraTime）</param>
        /// <param name="videoSourcePlayer">AForge 的视频显示控件，界面上的 vsp_Panel</param>
        public CameraHelper(int cameraIndex, VideoSourcePlayer videoSourcePlayer)
        {
            this.CameraIndex = cameraIndex;
            this.VideoSourcePlayer = videoSourcePlayer;
        }

        /// <summary>要使用的摄像头设备序号</summary>
        public int CameraIndex { get; set; }

        /// <summary>视频显示控件（画面就画在这个控件上）</summary>
        public VideoSourcePlayer VideoSourcePlayer { get; set; }

        /// <summary>
        /// 设备源
        /// 用来操作摄像头
        /// </summary>
        private VideoCaptureDevice videoCapture;

        /// <summary>
        /// 摄像头设备集合
        /// </summary>
        private FilterInfoCollection infoCollection;
  
        /// <summary>
        /// 枚举本机所有视频输入设备（USB 摄像头、采集卡等）。
        /// </summary>
        /// <returns>设备信息集合，Count 即设备数量，[i].Name 是设备名</returns>
        public FilterInfoCollection GetCameraList()
        {
            return new FilterInfoCollection(FilterCategory.VideoInputDevice);
        }

        /// <summary>
        /// 启动摄像头预览。
        /// </summary>
        /// <exception cref="Exception">枚举设备失败时抛出，消息里带原始错误</exception>
        public void StartCamera()
        {
            try
            {
                this.infoCollection = GetCameraList();
            }
            catch (Exception ex)
            {
                throw new Exception($"设备获取失败:{ex.Message}");
            }

            //已有连接的摄像头时先关闭
            if (videoCapture != null)
            {
                StopCamera();
            }

            // 序号必须小于设备数量，否则索引越界；同时要排除负数（配置写成 -1 的情况）
            if (infoCollection.Count > this.CameraIndex&&this.CameraIndex>=0)
            {
                // MonikerString 是设备的唯一标识串，用它创建捕获对象
                videoCapture = new VideoCaptureDevice(infoCollection[this.CameraIndex].MonikerString);
                //启动摄像头
                this.VideoSourcePlayer.VideoSource = videoCapture;
                this.VideoSourcePlayer.Start();
            }
        }

        /// <summary>
        /// 关闭摄像头
        /// </summary>
        public void StopCamera()
        {
            if (this.VideoSourcePlayer.VideoSource != null)
            {
                //也可以用 Stop() 方法关闭
                //指示灯停止且等待
                this.VideoSourcePlayer.SignalToStop();
                //停止且等待
                this.VideoSourcePlayer.WaitForStop();
                this.VideoSourcePlayer.VideoSource = null;
            }
        }
    }
}
