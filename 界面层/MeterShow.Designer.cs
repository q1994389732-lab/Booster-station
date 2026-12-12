namespace xbd.PressurizationSationPro
{
/// <summary>
/// MeterShow 的设计器部分（VS 自动生成）。
/// 布局：上方左右两个 Label（参数名 lbl_ParamName / 数值 lbl_paramValue），
/// 下方是一个 xbdAnalogMeter 指针表 meter_param。
/// </summary>
    partial class MeterShow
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

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.lbl_ParamName = new System.Windows.Forms.Label();
            this.lbl_paramValue = new System.Windows.Forms.Label();
            this.meter_param = new xbd.ControlLib.xbdAnalogMeter();
            this.SuspendLayout();
            // 
            // lbl_ParamName
            // 
            this.lbl_ParamName.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lbl_ParamName.ForeColor = System.Drawing.Color.White;
            this.lbl_ParamName.Location = new System.Drawing.Point(0, 145);
            this.lbl_ParamName.Name = "lbl_ParamName";
            this.lbl_ParamName.Size = new System.Drawing.Size(147, 23);
            this.lbl_ParamName.TabIndex = 0;
            this.lbl_ParamName.Text = "出水管温度";
            this.lbl_ParamName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_paramValue
            // 
            this.lbl_paramValue.BackColor = System.Drawing.Color.Lime;
            this.lbl_paramValue.ForeColor = System.Drawing.Color.White;
            this.lbl_paramValue.Location = new System.Drawing.Point(38, 114);
            this.lbl_paramValue.Name = "lbl_paramValue";
            this.lbl_paramValue.Size = new System.Drawing.Size(62, 29);
            this.lbl_paramValue.TabIndex = 2;
            this.lbl_paramValue.Text = "0.00°";
            this.lbl_paramValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // meter_param
            // 
            this.meter_param.BodyColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.meter_param.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.meter_param.Location = new System.Drawing.Point(0, 0);
            this.meter_param.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.meter_param.MaxValue = 100D;
            this.meter_param.MinValue = 0D;
            this.meter_param.Name = "meter_param";
            this.meter_param.NeedleColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.meter_param.Renderer = null;
            this.meter_param.ScaleColor = System.Drawing.Color.White;
            this.meter_param.ScaleDivisions = 11;
            this.meter_param.ScaleSubDivisions = 4;
            this.meter_param.Size = new System.Drawing.Size(145, 143);
            this.meter_param.TabIndex = 1;
            this.meter_param.Value = 0D;
            this.meter_param.ViewGlass = false;
            // 
            // MeterShow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.Controls.Add(this.lbl_paramValue);
            this.Controls.Add(this.meter_param);
            this.Controls.Add(this.lbl_ParamName);
            this.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "MeterShow";
            this.Size = new System.Drawing.Size(147, 168);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbl_ParamName;
        private xbd.ControlLib.xbdAnalogMeter meter_param;
        private System.Windows.Forms.Label lbl_paramValue;
    }
}
