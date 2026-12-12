using System;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using xbd.ControlLib;
using xbd.PressurizationStationPro;
using xbd.s7netplus;
using Timer = System.Windows.Forms.Timer;
using xbd.PressurizationSationPro;

namespace xbd.PressurizationSationPro
{
    /// <summary>
    /// 系统主界面（智慧加压站 SCADA 监控主画面）。
    /// 主要职责分三块：
    /// 1）界面刷新：由一个 500ms 的 WinForms 定时器驱动，刷新系统时间、PLC 连接状态灯，
    ///    并处理"无操作息屏"和"超时自动注销"两个安防策略；
    /// 2）数据采集：Frm_Load 里开一个后台线程跑 PlcCommunication()，循环读 PLC 数据块，
    ///    把结果通过 Invoke 回主线程刷新到各个控件上，同时按每分钟一条的频率写入历史库；
    /// 3）设备操作：顶部工具按钮（参数设置/历史记录/数据报表/退出/用户登入/系统复位）
    ///    以及画面上的泵、阀门图元，最终都调用 plcDataServer 下发写 PLC 指令。
    /// </summary>
    public partial class Frm : Form
    {
        /// <summary>
        /// 构造函数。只负责"装配"：挂定时器、挂 Load/Closing 事件、创建通信对象并做一次试连接，
        /// 真正的采集循环要等窗体 Load 之后才启动。
        /// </summary>
        public Frm()
        {
            InitializeComponent();

            // 界面刷新定时器：500ms 一次，负责时间显示、状态灯、息屏与注销判断
            this.updataTimer.Interval = 500;
            this.updataTimer.Tick += updata_Tick;
            this.updataTimer.Start();

            this.Load += Frm_Load;                // 窗体加载：读配置、起采集线程、开摄像头
            this.FormClosing += Frm_FormClosing;  // 窗体关闭：释放摄像头与采集线程

            // ---------- 构造阶段做一次试连接 + 试读，用来验证通信参数是否可用 ----------
            siemens = new S7NetLib();
            siemens.IPAddress = "192.168.10.111";  // 调试用地址，实际运行以 Sysinfo.ini 配置为准
            siemens.CpuType = CpuType.S71500;      // CPU 型号：S7-1500
            siemens.Rack = 0;                      // 机架号（S7-1500 一般为 0）
            siemens.Slot = 0;                      // 插槽号（S7-1500 一般为 0 或 1）
            var result = siemens.Connect();
            if (result.IsSuccess)
            {
                // 下面三行是调试时留下的示例：分别演示"读单个变量""读字节数组"两种方式
                //var data = siemens.ReadVarable( "DB1.DBD4");
                //if (data.IsSuccess) { MessageBox.Show(Convert.ToUInt32(data.Content).ConvertToFloat().ToString()); }
                //var data = siemens.ReadByteArry(DataType.DataBlock, 1, 0, 20);
                //if (data.IsSuccess) { MessageBox.Show(BitConverter.ToString(data.Content)); }

                // 按"类"的方式读 DB1（从第 0 字节开始），由库按属性反射自动解析各个字段
                var data = siemens.ReadClass<plcDtata>(1, 0);
                if (data.IsSuccess)
                {
                    // 试读成功则先填两个值，让界面在正式采集启动前不是空白
                    this.lbl_tempIn1.Text = data.Content.TempIn1.ToString("f2");
                    this.Pump_In1.IsRun = data.Content.InPump1State;
                }
            }


        }

