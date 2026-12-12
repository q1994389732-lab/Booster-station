namespace xbd.PressurizationSationPro
{
    /// <summary>
    /// Frm 的设计器部分（由 Visual Studio 自动生成，一般不要手改）。
    /// 界面分区说明：
    ///   · topPanle  —— 顶部工具条（窗体标题、参数设置、历史记录、数据报表、退出、时间显示）
    ///   · Mainpanel —— 主内容区，下面再切成 6 块：
    ///       panel1/panel2 —— 左右两个进口/出口压力表
    ///       panel3        —— 液位柱状图 + 水箱压力标签
    ///       panel4        —— 系统参数区
    ///       panel5        —— 系统状态区（三个指示灯 + PLC 连接状态）
    ///       panel6        —— 中间工艺流程图（泵、阀门、管路、电机）
    ///       底部           —— 6 个数字仪表（MeterShow）+ 摄像头预览（vsp_Panel）
    /// 布局注意：Mainpanel 不再用 Dock=Fill，而是固定 1280×683 并四边 Anchor，
    /// 这样即使屏幕比设计尺寸小，也能由 Frm.FitToWorkingArea() 整体等比缩放而不裁掉内容。
    /// </summary>
    partial class Frm
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm));
            this.Mainpanel = new System.Windows.Forms.Panel();
            this.toggle_pump2 = new xbd.ControlLib.xbdToggle();
            this.toggle_pump1 = new xbd.ControlLib.xbdToggle();
            this.btn_sysReset = new System.Windows.Forms.Button();
            this.btn_pump1 = new System.Windows.Forms.Button();
            this.btn_pump2 = new System.Windows.Forms.Button();
            this.btn_UserLogin = new System.Windows.Forms.Button();
            this.motor_Pump1 = new xbd.ControlLib.xbdMotor();
            this.motor_Pump2 = new xbd.ControlLib.xbdMotor();
            this.label29 = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.wave_tank2 = new xbd.ControlLib.xbdWave();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.wave_tank1 = new xbd.ControlLib.xbdWave();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label31 = new System.Windows.Forms.Label();
            this.label44 = new System.Windows.Forms.Label();
            this.label48 = new System.Windows.Forms.Label();
            this.label41 = new System.Windows.Forms.Label();
            this.label37 = new System.Windows.Forms.Label();
            this.lbl_tempOut = new System.Windows.Forms.Label();
            this.lbl_PreTankOut = new System.Windows.Forms.Label();
            this.lbl_tempIn2 = new System.Windows.Forms.Label();
            this.lbl_tempIn1 = new System.Windows.Forms.Label();
            this.label45 = new System.Windows.Forms.Label();
            this.label50 = new System.Windows.Forms.Label();
            this.label49 = new System.Windows.Forms.Label();
            this.label46 = new System.Windows.Forms.Label();
            this.label39 = new System.Windows.Forms.Label();
            this.label35 = new System.Windows.Forms.Label();
            this.label42 = new System.Windows.Forms.Label();
            this.label38 = new System.Windows.Forms.Label();
            this.label34 = new System.Windows.Forms.Label();
            this.label33 = new System.Windows.Forms.Label();
            this.label32 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.valve_Out = new xbd.ControlLib.xbdValve();
            this.valve_In = new xbd.ControlLib.xbdValve();
            this.label30 = new System.Windows.Forms.Label();
            this.Pump_In2 = new xbd.ControlLib.xbdPump();
            this.label26 = new System.Windows.Forms.Label();
            this.Pump_In1 = new xbd.ControlLib.xbdPump();
            this.xbdFlowControl3 = new xbd.ControlLib.xbdFlowControl();
            this.xbdFlowControl7 = new xbd.ControlLib.xbdFlowControl();
            this.xbdFlowControl5 = new xbd.ControlLib.xbdFlowControl();
            this.xbdFlowControl4 = new xbd.ControlLib.xbdFlowControl();
            this.xbdFlowControl11 = new xbd.ControlLib.xbdFlowControl();
            this.xbdFlowControl2 = new xbd.ControlLib.xbdFlowControl();
            this.xbdFlowControl9 = new xbd.ControlLib.xbdFlowControl();
            this.xbdFlowControl8 = new xbd.ControlLib.xbdFlowControl();
            this.xbdFlowControl6 = new xbd.ControlLib.xbdFlowControl();
            this.xbdFlowControl10 = new xbd.ControlLib.xbdFlowControl();
            this.xbdFlowControl1 = new xbd.ControlLib.xbdFlowControl();
            this.panel6 = new System.Windows.Forms.Panel();
            this.vsp_Panel = new AForge.Controls.VideoSourcePlayer();
            this.panel5 = new System.Windows.Forms.Panel();
            this.label25 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lbl_pressureTankOut = new System.Windows.Forms.Label();
            this.lbl_LeverTank2 = new System.Windows.Forms.Label();
            this.lbl_pressureTank2 = new System.Windows.Forms.Label();
            this.lbl_LeverTank1 = new System.Windows.Forms.Label();
            this.lbl_pressureTank1 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.led_sysAlarmState = new xbd.ControlLib.xbdState();
            this.led_runState = new xbd.ControlLib.xbdState();
            this.led_plcState = new xbd.ControlLib.xbdState();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.ms_pressureTankOut = new xbd.PressurizationSationPro.MeterShow();
            this.ms_tempOut = new xbd.PressurizationSationPro.MeterShow();
            this.ms_pressureTank2 = new xbd.PressurizationSationPro.MeterShow();
            this.ms_pressureTank1 = new xbd.PressurizationSationPro.MeterShow();
            this.ms_tempIn2 = new xbd.PressurizationSationPro.MeterShow();
            this.ms_tempIn = new xbd.PressurizationSationPro.MeterShow();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lbl_pressureOut = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.Meter_pressureOut = new xbd.ControlLib.xbdAnalogMeter();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbl_pressureIn = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.Meter_pressureIn = new xbd.ControlLib.xbdAnalogMeter();
            this.topPanle = new System.Windows.Forms.Panel();
            this.lbl_user = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lbl_time = new System.Windows.Forms.Label();
            this.btn_Eixt = new System.Windows.Forms.Button();
            this.Frm_Report = new System.Windows.Forms.Button();
            this.btn_History = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_ParamSet = new System.Windows.Forms.Button();
            this.Mainpanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel6.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.topPanle.SuspendLayout();
            this.SuspendLayout();
            // 
            // Mainpanel
            // 
            this.Mainpanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Mainpanel.Controls.Add(this.toggle_pump2);
            this.Mainpanel.Controls.Add(this.toggle_pump1);
            this.Mainpanel.Controls.Add(this.btn_sysReset);
            this.Mainpanel.Controls.Add(this.btn_pump1);
            this.Mainpanel.Controls.Add(this.btn_pump2);
            this.Mainpanel.Controls.Add(this.btn_UserLogin);
            this.Mainpanel.Controls.Add(this.motor_Pump1);
            this.Mainpanel.Controls.Add(this.motor_Pump2);
            this.Mainpanel.Controls.Add(this.label29);
            this.Mainpanel.Controls.Add(this.label28);
            this.Mainpanel.Controls.Add(this.wave_tank2);
            this.Mainpanel.Controls.Add(this.pictureBox2);
            this.Mainpanel.Controls.Add(this.wave_tank1);
            this.Mainpanel.Controls.Add(this.pictureBox3);
            this.Mainpanel.Controls.Add(this.pictureBox1);
            this.Mainpanel.Controls.Add(this.label31);
            this.Mainpanel.Controls.Add(this.label44);
            this.Mainpanel.Controls.Add(this.label48);
            this.Mainpanel.Controls.Add(this.label41);
            this.Mainpanel.Controls.Add(this.label37);
            this.Mainpanel.Controls.Add(this.lbl_tempOut);
            this.Mainpanel.Controls.Add(this.lbl_PreTankOut);
            this.Mainpanel.Controls.Add(this.lbl_tempIn2);
            this.Mainpanel.Controls.Add(this.lbl_tempIn1);
            this.Mainpanel.Controls.Add(this.label45);
            this.Mainpanel.Controls.Add(this.label50);
            this.Mainpanel.Controls.Add(this.label49);
            this.Mainpanel.Controls.Add(this.label46);
            this.Mainpanel.Controls.Add(this.label39);
            this.Mainpanel.Controls.Add(this.label35);
            this.Mainpanel.Controls.Add(this.label42);
            this.Mainpanel.Controls.Add(this.label38);
            this.Mainpanel.Controls.Add(this.label34);
            this.Mainpanel.Controls.Add(this.label33);
            this.Mainpanel.Controls.Add(this.label32);
            this.Mainpanel.Controls.Add(this.label27);
            this.Mainpanel.Controls.Add(this.valve_Out);
            this.Mainpanel.Controls.Add(this.valve_In);
            this.Mainpanel.Controls.Add(this.label30);
            this.Mainpanel.Controls.Add(this.Pump_In2);
            this.Mainpanel.Controls.Add(this.label26);
            this.Mainpanel.Controls.Add(this.Pump_In1);
            this.Mainpanel.Controls.Add(this.xbdFlowControl3);
            this.Mainpanel.Controls.Add(this.xbdFlowControl7);
            this.Mainpanel.Controls.Add(this.xbdFlowControl5);
            this.Mainpanel.Controls.Add(this.xbdFlowControl4);
            this.Mainpanel.Controls.Add(this.xbdFlowControl11);
            this.Mainpanel.Controls.Add(this.xbdFlowControl2);
            this.Mainpanel.Controls.Add(this.xbdFlowControl9);
            this.Mainpanel.Controls.Add(this.xbdFlowControl8);
            this.Mainpanel.Controls.Add(this.xbdFlowControl6);
            this.Mainpanel.Controls.Add(this.xbdFlowControl10);
            this.Mainpanel.Controls.Add(this.xbdFlowControl1);
            this.Mainpanel.Controls.Add(this.panel6);
            this.Mainpanel.Controls.Add(this.panel5);
            this.Mainpanel.Controls.Add(this.panel4);
            this.Mainpanel.Controls.Add(this.panel3);
            this.Mainpanel.Controls.Add(this.panel2);
            this.Mainpanel.Controls.Add(this.panel1);
            this.Mainpanel.Location = new System.Drawing.Point(0, 77);
            this.Mainpanel.Name = "Mainpanel";
            this.Mainpanel.Size = new System.Drawing.Size(1280, 683);
            this.Mainpanel.TabIndex = 1;
            // 
            // toggle_pump2
            // 
            this.toggle_pump2.Checked = false;
            this.toggle_pump2.FalseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.toggle_pump2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.toggle_pump2.Location = new System.Drawing.Point(375, 286);
            this.toggle_pump2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.toggle_pump2.Name = "toggle_pump2";
            this.toggle_pump2.Size = new System.Drawing.Size(77, 33);
            this.toggle_pump2.SwitchType = xbd.ControlLib.SwitchType.Quadrilateral;
            this.toggle_pump2.TabIndex = 13;
            this.toggle_pump2.Texts = null;
            this.toggle_pump2.TrueColor = System.Drawing.Color.LimeGreen;
            this.toggle_pump2.CheckedChanged += new System.EventHandler(this.toggle_pump2_CheckedChanged);
            // 
            // toggle_pump1
            // 
            this.toggle_pump1.Checked = false;
            this.toggle_pump1.FalseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.toggle_pump1.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.toggle_pump1.Location = new System.Drawing.Point(375, 107);
            this.toggle_pump1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.toggle_pump1.Name = "toggle_pump1";
            this.toggle_pump1.Size = new System.Drawing.Size(77, 33);
            this.toggle_pump1.SwitchType = xbd.ControlLib.SwitchType.Quadrilateral;
            this.toggle_pump1.TabIndex = 13;
            this.toggle_pump1.Texts = null;
            this.toggle_pump1.TrueColor = System.Drawing.Color.LimeGreen;
            this.toggle_pump1.CheckedChanged += new System.EventHandler(this.toggle_pump1_CheckedChanged);
            // 
            // btn_sysReset
            // 
            this.btn_sysReset.BackgroundImage = global::xbd.PressurizationSationPro.Properties.Resources.Border;
            this.btn_sysReset.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_sysReset.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_sysReset.FlatAppearance.BorderSize = 0;
            this.btn_sysReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_sysReset.ForeColor = System.Drawing.Color.White;
            this.btn_sysReset.Location = new System.Drawing.Point(943, 3);
            this.btn_sysReset.Name = "btn_sysReset";
            this.btn_sysReset.Size = new System.Drawing.Size(95, 29);
            this.btn_sysReset.TabIndex = 1;
            this.btn_sysReset.Text = "系统复位";
            this.btn_sysReset.UseVisualStyleBackColor = true;
            this.btn_sysReset.Click += new System.EventHandler(this.btn_sysReset_Click);
            // 
            // btn_pump1
            // 
            this.btn_pump1.BackgroundImage = global::xbd.PressurizationSationPro.Properties.Resources.Border;
            this.btn_pump1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_pump1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_pump1.FlatAppearance.BorderSize = 0;
            this.btn_pump1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_pump1.ForeColor = System.Drawing.Color.White;
            this.btn_pump1.Location = new System.Drawing.Point(513, 403);
            this.btn_pump1.Name = "btn_pump1";
            this.btn_pump1.Size = new System.Drawing.Size(95, 29);
            this.btn_pump1.TabIndex = 1;
            this.btn_pump1.Text = "启动";
            this.btn_pump1.UseVisualStyleBackColor = true;
            this.btn_pump1.Click += new System.EventHandler(this.btn_pump1_Click);
            // 
            // btn_pump2
            // 
            this.btn_pump2.BackgroundImage = global::xbd.PressurizationSationPro.Properties.Resources.Border;
            this.btn_pump2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_pump2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_pump2.FlatAppearance.BorderSize = 0;
            this.btn_pump2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_pump2.ForeColor = System.Drawing.Color.White;
            this.btn_pump2.Location = new System.Drawing.Point(667, 408);
            this.btn_pump2.Name = "btn_pump2";
            this.btn_pump2.Size = new System.Drawing.Size(95, 29);
            this.btn_pump2.TabIndex = 1;
            this.btn_pump2.Text = "启动";
            this.btn_pump2.UseVisualStyleBackColor = true;
            this.btn_pump2.Click += new System.EventHandler(this.btn_pump2_Click);
            // 
            // btn_UserLogin
            // 
            this.btn_UserLogin.BackgroundImage = global::xbd.PressurizationSationPro.Properties.Resources.Border;
            this.btn_UserLogin.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_UserLogin.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_UserLogin.FlatAppearance.BorderSize = 0;
            this.btn_UserLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_UserLogin.ForeColor = System.Drawing.Color.White;
            this.btn_UserLogin.Location = new System.Drawing.Point(842, 4);
            this.btn_UserLogin.Name = "btn_UserLogin";
            this.btn_UserLogin.Size = new System.Drawing.Size(95, 29);
            this.btn_UserLogin.TabIndex = 1;
            this.btn_UserLogin.Text = "用户登入";
            this.btn_UserLogin.UseVisualStyleBackColor = true;
            this.btn_UserLogin.Click += new System.EventHandler(this.btn_UserLogin_Click);
            // 
            // motor_Pump1
            // 
            this.motor_Pump1.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.motor_Pump1.Location = new System.Drawing.Point(446, 358);
            this.motor_Pump1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.motor_Pump1.Name = "motor_Pump1";
            this.motor_Pump1.PumpState = xbd.ControlLib.PumpState.停止;
            this.motor_Pump1.Size = new System.Drawing.Size(74, 113);
            this.motor_Pump1.TabIndex = 12;
            // 
            // motor_Pump2
            // 
            this.motor_Pump2.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.motor_Pump2.Location = new System.Drawing.Point(598, 359);
            this.motor_Pump2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.motor_Pump2.Name = "motor_Pump2";
            this.motor_Pump2.PumpState = xbd.ControlLib.PumpState.停止;
            this.motor_Pump2.Size = new System.Drawing.Size(74, 113);
            this.motor_Pump2.TabIndex = 12;
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.BackColor = System.Drawing.Color.Black;
            this.label29.ForeColor = System.Drawing.Color.White;
            this.label29.Location = new System.Drawing.Point(809, 125);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(68, 24);
            this.label29.TabIndex = 11;
            this.label29.Text = "2#水箱";
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.BackColor = System.Drawing.Color.Black;
            this.label28.ForeColor = System.Drawing.Color.White;
            this.label28.Location = new System.Drawing.Point(565, 124);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(68, 24);
            this.label28.TabIndex = 11;
            this.label28.Text = "1#水箱";
            // 
            // wave_tank2
            // 
            this.wave_tank2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(123)))), ((int)(((byte)(138)))), ((int)(((byte)(234)))));
            this.wave_tank2.ConerRadius = 10;
            this.wave_tank2.FillColor = System.Drawing.Color.Transparent;
            this.wave_tank2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.wave_tank2.ForeColor = System.Drawing.Color.White;
            this.wave_tank2.IsRadius = true;
            this.wave_tank2.IsRectangle = true;
            this.wave_tank2.IsShowRect = false;
            this.wave_tank2.Location = new System.Drawing.Point(981, 137);
            this.wave_tank2.MaxValue = 100;
            this.wave_tank2.Name = "wave_tank2";
            this.wave_tank2.RectColor = System.Drawing.Color.White;
            this.wave_tank2.RectWidth = 4;
            this.wave_tank2.Size = new System.Drawing.Size(56, 107);
            this.wave_tank2.TabIndex = 10;
            this.wave_tank2.Value = 0;
            this.wave_tank2.ValueColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::xbd.PressurizationSationPro.Properties.Resources.Tank;
            this.pictureBox2.Location = new System.Drawing.Point(808, 138);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(167, 107);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 9;
            this.pictureBox2.TabStop = false;
            // 
            // wave_tank1
            // 
            this.wave_tank1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(123)))), ((int)(((byte)(138)))), ((int)(((byte)(234)))));
            this.wave_tank1.ConerRadius = 10;
            this.wave_tank1.FillColor = System.Drawing.Color.Transparent;
            this.wave_tank1.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.wave_tank1.ForeColor = System.Drawing.Color.White;
            this.wave_tank1.IsRadius = true;
            this.wave_tank1.IsRectangle = true;
            this.wave_tank1.IsShowRect = false;
            this.wave_tank1.Location = new System.Drawing.Point(737, 136);
            this.wave_tank1.MaxValue = 100;
            this.wave_tank1.Name = "wave_tank1";
            this.wave_tank1.RectColor = System.Drawing.Color.White;
            this.wave_tank1.RectWidth = 4;
            this.wave_tank1.Size = new System.Drawing.Size(56, 107);
            this.wave_tank1.TabIndex = 10;
            this.wave_tank1.Value = 0;
            this.wave_tank1.ValueColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::xbd.PressurizationSationPro.Properties.Resources.Sensor;
            this.pictureBox3.Location = new System.Drawing.Point(873, 408);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(42, 48);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 9;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::xbd.PressurizationSationPro.Properties.Resources.Tank;
            this.pictureBox1.Location = new System.Drawing.Point(564, 137);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(167, 107);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.BackColor = System.Drawing.Color.Black;
            this.label31.ForeColor = System.Drawing.Color.White;
            this.label31.Location = new System.Drawing.Point(345, 379);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(64, 24);
            this.label31.TabIndex = 8;
            this.label31.Text = "出水阀";
            // 
            // label44
            // 
            this.label44.AutoSize = true;
            this.label44.BackColor = System.Drawing.Color.Black;
            this.label44.ForeColor = System.Drawing.Color.White;
            this.label44.Location = new System.Drawing.Point(328, 403);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(28, 24);
            this.label44.TabIndex = 8;
            this.label44.Text = "℃";
            // 
            // label48
            // 
            this.label48.AutoSize = true;
            this.label48.BackColor = System.Drawing.Color.Black;
            this.label48.ForeColor = System.Drawing.Color.White;
            this.label48.Location = new System.Drawing.Point(912, 368);
            this.label48.Name = "label48";
            this.label48.Size = new System.Drawing.Size(39, 24);
            this.label48.TabIndex = 8;
            this.label48.Text = "bar";
            // 
            // label41
            // 
            this.label41.AutoSize = true;
            this.label41.BackColor = System.Drawing.Color.Black;
            this.label41.ForeColor = System.Drawing.Color.White;
            this.label41.Location = new System.Drawing.Point(321, 299);
            this.label41.Name = "label41";
            this.label41.Size = new System.Drawing.Size(28, 24);
            this.label41.TabIndex = 8;
            this.label41.Text = "℃";
            // 
            // label37
            // 
            this.label37.AutoSize = true;
            this.label37.BackColor = System.Drawing.Color.Black;
            this.label37.ForeColor = System.Drawing.Color.White;
            this.label37.Location = new System.Drawing.Point(321, 138);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(28, 24);
            this.label37.TabIndex = 8;
            this.label37.Text = "℃";
            // 
            // lbl_tempOut
            // 
            this.lbl_tempOut.BackColor = System.Drawing.Color.Black;
            this.lbl_tempOut.Font = new System.Drawing.Font("DigifaceWide", 10.8F);
            this.lbl_tempOut.ForeColor = System.Drawing.Color.White;
            this.lbl_tempOut.Location = new System.Drawing.Point(256, 403);
            this.lbl_tempOut.Name = "lbl_tempOut";
            this.lbl_tempOut.Size = new System.Drawing.Size(70, 24);
            this.lbl_tempOut.TabIndex = 8;
            this.lbl_tempOut.Text = "00.00";
            // 
            // lbl_PreTankOut
            // 
            this.lbl_PreTankOut.BackColor = System.Drawing.Color.Black;
            this.lbl_PreTankOut.Font = new System.Drawing.Font("DigifaceWide", 10.8F);
            this.lbl_PreTankOut.ForeColor = System.Drawing.Color.White;
            this.lbl_PreTankOut.Location = new System.Drawing.Point(849, 368);
            this.lbl_PreTankOut.Name = "lbl_PreTankOut";
            this.lbl_PreTankOut.Size = new System.Drawing.Size(68, 24);
            this.lbl_PreTankOut.TabIndex = 8;
            this.lbl_PreTankOut.Text = "00.00";
            // 
            // lbl_tempIn2
            // 
            this.lbl_tempIn2.BackColor = System.Drawing.Color.Black;
            this.lbl_tempIn2.Font = new System.Drawing.Font("DigifaceWide", 10.8F);
            this.lbl_tempIn2.ForeColor = System.Drawing.Color.White;
            this.lbl_tempIn2.Location = new System.Drawing.Point(258, 299);
            this.lbl_tempIn2.Name = "lbl_tempIn2";
            this.lbl_tempIn2.Size = new System.Drawing.Size(68, 24);
            this.lbl_tempIn2.TabIndex = 8;
            this.lbl_tempIn2.Text = "00.00";
            // 
            // lbl_tempIn1
            // 
            this.lbl_tempIn1.BackColor = System.Drawing.Color.Black;
            this.lbl_tempIn1.Font = new System.Drawing.Font("DigifaceWide", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_tempIn1.ForeColor = System.Drawing.Color.White;
            this.lbl_tempIn1.Location = new System.Drawing.Point(258, 138);
            this.lbl_tempIn1.Name = "lbl_tempIn1";
            this.lbl_tempIn1.Size = new System.Drawing.Size(104, 24);
            this.lbl_tempIn1.TabIndex = 8;
            this.lbl_tempIn1.Text = "00.00";
            // 
            // label45
            // 
            this.label45.AutoSize = true;
            this.label45.BackColor = System.Drawing.Color.Black;
            this.label45.ForeColor = System.Drawing.Color.Lime;
            this.label45.Location = new System.Drawing.Point(251, 379);
            this.label45.Name = "label45";
            this.label45.Size = new System.Drawing.Size(82, 24);
            this.label45.TabIndex = 8;
            this.label45.Text = "出水温度";
            // 
            // label50
            // 
            this.label50.AutoSize = true;
            this.label50.BackColor = System.Drawing.Color.Black;
            this.label50.ForeColor = System.Drawing.Color.Lime;
            this.label50.Location = new System.Drawing.Point(967, 111);
            this.label50.Name = "label50";
            this.label50.Size = new System.Drawing.Size(82, 24);
            this.label50.TabIndex = 8;
            this.label50.Text = "水箱液位";
            // 
            // label49
            // 
            this.label49.AutoSize = true;
            this.label49.BackColor = System.Drawing.Color.Black;
            this.label49.ForeColor = System.Drawing.Color.Lime;
            this.label49.Location = new System.Drawing.Point(726, 107);
            this.label49.Name = "label49";
            this.label49.Size = new System.Drawing.Size(82, 24);
            this.label49.TabIndex = 8;
            this.label49.Text = "水箱液位";
            // 
            // label46
            // 
            this.label46.AutoSize = true;
            this.label46.BackColor = System.Drawing.Color.Black;
            this.label46.ForeColor = System.Drawing.Color.Lime;
            this.label46.Location = new System.Drawing.Point(857, 327);
            this.label46.Name = "label46";
            this.label46.Size = new System.Drawing.Size(82, 24);
            this.label46.TabIndex = 8;
            this.label46.Text = "出口压力";
            // 
            // label39
            // 
            this.label39.AutoSize = true;
            this.label39.BackColor = System.Drawing.Color.Black;
            this.label39.ForeColor = System.Drawing.Color.Lime;
            this.label39.Location = new System.Drawing.Point(257, 253);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(104, 24);
            this.label39.TabIndex = 8;
            this.label39.Text = "1#进水温度";
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.BackColor = System.Drawing.Color.Black;
            this.label35.ForeColor = System.Drawing.Color.Lime;
            this.label35.Location = new System.Drawing.Point(258, 87);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(104, 24);
            this.label35.TabIndex = 8;
            this.label35.Text = "1#进水温度";
            // 
            // label42
            // 
            this.label42.AutoSize = true;
            this.label42.BackColor = System.Drawing.Color.Black;
            this.label42.ForeColor = System.Drawing.Color.Lime;
            this.label42.Location = new System.Drawing.Point(256, 452);
            this.label42.Name = "label42";
            this.label42.Size = new System.Drawing.Size(82, 24);
            this.label42.TabIndex = 8;
            this.label42.Text = "总出水管";
            // 
            // label38
            // 
            this.label38.AutoSize = true;
            this.label38.BackColor = System.Drawing.Color.Black;
            this.label38.ForeColor = System.Drawing.Color.Lime;
            this.label38.Location = new System.Drawing.Point(257, 194);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(86, 24);
            this.label38.TabIndex = 8;
            this.label38.Text = "2#进水泵";
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.BackColor = System.Drawing.Color.Black;
            this.label34.ForeColor = System.Drawing.Color.Lime;
            this.label34.Location = new System.Drawing.Point(258, 28);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(86, 24);
            this.label34.TabIndex = 8;
            this.label34.Text = "1#进水泵";
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.BackColor = System.Drawing.Color.Black;
            this.label33.ForeColor = System.Drawing.Color.White;
            this.label33.Location = new System.Drawing.Point(594, 324);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(86, 24);
            this.label33.TabIndex = 8;
            this.label33.Text = "2#循环泵";
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.BackColor = System.Drawing.Color.Black;
            this.label32.ForeColor = System.Drawing.Color.White;
            this.label32.Location = new System.Drawing.Point(442, 321);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(86, 24);
            this.label32.TabIndex = 8;
            this.label32.Text = "1#循环泵";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.BackColor = System.Drawing.Color.Black;
            this.label27.ForeColor = System.Drawing.Color.White;
            this.label27.Location = new System.Drawing.Point(551, 6);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(86, 24);
            this.label27.TabIndex = 8;
            this.label27.Text = "1#进水阀";
            // 
            // valve_Out
            // 
            this.valve_Out.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("valve_Out.BackgroundImage")));
            this.valve_Out.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.valve_Out.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.valve_Out.IsVertical = false;
            this.valve_Out.Location = new System.Drawing.Point(355, 413);
            this.valve_Out.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.valve_Out.Name = "valve_Out";
            this.valve_Out.Size = new System.Drawing.Size(44, 44);
            this.valve_Out.State = false;
            this.valve_Out.TabIndex = 7;
            this.valve_Out.ValveName = "出水阀";
            this.valve_Out.DoubleClick += new System.EventHandler(this.CommonValve_DoubleClick);
            // 
            // valve_In
            // 
            this.valve_In.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("valve_In.BackgroundImage")));
            this.valve_In.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.valve_In.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.valve_In.IsVertical = false;
            this.valve_In.Location = new System.Drawing.Point(574, 37);
            this.valve_In.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.valve_In.Name = "valve_In";
            this.valve_In.Size = new System.Drawing.Size(44, 44);
            this.valve_In.State = false;
            this.valve_In.TabIndex = 7;
            this.valve_In.ValveName = "进水阀";
            this.valve_In.DoubleClick += new System.EventHandler(this.CommonValve_DoubleClick);
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.BackColor = System.Drawing.Color.Black;
            this.label30.ForeColor = System.Drawing.Color.White;
            this.label30.Location = new System.Drawing.Point(366, 168);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(86, 24);
            this.label30.TabIndex = 6;
            this.label30.Text = "1#进水泵";
            // 
            // Pump_In2
            // 
            this.Pump_In2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.Pump_In2.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(218)))), ((int)(((byte)(227)))));
            this.Pump_In2.Color2 = System.Drawing.Color.LightGray;
            this.Pump_In2.Color3 = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(135)))), ((int)(((byte)(69)))));
            this.Pump_In2.Color4 = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(208)))), ((int)(((byte)(214)))));
            this.Pump_In2.Color5 = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(213)))), ((int)(((byte)(220)))));
            this.Pump_In2.Color6 = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(160)))), ((int)(((byte)(169)))));
            this.Pump_In2.Color7 = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(100)))), ((int)(((byte)(111)))));
            this.Pump_In2.Export = 6;
            this.Pump_In2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Pump_In2.IsRun = false;
            this.Pump_In2.Location = new System.Drawing.Point(367, 173);
            this.Pump_In2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Pump_In2.MoveSpeed = 1F;
            this.Pump_In2.Name = "Pump_In2";
            this.Pump_In2.Size = new System.Drawing.Size(92, 89);
            this.Pump_In2.TabIndex = 5;
            this.Pump_In2.Text = "xbdPump1";
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.BackColor = System.Drawing.Color.Black;
            this.label26.ForeColor = System.Drawing.Color.White;
            this.label26.Location = new System.Drawing.Point(366, 3);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(86, 24);
            this.label26.TabIndex = 6;
            this.label26.Text = "1#进水泵";
            // 
            // Pump_In1
            // 
            this.Pump_In1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.Pump_In1.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(218)))), ((int)(((byte)(227)))));
            this.Pump_In1.Color2 = System.Drawing.Color.LightGray;
            this.Pump_In1.Color3 = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(135)))), ((int)(((byte)(69)))));
            this.Pump_In1.Color4 = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(208)))), ((int)(((byte)(214)))));
            this.Pump_In1.Color5 = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(213)))), ((int)(((byte)(220)))));
            this.Pump_In1.Color6 = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(160)))), ((int)(((byte)(169)))));
            this.Pump_In1.Color7 = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(100)))), ((int)(((byte)(111)))));
            this.Pump_In1.Export = 6;
            this.Pump_In1.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Pump_In1.IsRun = false;
            this.Pump_In1.Location = new System.Drawing.Point(367, 8);
            this.Pump_In1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Pump_In1.MoveSpeed = 1F;
            this.Pump_In1.Name = "Pump_In1";
            this.Pump_In1.Size = new System.Drawing.Size(92, 89);
            this.Pump_In1.TabIndex = 5;
            this.Pump_In1.Text = "xbdPump1";
            // 
            // xbdFlowControl3
            // 
            this.xbdFlowControl3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl3.ColorPipeLineCenter = System.Drawing.Color.Yellow;
            this.xbdFlowControl3.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl3.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.xbdFlowControl3.LineCenterColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl3.Location = new System.Drawing.Point(888, 65);
            this.xbdFlowControl3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.xbdFlowControl3.MoveSpeed = 0.2F;
            this.xbdFlowControl3.Name = "xbdFlowControl3";
            this.xbdFlowControl3.PipeLineActive = true;
            this.xbdFlowControl3.PipeLineGap = 2;
            this.xbdFlowControl3.PipeLineLength = 2;
            this.xbdFlowControl3.PipeLineStyle = xbd.ControlLib.DirectionStyle.Vertical;
            this.xbdFlowControl3.PipeLineWidth = 5;
            this.xbdFlowControl3.PipeTurnLeft = xbd.ControlLib.PipeTurnDirection.Left;
            this.xbdFlowControl3.PipeTurnRight = xbd.ControlLib.PipeTurnDirection.Up;
            this.xbdFlowControl3.Size = new System.Drawing.Size(10, 82);
            this.xbdFlowControl3.TabIndex = 4;
            // 
            // xbdFlowControl7
            // 
            this.xbdFlowControl7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl7.ColorPipeLineCenter = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(135)))), ((int)(((byte)(69)))));
            this.xbdFlowControl7.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl7.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.xbdFlowControl7.LineCenterColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl7.Location = new System.Drawing.Point(1014, 321);
            this.xbdFlowControl7.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.xbdFlowControl7.MoveSpeed = 0.2F;
            this.xbdFlowControl7.Name = "xbdFlowControl7";
            this.xbdFlowControl7.PipeLineActive = true;
            this.xbdFlowControl7.PipeLineGap = 2;
            this.xbdFlowControl7.PipeLineLength = 2;
            this.xbdFlowControl7.PipeLineStyle = xbd.ControlLib.DirectionStyle.Vertical;
            this.xbdFlowControl7.PipeLineWidth = 5;
            this.xbdFlowControl7.PipeTurnLeft = xbd.ControlLib.PipeTurnDirection.None;
            this.xbdFlowControl7.PipeTurnRight = xbd.ControlLib.PipeTurnDirection.Left;
            this.xbdFlowControl7.Size = new System.Drawing.Size(10, 135);
            this.xbdFlowControl7.TabIndex = 4;
            // 
            // xbdFlowControl5
            // 
            this.xbdFlowControl5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl5.ColorPipeLineCenter = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(135)))), ((int)(((byte)(69)))));
            this.xbdFlowControl5.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl5.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.xbdFlowControl5.LineCenterColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl5.Location = new System.Drawing.Point(905, 246);
            this.xbdFlowControl5.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.xbdFlowControl5.MoveSpeed = 0.2F;
            this.xbdFlowControl5.Name = "xbdFlowControl5";
            this.xbdFlowControl5.PipeLineActive = true;
            this.xbdFlowControl5.PipeLineGap = 2;
            this.xbdFlowControl5.PipeLineLength = 2;
            this.xbdFlowControl5.PipeLineStyle = xbd.ControlLib.DirectionStyle.Vertical;
            this.xbdFlowControl5.PipeLineWidth = 5;
            this.xbdFlowControl5.PipeTurnLeft = xbd.ControlLib.PipeTurnDirection.Left;
            this.xbdFlowControl5.PipeTurnRight = xbd.ControlLib.PipeTurnDirection.Right;
            this.xbdFlowControl5.Size = new System.Drawing.Size(10, 73);
            this.xbdFlowControl5.TabIndex = 4;
            // 
            // xbdFlowControl4
            // 
            this.xbdFlowControl4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl4.ColorPipeLineCenter = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(135)))), ((int)(((byte)(69)))));
            this.xbdFlowControl4.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl4.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.xbdFlowControl4.LineCenterColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl4.Location = new System.Drawing.Point(662, 242);
            this.xbdFlowControl4.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.xbdFlowControl4.MoveSpeed = 0.2F;
            this.xbdFlowControl4.Name = "xbdFlowControl4";
            this.xbdFlowControl4.PipeLineActive = true;
            this.xbdFlowControl4.PipeLineGap = 2;
            this.xbdFlowControl4.PipeLineLength = 2;
            this.xbdFlowControl4.PipeLineStyle = xbd.ControlLib.DirectionStyle.Vertical;
            this.xbdFlowControl4.PipeLineWidth = 5;
            this.xbdFlowControl4.PipeTurnLeft = xbd.ControlLib.PipeTurnDirection.Left;
            this.xbdFlowControl4.PipeTurnRight = xbd.ControlLib.PipeTurnDirection.Right;
            this.xbdFlowControl4.Size = new System.Drawing.Size(10, 77);
            this.xbdFlowControl4.TabIndex = 4;
            // 
            // xbdFlowControl11
            // 
            this.xbdFlowControl11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl11.ColorPipeLineCenter = System.Drawing.Color.Yellow;
            this.xbdFlowControl11.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl11.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.xbdFlowControl11.LineCenterColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl11.Location = new System.Drawing.Point(491, 65);
            this.xbdFlowControl11.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.xbdFlowControl11.MoveSpeed = -0.2F;
            this.xbdFlowControl11.Name = "xbdFlowControl11";
            this.xbdFlowControl11.PipeLineActive = true;
            this.xbdFlowControl11.PipeLineGap = 2;
            this.xbdFlowControl11.PipeLineLength = 2;
            this.xbdFlowControl11.PipeLineStyle = xbd.ControlLib.DirectionStyle.Vertical;
            this.xbdFlowControl11.PipeLineWidth = 5;
            this.xbdFlowControl11.PipeTurnLeft = xbd.ControlLib.PipeTurnDirection.Right;
            this.xbdFlowControl11.PipeTurnRight = xbd.ControlLib.PipeTurnDirection.Up;
            this.xbdFlowControl11.Size = new System.Drawing.Size(10, 153);
            this.xbdFlowControl11.TabIndex = 4;
            // 
            // xbdFlowControl2
            // 
            this.xbdFlowControl2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl2.ColorPipeLineCenter = System.Drawing.Color.Yellow;
            this.xbdFlowControl2.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.xbdFlowControl2.LineCenterColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl2.Location = new System.Drawing.Point(643, 72);
            this.xbdFlowControl2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.xbdFlowControl2.MoveSpeed = 0.2F;
            this.xbdFlowControl2.Name = "xbdFlowControl2";
            this.xbdFlowControl2.PipeLineActive = true;
            this.xbdFlowControl2.PipeLineGap = 2;
            this.xbdFlowControl2.PipeLineLength = 2;
            this.xbdFlowControl2.PipeLineStyle = xbd.ControlLib.DirectionStyle.Vertical;
            this.xbdFlowControl2.PipeLineWidth = 5;
            this.xbdFlowControl2.PipeTurnLeft = xbd.ControlLib.PipeTurnDirection.Left;
            this.xbdFlowControl2.PipeTurnRight = xbd.ControlLib.PipeTurnDirection.Up;
            this.xbdFlowControl2.Size = new System.Drawing.Size(10, 77);
            this.xbdFlowControl2.TabIndex = 4;
            // 
            // xbdFlowControl9
            // 
            this.xbdFlowControl9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl9.ColorPipeLineCenter = System.Drawing.Color.White;
            this.xbdFlowControl9.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl9.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.xbdFlowControl9.LineCenterColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl9.Location = new System.Drawing.Point(262, 443);
            this.xbdFlowControl9.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.xbdFlowControl9.MoveSpeed = -0.2F;
            this.xbdFlowControl9.Name = "xbdFlowControl9";
            this.xbdFlowControl9.PipeLineActive = true;
            this.xbdFlowControl9.PipeLineGap = 2;
            this.xbdFlowControl9.PipeLineLength = 2;
            this.xbdFlowControl9.PipeLineStyle = xbd.ControlLib.DirectionStyle.Horizontal;
            this.xbdFlowControl9.PipeLineWidth = 5;
            this.xbdFlowControl9.PipeTurnLeft = xbd.ControlLib.PipeTurnDirection.None;
            this.xbdFlowControl9.PipeTurnRight = xbd.ControlLib.PipeTurnDirection.None;
            this.xbdFlowControl9.Size = new System.Drawing.Size(336, 10);
            this.xbdFlowControl9.TabIndex = 4;
            // 
            // xbdFlowControl8
            // 
            this.xbdFlowControl8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl8.ColorPipeLineCenter = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(135)))), ((int)(((byte)(69)))));
            this.xbdFlowControl8.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl8.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.xbdFlowControl8.LineCenterColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl8.Location = new System.Drawing.Point(662, 445);
            this.xbdFlowControl8.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.xbdFlowControl8.MoveSpeed = -0.2F;
            this.xbdFlowControl8.Name = "xbdFlowControl8";
            this.xbdFlowControl8.PipeLineActive = true;
            this.xbdFlowControl8.PipeLineGap = 2;
            this.xbdFlowControl8.PipeLineLength = 2;
            this.xbdFlowControl8.PipeLineStyle = xbd.ControlLib.DirectionStyle.Horizontal;
            this.xbdFlowControl8.PipeLineWidth = 5;
            this.xbdFlowControl8.PipeTurnLeft = xbd.ControlLib.PipeTurnDirection.None;
            this.xbdFlowControl8.PipeTurnRight = xbd.ControlLib.PipeTurnDirection.None;
            this.xbdFlowControl8.Size = new System.Drawing.Size(357, 10);
            this.xbdFlowControl8.TabIndex = 4;
            // 
            // xbdFlowControl6
            // 
            this.xbdFlowControl6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl6.ColorPipeLineCenter = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(135)))), ((int)(((byte)(69)))));
            this.xbdFlowControl6.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl6.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.xbdFlowControl6.LineCenterColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl6.Location = new System.Drawing.Point(667, 309);
            this.xbdFlowControl6.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.xbdFlowControl6.MoveSpeed = 0.2F;
            this.xbdFlowControl6.Name = "xbdFlowControl6";
            this.xbdFlowControl6.PipeLineActive = true;
            this.xbdFlowControl6.PipeLineGap = 2;
            this.xbdFlowControl6.PipeLineLength = 2;
            this.xbdFlowControl6.PipeLineStyle = xbd.ControlLib.DirectionStyle.Horizontal;
            this.xbdFlowControl6.PipeLineWidth = 5;
            this.xbdFlowControl6.PipeTurnLeft = xbd.ControlLib.PipeTurnDirection.None;
            this.xbdFlowControl6.PipeTurnRight = xbd.ControlLib.PipeTurnDirection.Down;
            this.xbdFlowControl6.Size = new System.Drawing.Size(357, 10);
            this.xbdFlowControl6.TabIndex = 4;
            // 
            // xbdFlowControl10
            // 
            this.xbdFlowControl10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl10.ColorPipeLineCenter = System.Drawing.Color.Yellow;
            this.xbdFlowControl10.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl10.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.xbdFlowControl10.LineCenterColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl10.Location = new System.Drawing.Point(262, 228);
            this.xbdFlowControl10.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.xbdFlowControl10.MoveSpeed = 0.2F;
            this.xbdFlowControl10.Name = "xbdFlowControl10";
            this.xbdFlowControl10.PipeLineActive = true;
            this.xbdFlowControl10.PipeLineGap = 2;
            this.xbdFlowControl10.PipeLineLength = 2;
            this.xbdFlowControl10.PipeLineStyle = xbd.ControlLib.DirectionStyle.Horizontal;
            this.xbdFlowControl10.PipeLineWidth = 5;
            this.xbdFlowControl10.PipeTurnLeft = xbd.ControlLib.PipeTurnDirection.None;
            this.xbdFlowControl10.PipeTurnRight = xbd.ControlLib.PipeTurnDirection.Up;
            this.xbdFlowControl10.Size = new System.Drawing.Size(238, 10);
            this.xbdFlowControl10.TabIndex = 4;
            // 
            // xbdFlowControl1
            // 
            this.xbdFlowControl1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl1.ColorPipeLineCenter = System.Drawing.Color.Yellow;
            this.xbdFlowControl1.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl1.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.xbdFlowControl1.LineCenterColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl1.Location = new System.Drawing.Point(262, 65);
            this.xbdFlowControl1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.xbdFlowControl1.MoveSpeed = 0.2F;
            this.xbdFlowControl1.Name = "xbdFlowControl1";
            this.xbdFlowControl1.PipeLineActive = true;
            this.xbdFlowControl1.PipeLineGap = 2;
            this.xbdFlowControl1.PipeLineLength = 2;
            this.xbdFlowControl1.PipeLineStyle = xbd.ControlLib.DirectionStyle.Horizontal;
            this.xbdFlowControl1.PipeLineWidth = 5;
            this.xbdFlowControl1.PipeTurnLeft = xbd.ControlLib.PipeTurnDirection.None;
            this.xbdFlowControl1.PipeTurnRight = xbd.ControlLib.PipeTurnDirection.Down;
            this.xbdFlowControl1.Size = new System.Drawing.Size(635, 10);
            this.xbdFlowControl1.TabIndex = 4;
            // 
            // panel6
            // 
            this.panel6.BackgroundImage = global::xbd.PressurizationSationPro.Properties.Resources.ParamPanel;
            this.panel6.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel6.Controls.Add(this.vsp_Panel);
            this.panel6.Location = new System.Drawing.Point(1030, 476);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(250, 158);
            this.panel6.TabIndex = 3;
            // 
            // vsp_Panel
            // 
            this.vsp_Panel.Location = new System.Drawing.Point(3, 16);
            this.vsp_Panel.Name = "vsp_Panel";
            this.vsp_Panel.Size = new System.Drawing.Size(240, 139);
            this.vsp_Panel.TabIndex = 0;
            this.vsp_Panel.Text = "videoSourcePlayer1";
            this.vsp_Panel.VideoSource = null;
            // 
            // panel5
            // 
            this.panel5.BackgroundImage = global::xbd.PressurizationSationPro.Properties.Resources.ParamPanel;
            this.panel5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel5.Controls.Add(this.label25);
            this.panel5.Controls.Add(this.label22);
            this.panel5.Controls.Add(this.label19);
            this.panel5.Controls.Add(this.label16);
            this.panel5.Controls.Add(this.label11);
            this.panel5.Controls.Add(this.lbl_pressureTankOut);
            this.panel5.Controls.Add(this.lbl_LeverTank2);
            this.panel5.Controls.Add(this.lbl_pressureTank2);
            this.panel5.Controls.Add(this.lbl_LeverTank1);
            this.panel5.Controls.Add(this.lbl_pressureTank1);
            this.panel5.Controls.Add(this.label23);
            this.panel5.Controls.Add(this.label20);
            this.panel5.Controls.Add(this.label17);
            this.panel5.Controls.Add(this.label14);
            this.panel5.Controls.Add(this.label12);
            this.panel5.Controls.Add(this.label13);
            this.panel5.Location = new System.Drawing.Point(1067, 202);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(210, 240);
            this.panel5.TabIndex = 2;
            // 
            // label25
            // 
            this.label25.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label25.ForeColor = System.Drawing.Color.White;
            this.label25.Location = new System.Drawing.Point(156, 155);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(29, 18);
            this.label25.TabIndex = 0;
            this.label25.Text = "bar";
            this.label25.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label22
            // 
            this.label22.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label22.ForeColor = System.Drawing.Color.White;
            this.label22.Location = new System.Drawing.Point(157, 126);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(29, 18);
            this.label22.TabIndex = 0;
            this.label22.Text = "m";
            this.label22.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label19
            // 
            this.label19.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label19.ForeColor = System.Drawing.Color.White;
            this.label19.Location = new System.Drawing.Point(156, 97);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(29, 18);
            this.label19.TabIndex = 0;
            this.label19.Text = "bar";
            this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label16
            // 
            this.label16.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label16.ForeColor = System.Drawing.Color.White;
            this.label16.Location = new System.Drawing.Point(156, 70);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(29, 18);
            this.label16.TabIndex = 0;
            this.label16.Text = "m";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label11
            // 
            this.label11.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label11.ForeColor = System.Drawing.Color.White;
            this.label11.Location = new System.Drawing.Point(156, 44);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(29, 18);
            this.label11.TabIndex = 0;
            this.label11.Text = "bar";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_pressureTankOut
            // 
            this.lbl_pressureTankOut.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lbl_pressureTankOut.ForeColor = System.Drawing.Color.White;
            this.lbl_pressureTankOut.Location = new System.Drawing.Point(104, 155);
            this.lbl_pressureTankOut.Name = "lbl_pressureTankOut";
            this.lbl_pressureTankOut.Size = new System.Drawing.Size(46, 18);
            this.lbl_pressureTankOut.TabIndex = 0;
            this.lbl_pressureTankOut.Text = "0.00";
            this.lbl_pressureTankOut.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_LeverTank2
            // 
            this.lbl_LeverTank2.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lbl_LeverTank2.ForeColor = System.Drawing.Color.White;
            this.lbl_LeverTank2.Location = new System.Drawing.Point(105, 126);
            this.lbl_LeverTank2.Name = "lbl_LeverTank2";
            this.lbl_LeverTank2.Size = new System.Drawing.Size(46, 18);
            this.lbl_LeverTank2.TabIndex = 0;
            this.lbl_LeverTank2.Text = "0.00";
            this.lbl_LeverTank2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_pressureTank2
            // 
            this.lbl_pressureTank2.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lbl_pressureTank2.ForeColor = System.Drawing.Color.White;
            this.lbl_pressureTank2.Location = new System.Drawing.Point(104, 97);
            this.lbl_pressureTank2.Name = "lbl_pressureTank2";
            this.lbl_pressureTank2.Size = new System.Drawing.Size(46, 18);
            this.lbl_pressureTank2.TabIndex = 0;
            this.lbl_pressureTank2.Text = "0.00";
            this.lbl_pressureTank2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_LeverTank1
            // 
            this.lbl_LeverTank1.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lbl_LeverTank1.ForeColor = System.Drawing.Color.White;
            this.lbl_LeverTank1.Location = new System.Drawing.Point(104, 70);
            this.lbl_LeverTank1.Name = "lbl_LeverTank1";
            this.lbl_LeverTank1.Size = new System.Drawing.Size(46, 18);
            this.lbl_LeverTank1.TabIndex = 0;
            this.lbl_LeverTank1.Text = "0.00";
            this.lbl_LeverTank1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_pressureTank1
            // 
            this.lbl_pressureTank1.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lbl_pressureTank1.ForeColor = System.Drawing.Color.White;
            this.lbl_pressureTank1.Location = new System.Drawing.Point(104, 44);
            this.lbl_pressureTank1.Name = "lbl_pressureTank1";
            this.lbl_pressureTank1.Size = new System.Drawing.Size(46, 18);
            this.lbl_pressureTank1.TabIndex = 0;
            this.lbl_pressureTank1.Text = "0.00";
            this.lbl_pressureTank1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label23.ForeColor = System.Drawing.Color.White;
            this.label23.Location = new System.Drawing.Point(15, 155);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(69, 20);
            this.label23.TabIndex = 0;
            this.label23.Text = "出水压力";
            this.label23.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label20.ForeColor = System.Drawing.Color.White;
            this.label20.Location = new System.Drawing.Point(16, 126);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(103, 20);
            this.label20.TabIndex = 0;
            this.label20.Text = "2#水箱液力：";
            this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label17.ForeColor = System.Drawing.Color.White;
            this.label17.Location = new System.Drawing.Point(15, 97);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(103, 20);
            this.label17.TabIndex = 0;
            this.label17.Text = "2#水箱压力：";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(15, 70);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(103, 20);
            this.label14.TabIndex = 0;
            this.label14.Text = "1#水箱液力：";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.Location = new System.Drawing.Point(15, 44);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(103, 20);
            this.label12.TabIndex = 0;
            this.label12.Text = "1#水箱压力：";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.label13.Location = new System.Drawing.Point(14, 8);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(82, 24);
            this.label13.TabIndex = 1;
            this.label13.Text = "系统参数";
            // 
            // panel4
            // 
            this.panel4.BackgroundImage = global::xbd.PressurizationSationPro.Properties.Resources.ParamPanel;
            this.panel4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel4.Controls.Add(this.led_sysAlarmState);
            this.panel4.Controls.Add(this.led_runState);
            this.panel4.Controls.Add(this.led_plcState);
            this.panel4.Controls.Add(this.label9);
            this.panel4.Controls.Add(this.label8);
            this.panel4.Controls.Add(this.label7);
            this.panel4.Controls.Add(this.label6);
            this.panel4.Location = new System.Drawing.Point(1068, 18);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(210, 160);
            this.panel4.TabIndex = 2;
            // 
            // led_sysAlarmState
            // 
            this.led_sysAlarmState.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("led_sysAlarmState.BackgroundImage")));
            this.led_sysAlarmState.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.led_sysAlarmState.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.led_sysAlarmState.Location = new System.Drawing.Point(123, 105);
            this.led_sysAlarmState.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.led_sysAlarmState.Name = "led_sysAlarmState";
            this.led_sysAlarmState.Size = new System.Drawing.Size(24, 24);
            this.led_sysAlarmState.State = false;
            this.led_sysAlarmState.TabIndex = 2;
            // 
            // led_runState
            // 
            this.led_runState.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("led_runState.BackgroundImage")));
            this.led_runState.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.led_runState.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.led_runState.Location = new System.Drawing.Point(123, 73);
            this.led_runState.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.led_runState.Name = "led_runState";
            this.led_runState.Size = new System.Drawing.Size(24, 24);
            this.led_runState.State = false;
            this.led_runState.TabIndex = 2;
            // 
            // led_plcState
            // 
            this.led_plcState.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("led_plcState.BackgroundImage")));
            this.led_plcState.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.led_plcState.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.led_plcState.Location = new System.Drawing.Point(123, 41);
            this.led_plcState.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.led_plcState.Name = "led_plcState";
            this.led_plcState.Size = new System.Drawing.Size(24, 24);
            this.led_plcState.State = false;
            this.led_plcState.TabIndex = 2;
            // 
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(27, 108);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(80, 16);
            this.label9.TabIndex = 0;
            this.label9.Text = "系统报警状体";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(27, 77);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(80, 16);
            this.label8.TabIndex = 0;
            this.label8.Text = "系统连接状态";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(27, 44);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(80, 16);
            this.label7.TabIndex = 0;
            this.label7.Text = "plc连接状态";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.label6.Location = new System.Drawing.Point(14, 8);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(82, 24);
            this.label6.TabIndex = 1;
            this.label6.Text = "系统状态";
            // 
            // panel3
            // 
            this.panel3.BackgroundImage = global::xbd.PressurizationSationPro.Properties.Resources.DataPanel;
            this.panel3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel3.Controls.Add(this.ms_pressureTankOut);
            this.panel3.Controls.Add(this.ms_tempOut);
            this.panel3.Controls.Add(this.ms_pressureTank2);
            this.panel3.Controls.Add(this.ms_pressureTank1);
            this.panel3.Controls.Add(this.ms_tempIn2);
            this.panel3.Controls.Add(this.ms_tempIn);
            this.panel3.Location = new System.Drawing.Point(34, 476);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(990, 200);
            this.panel3.TabIndex = 1;
            // 
            // ms_pressureTankOut
            // 
            this.ms_pressureTankOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.ms_pressureTankOut.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ms_pressureTankOut.Location = new System.Drawing.Point(819, 5);
            this.ms_pressureTankOut.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ms_pressureTankOut.MeterMax = 100F;
            this.ms_pressureTankOut.MeterMin = 100F;
            this.ms_pressureTankOut.Name = "ms_pressureTankOut";
            this.ms_pressureTankOut.ParamName = "出水管温度";
            this.ms_pressureTankOut.ParamValue = 0F;
            this.ms_pressureTankOut.Size = new System.Drawing.Size(147, 168);
            this.ms_pressureTankOut.TabIndex = 0;
            this.ms_pressureTankOut.Unit = "℃";
            // 
            // ms_tempOut
            // 
            this.ms_tempOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.ms_tempOut.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ms_tempOut.Location = new System.Drawing.Point(339, 5);
            this.ms_tempOut.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ms_tempOut.MeterMax = 100F;
            this.ms_tempOut.MeterMin = 100F;
            this.ms_tempOut.Name = "ms_tempOut";
            this.ms_tempOut.ParamName = "出水管温度";
            this.ms_tempOut.ParamValue = 0F;
            this.ms_tempOut.Size = new System.Drawing.Size(147, 168);
            this.ms_tempOut.TabIndex = 0;
            this.ms_tempOut.Unit = "℃";
            // 
            // ms_pressureTank2
            // 
            this.ms_pressureTank2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.ms_pressureTank2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ms_pressureTank2.Location = new System.Drawing.Point(659, 5);
            this.ms_pressureTank2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ms_pressureTank2.MeterMax = 100F;
            this.ms_pressureTank2.MeterMin = 100F;
            this.ms_pressureTank2.Name = "ms_pressureTank2";
            this.ms_pressureTank2.ParamName = "出水管温度";
            this.ms_pressureTank2.ParamValue = 0F;
            this.ms_pressureTank2.Size = new System.Drawing.Size(147, 168);
            this.ms_pressureTank2.TabIndex = 0;
            this.ms_pressureTank2.Unit = "℃";
            // 
            // ms_pressureTank1
            // 
            this.ms_pressureTank1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.ms_pressureTank1.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ms_pressureTank1.Location = new System.Drawing.Point(499, 5);
            this.ms_pressureTank1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ms_pressureTank1.MeterMax = 100F;
            this.ms_pressureTank1.MeterMin = 100F;
            this.ms_pressureTank1.Name = "ms_pressureTank1";
            this.ms_pressureTank1.ParamName = "出水管温度";
            this.ms_pressureTank1.ParamValue = 0F;
            this.ms_pressureTank1.Size = new System.Drawing.Size(147, 168);
            this.ms_pressureTank1.TabIndex = 0;
            this.ms_pressureTank1.Unit = "℃";
            // 
            // ms_tempIn2
            // 
            this.ms_tempIn2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.ms_tempIn2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ms_tempIn2.Location = new System.Drawing.Point(179, 5);
            this.ms_tempIn2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ms_tempIn2.MeterMax = 100F;
            this.ms_tempIn2.MeterMin = 100F;
            this.ms_tempIn2.Name = "ms_tempIn2";
            this.ms_tempIn2.ParamName = "出水管温度";
            this.ms_tempIn2.ParamValue = 0F;
            this.ms_tempIn2.Size = new System.Drawing.Size(147, 168);
            this.ms_tempIn2.TabIndex = 0;
            this.ms_tempIn2.Unit = "℃";
            // 
            // ms_tempIn
            // 
            this.ms_tempIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.ms_tempIn.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ms_tempIn.Location = new System.Drawing.Point(19, 5);
            this.ms_tempIn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ms_tempIn.MeterMax = 100F;
            this.ms_tempIn.MeterMin = 100F;
            this.ms_tempIn.Name = "ms_tempIn";
            this.ms_tempIn.ParamName = "出水管温度";
            this.ms_tempIn.ParamValue = 0F;
            this.ms_tempIn.Size = new System.Drawing.Size(147, 168);
            this.ms_tempIn.TabIndex = 0;
            this.ms_tempIn.Unit = "℃";
            // 
            // panel2
            // 
            this.panel2.BackgroundImage = global::xbd.PressurizationSationPro.Properties.Resources.ParamPanel;
            this.panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel2.Controls.Add(this.lbl_pressureOut);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.Meter_pressureOut);
            this.panel2.Location = new System.Drawing.Point(34, 253);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(210, 200);
            this.panel2.TabIndex = 0;
            // 
            // lbl_pressureOut
            // 
            this.lbl_pressureOut.BackColor = System.Drawing.Color.Lime;
            this.lbl_pressureOut.ForeColor = System.Drawing.Color.White;
            this.lbl_pressureOut.Location = new System.Drawing.Point(54, 150);
            this.lbl_pressureOut.Name = "lbl_pressureOut";
            this.lbl_pressureOut.Size = new System.Drawing.Size(97, 39);
            this.lbl_pressureOut.TabIndex = 3;
            this.lbl_pressureOut.Text = "0.00bar";
            this.lbl_pressureOut.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.label5.Location = new System.Drawing.Point(14, 1);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(82, 24);
            this.label5.TabIndex = 0;
            this.label5.Text = "进水压力";
            // 
            // Meter_pressureOut
            // 
            this.Meter_pressureOut.BodyColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.Meter_pressureOut.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Meter_pressureOut.Location = new System.Drawing.Point(12, 10);
            this.Meter_pressureOut.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Meter_pressureOut.MaxValue = 10D;
            this.Meter_pressureOut.MinValue = 0D;
            this.Meter_pressureOut.Name = "Meter_pressureOut";
            this.Meter_pressureOut.NeedleColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.Meter_pressureOut.Renderer = null;
            this.Meter_pressureOut.ScaleColor = System.Drawing.Color.White;
            this.Meter_pressureOut.ScaleDivisions = 11;
            this.Meter_pressureOut.ScaleSubDivisions = 4;
            this.Meter_pressureOut.Size = new System.Drawing.Size(187, 179);
            this.Meter_pressureOut.TabIndex = 1;
            this.Meter_pressureOut.Value = 0D;
            this.Meter_pressureOut.ViewGlass = false;
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = global::xbd.PressurizationSationPro.Properties.Resources.ParamPanel;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.lbl_pressureIn);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.Meter_pressureIn);
            this.panel1.Location = new System.Drawing.Point(34, 18);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(210, 200);
            this.panel1.TabIndex = 0;
            // 
            // lbl_pressureIn
            // 
            this.lbl_pressureIn.BackColor = System.Drawing.Color.Lime;
            this.lbl_pressureIn.ForeColor = System.Drawing.Color.White;
            this.lbl_pressureIn.Location = new System.Drawing.Point(54, 150);
            this.lbl_pressureIn.Name = "lbl_pressureIn";
            this.lbl_pressureIn.Size = new System.Drawing.Size(97, 39);
            this.lbl_pressureIn.TabIndex = 3;
            this.lbl_pressureIn.Text = "0.00bar";
            this.lbl_pressureIn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.label3.Location = new System.Drawing.Point(14, 1);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(82, 24);
            this.label3.TabIndex = 0;
            this.label3.Text = "进水压力";
            // 
            // Meter_pressureIn
            // 
            this.Meter_pressureIn.BodyColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.Meter_pressureIn.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Meter_pressureIn.Location = new System.Drawing.Point(12, 10);
            this.Meter_pressureIn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Meter_pressureIn.MaxValue = 10D;
            this.Meter_pressureIn.MinValue = 0D;
            this.Meter_pressureIn.Name = "Meter_pressureIn";
            this.Meter_pressureIn.NeedleColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.Meter_pressureIn.Renderer = null;
            this.Meter_pressureIn.ScaleColor = System.Drawing.Color.White;
            this.Meter_pressureIn.ScaleDivisions = 11;
            this.Meter_pressureIn.ScaleSubDivisions = 4;
            this.Meter_pressureIn.Size = new System.Drawing.Size(187, 179);
            this.Meter_pressureIn.TabIndex = 1;
            this.Meter_pressureIn.Value = 0D;
            this.Meter_pressureIn.ViewGlass = false;
            // 
            // topPanle
            // 
            this.topPanle.BackgroundImage = global::xbd.PressurizationSationPro.Properties.Resources.TopPanel;
            this.topPanle.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.topPanle.Controls.Add(this.lbl_user);
            this.topPanle.Controls.Add(this.label2);
            this.topPanle.Controls.Add(this.lbl_time);
            this.topPanle.Controls.Add(this.btn_Eixt);
            this.topPanle.Controls.Add(this.Frm_Report);
            this.topPanle.Controls.Add(this.btn_History);
            this.topPanle.Controls.Add(this.label1);
            this.topPanle.Controls.Add(this.btn_ParamSet);
            this.topPanle.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanle.Location = new System.Drawing.Point(0, 0);
            this.topPanle.Name = "topPanle";
            this.topPanle.Size = new System.Drawing.Size(1280, 77);
            this.topPanle.TabIndex = 0;
            // 
            // lbl_user
            // 
            this.lbl_user.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lbl_user.ForeColor = System.Drawing.Color.White;
            this.lbl_user.Location = new System.Drawing.Point(88, 46);
            this.lbl_user.Name = "lbl_user";
            this.lbl_user.Size = new System.Drawing.Size(92, 31);
            this.lbl_user.TabIndex = 0;
            this.lbl_user.Text = "未登入";
            this.lbl_user.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_user.Click += new System.EventHandler(this.lbl_user_Click);
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(8, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 31);
            this.label2.TabIndex = 0;
            this.label2.Text = "用户登入：";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_time
            // 
            this.lbl_time.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lbl_time.ForeColor = System.Drawing.Color.White;
            this.lbl_time.Location = new System.Drawing.Point(1065, 46);
            this.lbl_time.Name = "lbl_time";
            this.lbl_time.Size = new System.Drawing.Size(208, 31);
            this.lbl_time.TabIndex = 0;
            this.lbl_time.Text = "2026-08-28 00:00:00 星期五";
            this.lbl_time.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_Eixt
            // 
            this.btn_Eixt.BackgroundImage = global::xbd.PressurizationSationPro.Properties.Resources.Border;
            this.btn_Eixt.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_Eixt.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_Eixt.FlatAppearance.BorderSize = 0;
            this.btn_Eixt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Eixt.ForeColor = System.Drawing.Color.White;
            this.btn_Eixt.Location = new System.Drawing.Point(1173, 12);
            this.btn_Eixt.Name = "btn_Eixt";
            this.btn_Eixt.Size = new System.Drawing.Size(95, 29);
            this.btn_Eixt.TabIndex = 1;
            this.btn_Eixt.Text = "退出系统";
            this.btn_Eixt.UseVisualStyleBackColor = true;
            this.btn_Eixt.Click += new System.EventHandler(this.btn_Eixt_Click);
            // 
            // Frm_Report
            // 
            this.Frm_Report.BackgroundImage = global::xbd.PressurizationSationPro.Properties.Resources.Border;
            this.Frm_Report.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Frm_Report.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.Frm_Report.FlatAppearance.BorderSize = 0;
            this.Frm_Report.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Frm_Report.ForeColor = System.Drawing.Color.White;
            this.Frm_Report.Location = new System.Drawing.Point(1072, 13);
            this.Frm_Report.Name = "Frm_Report";
            this.Frm_Report.Size = new System.Drawing.Size(95, 29);
            this.Frm_Report.TabIndex = 1;
            this.Frm_Report.Text = "数据报表";
            this.Frm_Report.UseVisualStyleBackColor = true;
            this.Frm_Report.Click += new System.EventHandler(this.btn_Report_Click);
            // 
            // btn_History
            // 
            this.btn_History.BackgroundImage = global::xbd.PressurizationSationPro.Properties.Resources.Border;
            this.btn_History.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_History.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_History.FlatAppearance.BorderSize = 0;
            this.btn_History.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_History.ForeColor = System.Drawing.Color.White;
            this.btn_History.Location = new System.Drawing.Point(113, 11);
            this.btn_History.Name = "btn_History";
            this.btn_History.Size = new System.Drawing.Size(95, 29);
            this.btn_History.TabIndex = 1;
            this.btn_History.Text = "历史记录";
            this.btn_History.UseVisualStyleBackColor = true;
            this.btn_History.Click += new System.EventHandler(this.btn_History_Click);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("微软雅黑", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(460, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(366, 54);
            this.label1.TabIndex = 0;
            this.label1.Text = "智慧加压站SADA监控系统";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_ParamSet
            // 
            this.btn_ParamSet.BackgroundImage = global::xbd.PressurizationSationPro.Properties.Resources.Border;
            this.btn_ParamSet.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_ParamSet.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_ParamSet.FlatAppearance.BorderSize = 0;
            this.btn_ParamSet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ParamSet.ForeColor = System.Drawing.Color.White;
            this.btn_ParamSet.Location = new System.Drawing.Point(12, 12);
            this.btn_ParamSet.Name = "btn_ParamSet";
            this.btn_ParamSet.Size = new System.Drawing.Size(95, 29);
            this.btn_ParamSet.TabIndex = 1;
            this.btn_ParamSet.Text = "参数设置";
            this.btn_ParamSet.UseVisualStyleBackColor = true;
            this.btn_ParamSet.Click += new System.EventHandler(this.btn_ParamSet_Click);
            // 
            // Frm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.ClientSize = new System.Drawing.Size(1280, 760);
            this.Controls.Add(this.Mainpanel);
            this.Controls.Add(this.topPanle);
            this.Font = new System.Drawing.Font("微软雅黑", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Frm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "智慧加压站SCADA系统";
            this.Mainpanel.ResumeLayout(false);
            this.Mainpanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel6.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.topPanle.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        // ==================== 控件字段声明 ====================
        // 命名规则：面板用 panelN / xxxPanle，按钮用 btn_，文字用 lbl_，指示类用 led_，
        // 自定义控件直接以功能命名（Meter_ 压力表、Pump_ 泵、valve_ 阀、motor_ 电机、wave_ 液位柱）。

        // ---- 顶部工具条 + 主内容区容器 ----
        private System.Windows.Forms.Panel topPanle;
        private System.Windows.Forms.Panel Mainpanel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_ParamSet;      // 参数设置
        private System.Windows.Forms.Button btn_Eixt;          // 退出系统
        private System.Windows.Forms.Button Frm_Report;           // 数据报表（事件里叫 btn_Report_Click）
        private System.Windows.Forms.Button btn_History;       // 历史记录
        private System.Windows.Forms.Label lbl_time;           // 系统时间显示
        // ---- 左侧：进口/出口压力表 ----
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private xbd.ControlLib.xbdAnalogMeter Meter_pressureIn;
        private System.Windows.Forms.Label lbl_pressureIn;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lbl_pressureOut;
        private System.Windows.Forms.Label label5;
        private xbd.ControlLib.xbdAnalogMeter Meter_pressureOut;
        private MeterShow ms_tempIn;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label6;
        private MeterShow ms_pressureTankOut;
        private MeterShow ms_tempOut;
        private MeterShow ms_pressureTank2;
        private MeterShow ms_pressureTank1;
        private MeterShow ms_tempIn2;
        // ---- 右侧：系统状态区（三个指示灯：PLC 连接 / 系统运行 / 系统报警）----
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private xbd.ControlLib.xbdState led_sysAlarmState;
        private xbd.ControlLib.xbdState led_runState;
        private xbd.ControlLib.xbdState led_plcState;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lbl_pressureTank1;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lbl_pressureTankOut;
        private System.Windows.Forms.Label lbl_LeverTank2;
        private System.Windows.Forms.Label lbl_pressureTank2;
        private System.Windows.Forms.Label lbl_LeverTank1;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label14;
        // ---- 中间：工艺流程动态图（管路流动效果 xbdFlowControl、泵、阀门、电机、液位柱）----
        private System.Windows.Forms.Panel panel6;
        private xbd.ControlLib.xbdFlowControl xbdFlowControl1;
        private xbd.ControlLib.xbdPump Pump_In1;
        private System.Windows.Forms.Label label27;
        private xbd.ControlLib.xbdValve valve_In;
        private System.Windows.Forms.Label label26;
        private xbd.ControlLib.xbdWave wave_tank1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.Label label28;
        private xbd.ControlLib.xbdWave wave_tank2;
        private System.Windows.Forms.PictureBox pictureBox2;
        private xbd.ControlLib.xbdFlowControl xbdFlowControl2;
        private xbd.ControlLib.xbdFlowControl xbdFlowControl3;
        private xbd.ControlLib.xbdFlowControl xbdFlowControl5;
        private xbd.ControlLib.xbdFlowControl xbdFlowControl4;
        private System.Windows.Forms.PictureBox pictureBox3;
        private xbd.ControlLib.xbdFlowControl xbdFlowControl7;
        private xbd.ControlLib.xbdFlowControl xbdFlowControl8;
        private xbd.ControlLib.xbdFlowControl xbdFlowControl6;
        private xbd.ControlLib.xbdMotor motor_Pump2;
        private xbd.ControlLib.xbdToggle toggle_pump2;
        private xbd.ControlLib.xbdToggle toggle_pump1;
        private xbd.ControlLib.xbdMotor motor_Pump1;
        private xbd.ControlLib.xbdValve valve_Out;
        private System.Windows.Forms.Label label30;
        private xbd.ControlLib.xbdPump Pump_In2;
        private xbd.ControlLib.xbdFlowControl xbdFlowControl11;
        private xbd.ControlLib.xbdFlowControl xbdFlowControl9;
        private xbd.ControlLib.xbdFlowControl xbdFlowControl10;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.Label label41;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.Label lbl_tempIn2;
        private System.Windows.Forms.Label lbl_tempIn1;
        private System.Windows.Forms.Label label39;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.Label label42;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.Label label44;
        private System.Windows.Forms.Label lbl_tempOut;
        private System.Windows.Forms.Label label45;
        private System.Windows.Forms.Button btn_sysReset;
        private System.Windows.Forms.Button btn_pump1;
        private System.Windows.Forms.Button btn_pump2;
        private System.Windows.Forms.Button btn_UserLogin;
        private System.Windows.Forms.Label label48;
        private System.Windows.Forms.Label lbl_PreTankOut;
        private System.Windows.Forms.Label label46;
        private System.Windows.Forms.Label label50;
        private System.Windows.Forms.Label label49;
        // ---- 底部：摄像头实时预览 + 用户信息 ----
        private AForge.Controls.VideoSourcePlayer vsp_Panel;
        private System.Windows.Forms.Label lbl_user;
        private System.Windows.Forms.Label label2;
    }
}

