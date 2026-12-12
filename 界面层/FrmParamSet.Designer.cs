namespace xbd.PressurizationSationPro
{
/// <summary>
/// FrmParamSet 的设计器部分（VS 自动生成）。
/// 界面分两个页签：
///   · 通信参数：IP 地址、CPU 型号、机架号、插槽号（连 PLC 用）；
///   · 系统参数：开机自启开关、息屏时间、自动注销时间、摄像头下拉框。
/// 底部是"保存/取消"两对按钮，分别对应两个页签。
/// </summary>
    partial class FrmParamSet
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.MainPanle = new System.Windows.Forms.Panel();
            this.toggle_AUTOStart = new xbd.ControlLib.xbdToggle();
            this.cmb_CpuType = new System.Windows.Forms.ComboBox();
            this.cmb_camera = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.btn_plcCancel = new System.Windows.Forms.Button();
            this.btn_sysCancel = new System.Windows.Forms.Button();
            this.btn_plcSet = new System.Windows.Forms.Button();
            this.btn_sysSet = new System.Windows.Forms.Button();
            this.txt_Solt = new System.Windows.Forms.TextBox();
            this.txt_Rock = new System.Windows.Forms.TextBox();
            this.txt_logoffTime = new System.Windows.Forms.TextBox();
            this.txt_ScreenTime = new System.Windows.Forms.TextBox();
            this.txt_ipAddress = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lab_Exit = new System.Windows.Forms.Label();
            this.label = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.MainPanle.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // MainPanle
            // 
            this.MainPanle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.MainPanle.Controls.Add(this.toggle_AUTOStart);
            this.MainPanle.Controls.Add(this.cmb_CpuType);
            this.MainPanle.Controls.Add(this.cmb_camera);
            this.MainPanle.Controls.Add(this.label8);
            this.MainPanle.Controls.Add(this.btn_plcCancel);
            this.MainPanle.Controls.Add(this.btn_sysCancel);
            this.MainPanle.Controls.Add(this.btn_plcSet);
            this.MainPanle.Controls.Add(this.btn_sysSet);
            this.MainPanle.Controls.Add(this.txt_Solt);
            this.MainPanle.Controls.Add(this.txt_Rock);
            this.MainPanle.Controls.Add(this.txt_logoffTime);
            this.MainPanle.Controls.Add(this.txt_ScreenTime);
            this.MainPanle.Controls.Add(this.txt_ipAddress);
            this.MainPanle.Controls.Add(this.panel1);
            this.MainPanle.Controls.Add(this.label13);
            this.MainPanle.Controls.Add(this.label7);
            this.MainPanle.Controls.Add(this.label12);
            this.MainPanle.Controls.Add(this.label6);
            this.MainPanle.Controls.Add(this.label11);
            this.MainPanle.Controls.Add(this.label5);
            this.MainPanle.Controls.Add(this.label10);
            this.MainPanle.Controls.Add(this.label15);
            this.MainPanle.Controls.Add(this.label14);
            this.MainPanle.Controls.Add(this.label4);
            this.MainPanle.Controls.Add(this.label9);
            this.MainPanle.Controls.Add(this.label3);
            this.MainPanle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainPanle.Location = new System.Drawing.Point(2, 2);
            this.MainPanle.Name = "MainPanle";
            this.MainPanle.Size = new System.Drawing.Size(610, 390);
            this.MainPanle.TabIndex = 0;
            // 
            // toggle_AUTOStart
            // 
            this.toggle_AUTOStart.Checked = false;
            this.toggle_AUTOStart.FalseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.toggle_AUTOStart.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.toggle_AUTOStart.Location = new System.Drawing.Point(469, 112);
            this.toggle_AUTOStart.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.toggle_AUTOStart.Name = "toggle_AUTOStart";
            this.toggle_AUTOStart.Size = new System.Drawing.Size(77, 33);
            this.toggle_AUTOStart.SwitchType = xbd.ControlLib.SwitchType.Quadrilateral;
            this.toggle_AUTOStart.TabIndex = 6;
            this.toggle_AUTOStart.Texts = null;
            this.toggle_AUTOStart.TrueColor = System.Drawing.Color.LimeGreen;
            // 
            // cmb_CpuType
            // 
            this.cmb_CpuType.FormattingEnabled = true;
            this.cmb_CpuType.Location = new System.Drawing.Point(108, 159);
            this.cmb_CpuType.Name = "cmb_CpuType";
            this.cmb_CpuType.Size = new System.Drawing.Size(132, 32);
            this.cmb_CpuType.TabIndex = 5;
            // 
            // cmb_camera
            // 
            this.cmb_camera.FormattingEnabled = true;
            this.cmb_camera.Location = new System.Drawing.Point(469, 265);
            this.cmb_camera.Name = "cmb_camera";
            this.cmb_camera.Size = new System.Drawing.Size(128, 32);
            this.cmb_camera.TabIndex = 5;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(319, 78);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(1, 264);
            this.label8.TabIndex = 4;
            // 
            // btn_plcCancel
            // 
            this.btn_plcCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_plcCancel.FlatAppearance.BorderSize = 0;
            this.btn_plcCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_plcCancel.Image = global::xbd.PressurizationSationPro.Properties.Resources.Yellow;
            this.btn_plcCancel.Location = new System.Drawing.Point(133, 322);
            this.btn_plcCancel.Name = "btn_plcCancel";
            this.btn_plcCancel.Size = new System.Drawing.Size(90, 36);
            this.btn_plcCancel.TabIndex = 3;
            this.btn_plcCancel.Text = "取消设置";
            this.btn_plcCancel.UseVisualStyleBackColor = true;
            this.btn_plcCancel.Click += new System.EventHandler(this.btn_plcCancel_Click);
            // 
            // btn_sysCancel
            // 
            this.btn_sysCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_sysCancel.FlatAppearance.BorderSize = 0;
            this.btn_sysCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_sysCancel.Image = global::xbd.PressurizationSationPro.Properties.Resources.Yellow;
            this.btn_sysCancel.Location = new System.Drawing.Point(469, 322);
            this.btn_sysCancel.Name = "btn_sysCancel";
            this.btn_sysCancel.Size = new System.Drawing.Size(90, 36);
            this.btn_sysCancel.TabIndex = 3;
            this.btn_sysCancel.Text = "取消设置";
            this.btn_sysCancel.UseVisualStyleBackColor = true;
            this.btn_sysCancel.Click += new System.EventHandler(this.btn_sysCancel_Click);
            // 
            // btn_plcSet
            // 
            this.btn_plcSet.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_plcSet.FlatAppearance.BorderSize = 0;
            this.btn_plcSet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_plcSet.Image = global::xbd.PressurizationSationPro.Properties.Resources.Pink;
            this.btn_plcSet.Location = new System.Drawing.Point(20, 322);
            this.btn_plcSet.Name = "btn_plcSet";
            this.btn_plcSet.Size = new System.Drawing.Size(90, 36);
            this.btn_plcSet.TabIndex = 3;
            this.btn_plcSet.Text = "设置完成";
            this.btn_plcSet.UseVisualStyleBackColor = true;
            this.btn_plcSet.Click += new System.EventHandler(this.btn_plcSet_Click);
            // 
            // btn_sysSet
            // 
            this.btn_sysSet.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_sysSet.FlatAppearance.BorderSize = 0;
            this.btn_sysSet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_sysSet.Image = global::xbd.PressurizationSationPro.Properties.Resources.Pink;
            this.btn_sysSet.Location = new System.Drawing.Point(356, 322);
            this.btn_sysSet.Name = "btn_sysSet";
            this.btn_sysSet.Size = new System.Drawing.Size(90, 36);
            this.btn_sysSet.TabIndex = 3;
            this.btn_sysSet.Text = "设置完成";
            this.btn_sysSet.UseVisualStyleBackColor = true;
            this.btn_sysSet.Click += new System.EventHandler(this.btn_sysSet_Click);
            // 
            // txt_Solt
            // 
            this.txt_Solt.Location = new System.Drawing.Point(108, 265);
            this.txt_Solt.Name = "txt_Solt";
            this.txt_Solt.Size = new System.Drawing.Size(132, 31);
            this.txt_Solt.TabIndex = 2;
            // 
            // txt_Rock
            // 
            this.txt_Rock.Location = new System.Drawing.Point(108, 210);
            this.txt_Rock.Name = "txt_Rock";
            this.txt_Rock.Size = new System.Drawing.Size(132, 31);
            this.txt_Rock.TabIndex = 2;
            // 
            // txt_logoffTime
            // 
            this.txt_logoffTime.Location = new System.Drawing.Point(469, 210);
            this.txt_logoffTime.Name = "txt_logoffTime";
            this.txt_logoffTime.Size = new System.Drawing.Size(90, 31);
            this.txt_logoffTime.TabIndex = 2;
            // 
            // txt_ScreenTime
            // 
            this.txt_ScreenTime.Location = new System.Drawing.Point(469, 160);
            this.txt_ScreenTime.Name = "txt_ScreenTime";
            this.txt_ScreenTime.Size = new System.Drawing.Size(90, 31);
            this.txt_ScreenTime.TabIndex = 2;
            // 
            // txt_ipAddress
            // 
            this.txt_ipAddress.Location = new System.Drawing.Point(108, 112);
            this.txt_ipAddress.Name = "txt_ipAddress";
            this.txt_ipAddress.Size = new System.Drawing.Size(132, 31);
            this.txt_ipAddress.TabIndex = 2;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lab_Exit);
            this.panel1.Controls.Add(this.label);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(610, 49);
            this.panel1.TabIndex = 0;
            this.panel1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Panel_MouseDown);
            this.panel1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Panel_MouseMove);
            // 
            // lab_Exit
            // 
            this.lab_Exit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.lab_Exit.Dock = System.Windows.Forms.DockStyle.Right;
            this.lab_Exit.Font = new System.Drawing.Font("微软雅黑", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lab_Exit.ForeColor = System.Drawing.Color.White;
            this.lab_Exit.Location = new System.Drawing.Point(545, 0);
            this.lab_Exit.Name = "lab_Exit";
            this.lab_Exit.Size = new System.Drawing.Size(65, 48);
            this.lab_Exit.TabIndex = 1;
            this.lab_Exit.Text = "x";
            this.lab_Exit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lab_Exit.Click += new System.EventHandler(this.lab_Exit_Click);
            // 
            // label
            // 
            this.label.AutoSize = true;
            this.label.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.label.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label.ForeColor = System.Drawing.Color.White;
            this.label.Location = new System.Drawing.Point(54, 16);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(92, 27);
            this.label.TabIndex = 1;
            this.label.Text = "参数设置";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::xbd.PressurizationSationPro.Properties.Resources.Param;
            this.pictureBox1.Location = new System.Drawing.Point(4, 6);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(35, 34);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.label1.Location = new System.Drawing.Point(0, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(610, 1);
            this.label1.TabIndex = 1;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.label13.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label13.ForeColor = System.Drawing.Color.White;
            this.label13.Location = new System.Drawing.Point(15, 265);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(72, 27);
            this.label13.TabIndex = 1;
            this.label13.Text = "插槽号";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.label7.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(351, 265);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(112, 27);
            this.label7.TabIndex = 1;
            this.label7.Text = "摄像头选择";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.label12.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.Location = new System.Drawing.Point(15, 210);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(72, 27);
            this.label12.TabIndex = 1;
            this.label12.Text = "机架号";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.label6.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(351, 210);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(92, 27);
            this.label6.TabIndex = 1;
            this.label6.Text = "注销时间";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.label11.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label11.ForeColor = System.Drawing.Color.White;
            this.label11.Location = new System.Drawing.Point(15, 160);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(87, 27);
            this.label11.TabIndex = 1;
            this.label11.Text = "cpu类型";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.label5.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(351, 160);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(92, 27);
            this.label5.TabIndex = 1;
            this.label5.Text = "息屏时间";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.label10.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.Location = new System.Drawing.Point(15, 112);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(70, 27);
            this.label10.TabIndex = 1;
            this.label10.Text = "ip地址";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.label15.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label15.ForeColor = System.Drawing.Color.White;
            this.label15.Location = new System.Drawing.Point(565, 214);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(32, 27);
            this.label15.TabIndex = 1;
            this.label15.Text = "秒";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.label14.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(565, 161);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(32, 27);
            this.label14.TabIndex = 1;
            this.label14.Text = "秒";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.label4.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(351, 112);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(92, 27);
            this.label4.TabIndex = 1;
            this.label4.Text = "开机时间";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.label9.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(34, 65);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(112, 27);
            this.label9.TabIndex = 1;
            this.label9.Text = "▼通信参数";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.label3.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(370, 65);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(112, 27);
            this.label3.TabIndex = 1;
            this.label3.Text = "▼系统参数";
            // 
            // FrmParamSet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(614, 394);
            this.Controls.Add(this.MainPanle);
            this.Font = new System.Drawing.Font("微软雅黑", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "FrmParamSet";
            this.Padding = new System.Windows.Forms.Padding(2);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmParamSet";
            this.MainPanle.ResumeLayout(false);
            this.MainPanle.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel MainPanle;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label;
        private System.Windows.Forms.Label lab_Exit;
        private System.Windows.Forms.TextBox txt_logoffTime;
        private System.Windows.Forms.TextBox txt_ScreenTime;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btn_sysSet;
        private System.Windows.Forms.Button btn_sysCancel;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btn_plcCancel;
        private System.Windows.Forms.Button btn_plcSet;
        private System.Windows.Forms.TextBox txt_Solt;
        private System.Windows.Forms.TextBox txt_Rock;
        private System.Windows.Forms.TextBox txt_ipAddress;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private ControlLib.xbdToggle toggle_AUTOStart;
        private System.Windows.Forms.ComboBox cmb_CpuType;
        private System.Windows.Forms.ComboBox cmb_camera;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label14;
    }
}