        /// <summary>
        /// 界面刷新定时器回调（每 500ms 触发一次）。
        /// 只做"轻量"的事：刷新时间文本、刷新 PLC 连接指示灯、
        /// 累计无操作次数到阈值就锁屏、登录超时就自动注销。
        /// 注意：这里不读 PLC，读 PLC 在后台线程 PlcCommunication() 里做，避免卡界面。
        /// </summary>
        private void updata_Tick(object sender, EventArgs e)
        {
            // 系统时间，格式如 "2026-11-20 11:51:23 星期五"
            this.lbl_time.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + new CultureInfo("zh-CN").DateTimeFormat.GetDayName(DateTime.Now.DayOfWeek);

            // PLC 通信状态指示灯：绿=已连接，红/灭=断开
            this.led_plcState.State = dataServer.isConnceted;

            // ---------- 无操作息屏（锁屏）策略 ----------
            // Sysinfo.ScreenTime 单位是秒，配置为 0 表示关闭该功能
            if (Sysinfo.ScreenTime > 0)
            {
                // 每次 Tick 计数 +1；一旦检测到鼠标/键盘操作，MessageFilter 会把计数清零
                Program.TickCount++;

                // 需要累计的次数 = 息屏秒数 × (1000 / 定时器间隔)，例如 60 秒 / 0.5 秒 = 120 次
                if (Sysinfo.ScreenTime * 1000 / this.updataTimer.Interval == Program.TickCount)
                {
                    LockWorkStation();   // 调用 Win32 API 锁定工作站
                }
            }

            // ---------- 登录超时自动注销 ----------
            if (Sysinfo.LogoffTime > 0)
            {
                if (Program.CurrentUser != null)
                {
                    TimeSpan timeSpan = DateTime.Now - this.LoginTime;   // 已登录时长
                    if (timeSpan.TotalSeconds > Sysinfo.LogoffTime)
                    {
                        Program.CurrentUser = null;              // 清空当前用户，操作权限随之失效
                        this.btn_UserLogin.Text = "用户登入";     // 按钮文字恢复成"用户登入"
                        this.lbl_user.Text = "未登入";
                    }
                }
            }
        }

        /// <summary>
        /// 窗体关闭时释放资源：先关摄像头（否则设备被占用，下次启动打不开），
        /// 再取消采集线程的令牌，让 PlcCommunication() 里的 while 循环退出。
        /// </summary>
        private void Frm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (new FrmMsgWithAck("是否确定要退出系统？ ", "退出系统").ShowDialog() == DialogResult.OK)
            {
                cameraHelper?.StopCamera();
                updataTimer.Stop();
                cts?.Cancel();
            }
            else
            {
                e.Cancel = true;
            }
        }

        /// <summary>
        /// 窗体加载：初始化顺序很关键——
        /// 1）先按屏幕大小缩放窗口，保证界面不被裁掉；
        /// 2）读 Sysinfo.ini，失败就直接弹框并退出，因为后面全都依赖配置；
        /// 3）按需安装消息筛选器（用于统计"是否有操作"）；
        /// 4）启动后台采集线程；
        /// 5）启动摄像头预览。
        /// </summary>
        private void Frm_Load(object sender, EventArgs e)
        {
            FitToWorkingArea();   // 小屏/高缩放时等比缩小窗口

            // 启动流程里已经登录过（Program.Main 先弹了 FrmLogin），这里把用户名显示到顶部
            if (Program.CurrentUser != null)
            {
                this.lbl_user.Text = Program.CurrentUser.LoginName;
                this.btn_UserLogin.Text = Program.CurrentUser.LoginName;
                this.LoginTime = DateTime.Now;   // 自动注销的计时起点从进入主界面开始算
            }

            // 从程序目录下的 Sysinfo.ini 读取通信参数与系统参数
            this.Sysinfo = infoService.GetSysinfoFromPath(sysInfoPath);
            if (this.Sysinfo == null)
            {
                // 配置读不出来就没法连 PLC，直接提示后返回，不再往下初始化
                new FrmMsgNoAck("系统参数加载失败", "系统配置").ShowDialog();
                return;
            }

            // 只有开启了"息屏"功能才需要装消息筛选器（它是用来检测有没有人操作的）
            if (Sysinfo.ScreenTime > 0)
            {
                this.Messagefilter = new MessageFilter();
                Application.AddMessageFilter(Messagefilter);
            }

            // 采集线程：用 CancellationTokenSource 控制生命周期，关窗时 Cancel
            cts = new CancellationTokenSource();
            Task.Run(new Action(() =>
            {
                PlcCommunication();   // 后台线程里死循环读 PLC，内部用 Invoke 回主线程刷界面
            }));

            // 摄像头：Sysinfo.CameraTime 存的是设备序号（下拉框索引），vsp_Panel 是显示容器
            this.cameraHelper = new CameraHelper(Sysinfo.CameraTime, this.vsp_Panel);
            this.cameraHelper.StartCamera();
        }
        /// <summary>
        /// 屏幕分辨率或系统缩放（125%、150%）比设计尺寸小时，整体等比缩小窗口，
        /// 并把窗口放到工作区内，保证底部仪表、摄像头画面和右侧面板都不会被屏幕边缘裁掉。
        /// </summary>
        private void FitToWorkingArea()
        {
            Rectangle area = Screen.PrimaryScreen.WorkingArea;

            if (this.Width > area.Width || this.Height > area.Height)
            {
                float ratio = Math.Min((float)area.Width / this.Width, (float)area.Height / this.Height);
                if (ratio > 0f && ratio < 1f)
                {
                    this.Scale(new SizeF(ratio, ratio));   // 按比例缩放窗体及全部子控件
                }
            }

            // 居中并保证整个窗口落在工作区内（高 DPI 下 CenterScreen 可能算出屏幕外的位置）
            this.Location = new System.Drawing.Point(
                area.Left + Math.Max(0, (area.Width - this.Width) / 2),
                area.Top + Math.Max(0, (area.Height - this.Height) / 2));
        }

        /// <summary>
        /// PLC 数据采集主循环（在后台线程中运行，不能直接操作控件）。
        /// 逻辑是一个"两态状态机"：
        ///   · 已连接：每 300ms 读一次数据块 → 刷新界面 → 每跨过一个整秒写一条历史记录；
        ///             连续失败达到 AllowErrorTimes 次就判定掉线，把 isConnceted 置 false；
        ///   · 未连接：先等 3 秒（首次启动不等）再断开、重连，重连结果写回 isConnceted。
        /// 退出条件：窗体关闭时 cts.Cancel()，while 检测到取消就结束线程。
        /// </summary>
        private void PlcCommunication()
        {
            while (!cts.IsCancellationRequested)
            {
                if (dataServer.isConnceted)
                {
                    // 批量读取 DB1 前 44 个字节并解析成 plcData 对象
                    var data = dataServer.ReadPLCData();
                    if (data.IsSuccess)
                    {
                        dataServer.ErrorTimes = 0;          // 读成功就清零错误计数
                        this.UpdataUidata(data.Content);    // 刷新界面（内部会切回主线程）

                        // 判断是否"跨过"了整秒：秒数有变化才说明进入了新的一秒，-59 是"59 秒 → 0 秒"的跨分钟情况。
                        // 注意原来是 timeSpan == 0（同一秒）就写，采样周期 300ms 会在同一秒里连写 3~4 条，
                        // 而 insertTime 是主键，重复时间直接抛 UNIQUE 约束异常，把采集线程打死。
                        DateTime now = DateTime.Now;   // 取一次时间给判断和入库共用，避免跨秒瞬间两者不一致
                        int timeSpan = now.Second - LastTime.Second;
                        if (timeSpan != 0)
                        {
                            // 每个整秒只写一条历史记录
                            historyDataService.AddHistoryData(new HistoryData()
                            {
                                insertTime = now,
                                PressureIn = data.Content.PressureIn.ToString("f2"),          // 进口压力 bar
                                PressureOut = data.Content.PressureOut.ToString("f2"),        // 出口压力 bar
                                TempIn1 = data.Content.TempIn1.ToString("f2"),                // 进口温度1 ℃
                                TempIn2 = data.Content.TempIn2.ToString("f2"),                // 进口温度2 ℃
                                TempOut = data.Content.TempOut.ToString("f2"),                // 出口温度 ℃
                                PressureTank1 = data.Content.PressureTank1.ToString("f2"),    // 1#水箱压力
                                PressureTank2 = data.Content.PressureTank2.ToString("f2"),    // 2#水箱压力
                                pressureTankout = data.Content.PressureTankOut.ToString("f2"),// 水箱出口压力
                            });
                        }
                        LastTime = now;   // 记录本次成功读取的时间，供上面的跨秒判断使用
                    }
                  
                    else
                    {
                        // 读失败：累加错误次数，达到允许上限就当作掉线，跳到下面的重连分支
                        dataServer.ErrorTimes++;
                        if (dataServer.ErrorTimes >= dataServer.AllowErrorTimes) { dataServer.isConnceted = false; }

                    }
                    Thread.Sleep(300);   // 采样周期约 300ms（≈3 次/秒）
                }
                else
                {
                    // ---------- 断线重连分支 ----------
                    if (!dataServer.isFirstScan)
                    {
                        // 不是第一次扫描：说明是"掉线"，先等 3 秒再断开旧连接，避免频繁重试打爆 PLC
                        Thread.Sleep(3000); dataServer.DisConnect();
                    }
                    else
                    {
                        // 首次进入：说明程序刚启动还没连过，"未连接"是正常状态，直接去连
                        dataServer.isFirstScan = false;
                    }
                    var result = dataServer.Connect(Sysinfo);   // 用 Sysinfo 里的 IP/机架/插槽重新连接
                    dataServer.isConnceted = result.IsSuccess;
                }



            }
        }

        /// <summary>
        /// 把一次 PLC 采集结果刷新到界面上。
        /// 该方法是跨线程的：采集线程调用时 InvokeRequired 为 true，会用 Invoke 切回 UI 线程再调自己一遍，
        /// 所以下面的控件赋值语句一定运行在 UI 线程上，不会抛"跨线程访问控件"异常。
        /// </summary>
        /// <param name="plcData">已解析好的实时数据对象</param>
        private void UpdataUidata(plcData plcData)
        {
            if (this.InvokeRequired)
            {
                try
                {
                    // 封送到 UI 线程执行（同步调用，保证顺序）
                    this.Invoke(new Action<plcData>(UpdataUidata), plcData);
                }
                catch (Exception)
                {
                    // 窗体已经关闭时 Invoke 会抛异常，这里直接吞掉返回，属于正常情况
                    return;
                }

            }
            else
            {
                // 首次扫描：把 PLC 里泵的真实状态同步到两个开关上，
                // 否则界面默认"关"，会和现场实际状态不一致。只在第一次做，避免每次刷新都覆盖用户操作。
                if (FirstScan)
                {
                    this.toggle_pump1.Checked = plcData.InPump1State;
                    this.toggle_pump2.Checked = plcData.InPump2State;
                    FirstScan = false;
                }

                // ---- 进出口压力（文本 + 圆形压力表指针）----
                this.lbl_pressureIn.Text = plcData.PressureIn.ToString("f2") + "bar";
                this.lbl_pressureOut.Text = plcData.PressureOut.ToString("f2") + "bar";
                this.Meter_pressureIn.Value = plcData.PressureIn;
                this.Meter_pressureOut.Value = plcData.PressureOut;

                // ---- 底部 6 个数字仪表（温度 3 个 + 水箱压力 3 个）----
                this.ms_tempIn.ParamValue = plcData.TempIn1;
                this.ms_tempIn2.ParamValue = plcData.TempIn2;
                this.ms_tempOut.ParamValue = plcData.TempOut;
                this.ms_pressureTank1.ParamValue = plcData.PressureTank1;
                this.ms_pressureTank2.ParamValue = plcData.PressureTank2;
                this.ms_pressureTankOut.ParamValue = plcData.PressureTankOut;

                // ---- 系统状态指示灯 ----
                this.led_runState.State = plcData.SysRunState;            // 运行灯：直接取 PLC 状态
                this.led_sysAlarmState.State = !plcData.SysAlarmState;    // 报警灯：PLC 给的是"报警=1"，灯要"正常=亮"，故取反

                // ---- 工艺图上的文字标签 ----
                this.lbl_pressureTank1.Text = plcData.PressureTank1.ToString("f2");
                this.lbl_pressureTank2.Text = plcData.PressureTank2.ToString("f2");
                this.lbl_LeverTank1.Text = plcData.LevelTank1.ToString("f2");   // 1#水箱液位
                this.lbl_LeverTank2.Text = plcData.LevelTank2.ToString("f2");   // 2#水箱液位
                this.lbl_pressureTankOut.Text = plcData.PressureTankOut.ToString("f2");

                this.lbl_tempIn1.Text = plcData.TempIn1.ToString("f2");
                this.lbl_tempIn2.Text = plcData.TempIn2.ToString("f2");
                this.lbl_tempOut.Text = plcData.TempOut.ToString("f2");

                // ---- 工艺图上的泵与阀门图元状态（只读显示，不反向下发）----
                this.Pump_In1.IsRun = plcData.InPump1State;
                this.Pump_In2.IsRun = plcData.InPump2State;

                this.valve_In.State = plcData.ValveInState;
                this.valve_Out.State = plcData.ValveOutState;

                this.motor_Pump1.PumpState = plcData.CirclePump1State ? PumpState.运行 : PumpState.停止;
                this.motor_Pump2.PumpState = plcData.CirclePump2State ? PumpState.运行 : PumpState.停止;

                // ---- 液位柱状图：PLC 给的是 0~2m 的实际液位，控件需要 0~100 的百分比，故 /2*100 ----
                this.wave_tank1.Value = Convert.ToInt32((plcData.LevelTank1 / 2.0f) * 100.0f);
                this.wave_tank2.Value = Convert.ToInt32((plcData.LevelTank2 / 2.0f) * 100.0f);

                this.lbl_pressureTankOut.Text = plcData.PressureTankOut.ToString("f2");

                // ---- 循环泵按钮文字：按钮文字反映"下一步能做什么"，运行中显示"停止"，停止时显示"运行" ----
                this.btn_pump1.Text = plcData.CirclePump1State ? "停止" : "运行";
                this.btn_pump2.Text = plcData.CirclePump2State ? "停止" : "运行";
            }
        }

        /// <summary>
        /// 试连接阶段用的 S7 通信对象（独立于 dataServer 的连接，只用于构造时验证参数）
        /// </summary>
        private S7NetLib siemens = null;

        /// <summary>
        /// 按"类"方式读取 PLC 数据块时用的映射模型（配合 S7NetLib.ReadClass&lt;T&gt; 使用）。
        /// 库会按属性的声明顺序和类型自动计算每个字段在 DB 块里的偏移，因此这里的顺序必须和
        /// PLC 侧 DB1 的结构严格一致，不能随意调换。
        /// 字段分三段：状态位（泵/阀/系统）→ 模拟量（压力/温度/液位）→ 预留区 → 控制位。
        /// </summary>
        #region plc状态
        public class plcDtata
        {
            // ===== 第一段：设备运行状态（只读，PLC → 界面）=====
            /// <summary>1# 进水泵运行状态</summary>
            public bool InPump1State { get; set; }
            /// <summary>2# 进水泵运行状态</summary>
            public bool InPump2State { get; set; }
            /// <summary>1# 循环泵运行状态</summary>
            public bool CirclePump1State { get; set; }
            /// <summary>2# 循环泵运行状态</summary>
            public bool CirclePump2State { get; set; }
            /// <summary>进水阀开关状态（true=开）</summary>
            public bool ValveInState { get; set; }
            /// <summary>出水阀开关状态（true=开）</summary>
            public bool ValveOutState { get; set; }
            /// <summary>系统运行状态（true=运行中）</summary>
            public bool SysRunState { get; set; }
            /// <summary>系统报警状态（true=有报警）</summary>
            public bool SysAlarmState { get; set; }
            /// <summary>预留状态字节（占位用，保证后续字段偏移对齐）</summary>
            public byte[] SpareState { get; set; } = new byte[2];

            // ===== 第二段：模拟量（PLC 的 REAL，4 字节浮点）=====
            /// <summary>进口压力（bar）</summary>
            public float PressureIn { get; set; }
            /// <summary>出口压力（bar）</summary>
            public float PressureOut { get; set; }
            /// <summary>进口温度 1（℃）</summary>
            public float TempIn1 { get; set; }
            /// <summary>进口温度 2（℃）</summary>
            public float TempIn2 { get; set; }
            /// <summary>出口温度（℃）</summary>
            public float TempOut { get; set; }
            /// <summary>1# 水箱压力（bar）</summary>
            public float PressureTank1 { get; set; }
            /// <summary>2# 水箱压力（bar）</summary>
            public float PressureTank2 { get; set; }
            /// <summary>1# 水箱液位（m）</summary>
            public float LevelTank1 { get; set; }
            /// <summary>2# 水箱液位（m）</summary>
            public float LevelTank2 { get; set; }
            /// <summary>水箱出口压力（bar）</summary>
            public float PressureTankOut { get; set; }

            /// <summary>预留变量区（56 字节占位，给后期扩展留空间）</summary>
            public byte[] SpareVariable { get; set; } = new byte[56];

            // ===== 第三段：控制位（界面 → PLC，按"点动"方式写入：置 1 后延时再置 0）=====
            /// <summary>1# 进水泵启动指令</summary>
            public bool InPump1Start { get; set; }
            /// <summary>1# 进水泵停止指令</summary>
            public bool InPump1Stop { get; set; }
            /// <summary>2# 进水泵启动指令</summary>
            public bool InPump2Start { get; set; }
            /// <summary>2# 进水泵停止指令</summary>
            public bool InPump2Stop { get; set; }
            /// <summary>1# 循环泵启动指令</summary>
            public bool CirclePump1Start { get; set; }
            /// <summary>1# 循环泵停止指令</summary>
            public bool CirclePump1Stop { get; set; }
            /// <summary>2# 循环泵启动指令</summary>
            public bool CirclePump2Start { get; set; }
            /// <summary>2# 循环泵停止指令</summary>
            public bool CirclePump2Stop { get; set; }
            /// <summary>进水阀打开指令</summary>
            public bool ValveInOpen { get; set; }
            /// <summary>进水阀关闭指令</summary>
            public bool ValveInClose { get; set; }
            /// <summary>出水阀打开指令</summary>
            public bool ValveOutOpen { get; set; }
            /// <summary>出水阀关闭指令</summary>
            public bool ValveOutClose { get; set; }

        }
        #endregion

        // ==================== 成员字段说明 ====================
        /// <summary>配置文件名：程序运行目录下的 Sysinfo.ini</summary>
        private string sysInfoPath = Application.StartupPath + "\\Sysinfo.ini";
        /// <summary>系统参数读写服务（负责把 Sysinfo 对象和 ini 文件互相转换）</summary>
        private SysInfoService infoService = new SysInfoService();
        /// <summary>当前生效的系统配置（通信参数 + 息屏/注销/摄像头等）</summary>
        private Sysinfo Sysinfo = new Sysinfo();
        /// <summary>是否首次刷新界面：用于把 PLC 的泵状态同步到开关上，只做一次</summary>
        private bool FirstScan = true;
        /// <summary>消息筛选器：拦截鼠标/键盘消息，用于"无操作计时"</summary>
        private MessageFilter Messagefilter;
        /// <summary>本次登录的时间点，用于判断是否超过自动注销时长</summary>
        private DateTime LoginTime = DateTime.Now;


        /// <summary>
        /// 后台采集线程的取消标志（关窗体时 Cancel，让 PlcCommunication 的循环退出）
        /// </summary>
        private CancellationTokenSource cts;
        /// <summary>PLC 数据服务：连接、读数据块、下发控制指令都在这里</summary>
        private plcDataServer dataServer = new plcDataServer();
        /// <summary>界面刷新定时器（500ms），见 updata_Tick</summary>
        private Timer updataTimer = new Timer();
        /// <summary>摄像头帮助类：打开/关闭 USB 摄像头并在 vsp_Panel 上预览</summary>
        private CameraHelper cameraHelper = null;
        /// <summary>历史数据服务：负责向 SQLite 的 HistoryData 表插数据</summary>
        private HistoryDataService historyDataService = new HistoryDataService();
        /// <summary>上一次成功采集的时间，用于判断是否跨秒（决定是否写历史记录）</summary>
        private DateTime LastTime = DateTime.Now;
        /// <summary>
        /// "参数设置"按钮：打开参数设置窗体。
        /// 把配置服务、配置文件路径、当前配置对象一起传进去，实现"改完立即生效"，不必重启程序。
        /// </summary>
        private void btn_ParamSet_Click(object sender, EventArgs e)
        {
            new FrmParamSet(this.infoService, this.sysInfoPath, this.Sysinfo).ShowDialog();
        }

        /// <summary>
        /// "退出系统"按钮：关闭主窗体。
        /// 真正的资源释放（摄像头、采集线程）在 Frm_FormClosing 里处理。
        /// </summary>
        private void btn_Eixt_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// "系统复位"按钮：向 PLC 的 DB1.DBX101.4 写一个脉冲，让 PLC 侧复位故障/报警。
        /// </summary>
        private void btn_sysReset_Click(object sender, EventArgs e)
        {
            dataServer.SysReset();
        }

        /// <summary>
        /// 1# 循环泵按钮（同一个按钮兼具启动/停止两种作用）。
        /// 按钮文字是"运行"表示泵当前停着，点击就下发启动；是"停止"则下发停止。
        /// </summary>
        private void btn_pump1_Click(object sender, EventArgs e)
        {
            // 按钮当前显示"运行"说明泵是停止状态，点击后下发启动指令；显示"停止"则下发停止指令
            bool start = this.btn_pump1.Text == "运行" || this.btn_pump1.Text == "启动";
            if (!dataServer.CirclePump1Control(start))
            {
                new FrmMsgNoAck("1#循环泵控制指令下发失败，请检查PLC连接", "设备控制").ShowDialog();
            }
        }

        /// <summary>
        /// 2# 循环泵按钮，逻辑同 1# 循环泵。
        /// </summary>
        private void btn_pump2_Click(object sender, EventArgs e)
        {
            bool start = this.btn_pump2.Text == "运行" || this.btn_pump2.Text == "启动";
            if (!dataServer.CirclePump2Control(start))
            {
                new FrmMsgNoAck("2#循环泵控制指令下发失败，请检查PLC连接", "设备控制").ShowDialog();
            }
        }

        /// <summary>
        /// 1# 进水泵开关（Toggle 控件）。切换后立即下发指令，
        /// 下发失败就把开关拨回原位，保证界面显示与 PLC 实际状态一致。
        /// </summary>
        private void toggle_pump1_CheckedChanged(object sender, EventArgs e)
        {
            bool target = this.toggle_pump1.Checked;
            if (!dataServer.InPump1Control(target))
            {
                // 下发失败则把开关状态还原：先摘掉事件，改完再挂回去，否则会递归触发再次下发
                this.toggle_pump1.CheckedChanged -= toggle_pump1_CheckedChanged;
                this.toggle_pump1.Checked = !target;
                this.toggle_pump1.CheckedChanged += toggle_pump1_CheckedChanged;
                new FrmMsgNoAck("1#进水泵控制指令下发失败，请检查PLC连接", "设备控制").ShowDialog();
            }
        }

        /// <summary>
        /// 2# 进水泵开关，逻辑同 1# 进水泵。
        /// 注意：这里必须用 toggle_pump2 自身的状态，不能误用 toggle_pump1。
        /// </summary>
        private void toggle_pump2_CheckedChanged(object sender, EventArgs e)
        {
            bool target = this.toggle_pump2.Checked;
            if (!dataServer.InPump2Control(target))
            {
                // 下发失败则把开关状态还原，避免界面与PLC状态不一致
                this.toggle_pump2.CheckedChanged -= toggle_pump2_CheckedChanged;
                this.toggle_pump2.Checked = !target;
                this.toggle_pump2.CheckedChanged += toggle_pump2_CheckedChanged;
                new FrmMsgNoAck("2#进水泵控制指令下发失败，请检查PLC连接", "设备控制").ShowDialog();
            }
        }

        /// <summary>
        /// 工艺图上的阀门图元双击事件（进水阀、出水阀共用这一个处理器）。
        /// 双击后弹确认框，确认才真正下发开/关指令。
        /// </summary>
        private void CommonValve_DoubleClick(object sender, EventArgs e)
        {
            // sender 是被双击的控件本身，转成 xbdValve 后才能拿到阀门名和当前状态
            if (sender is xbdValve valve)
            {
                FrmValveControl frmValveControl = new FrmValveControl(valve.ValveName, valve.State, this.dataServer);
                frmValveControl.ShowDialog();
            }
        }
        #region 系统锁屏

        /// <summary>
        /// Win32 API：锁定当前 Windows 工作站（等同于 Win+L）。
        /// 无操作超过"息屏时间"后由 updata_Tick 调用。
        /// </summary>
        [DllImport("user32")]
        public static extern bool LockWorkStation();



        #endregion

        /// <summary>
        /// "用户登入"按钮：弹出登录窗体。
        /// 登录成功（DialogResult.OK）后把当前用户名显示到顶部，同时刷新登录时间起点。
        /// </summary>
        private void btn_UserLogin_Click(object sender, EventArgs e)
        {

            if (this.btn_UserLogin.Text == "用户登入")
            {
                DialogResult dialogResult = new FrmLogin().ShowDialog();
                // 登录成功：刷新顶部用户名，并把"登录计时起点"重置为现在，
                // 否则超时自动注销会用本次启动的时间算，刚登录就可能立刻被判超时。
                if (dialogResult == DialogResult.OK)
                {
                    this.lbl_user.Text = Program.CurrentUser.LoginName;
                    this.LoginTime = DateTime.Now;
                    this.btn_UserLogin.Text = Program.CurrentUser.LoginName;
                }
            }
            else
            {

                //加个用户权限判断
                if (Program.CurrentUser != null && Program.CurrentUser.RoleName == RoleName.管理员)
                {
                    FrmUserManage frmUserManage = new FrmUserManage();
                    frmUserManage.ShowDialog();
                }
                else
                {
                    new FrmMsgNoAck("当前未登录或登录权限不足！ ", "权限管理").ShowDialog();
                }
            }
        }
        #region 消息筛选器 
        /// <summary>
        /// 全局消息筛选器（实现 IMessageFilter），用于"无操作息屏"的计时。
        /// 只要用户动鼠标或按键盘，就把 Program.TickCount 归零，定时器那边就会重新计数。
        /// </summary>
        public class MessageFilter : IMessageFilter
        {
            /// <summary>
            /// 在消息派发给目标窗口之前调用（返回 false 表示不拦截，继续正常派发）。
            /// </summary>
            public bool PreFilterMessage(ref Message m)
            {
                //如果检测到有鼠标或则键盘的消息，则使计数为0.....
                // 0x0200 鼠标移动、0x0201 左键按下、0x0204 右键按下、0x0207 中键按下
                if (m.Msg == 0x0200 || m.Msg == 0x0201 || m.Msg == 0x0204 || m.Msg == 0x0207)
                {
                    Program.TickCount = 0;
                }
                return false;
            }
        }
        #endregion

        /// <summary>
        /// "历史记录"按钮：打开历史数据查询窗体（按时间段查询实时记录）。
        /// </summary>
        private void btn_History_Click(object sender, EventArgs e)
        {
           new frmHistory().ShowDialog();
        }

        /// <summary>
        /// "数据报表"按钮。
        /// 当前实现是复用历史数据窗体（查询 + 导出 Excel + 打印都在那个界面里完成）。
        /// 若后续要做独立的报表页，把这里换成新的报表窗体即可。
        /// </summary>
        private void btn_Report_Click(object sender, EventArgs e)
        {
            // 数据报表：复用历史数据查询界面进行查询、导出与打印
          new FrmReport().ShowDialog();
        }

        private void lbl_user_Click(object sender, EventArgs e)
        {
            if (new FrmMsgWithAck("是否确认要注销登录?", "注销用户").ShowDialog() == DialogResult.OK)
            {
                Program.CurrentUser = null;
                this.btn_UserLogin.Text = "用户登录";
                this.lbl_user.Text = "未登录";
            }
        }
    }
}
