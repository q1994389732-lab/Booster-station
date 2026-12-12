using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace xbd.ControlLib
{
    /// <summary>
    /// 指针式模拟仪表控件：绘制带渐变表盘、主/副刻度、数值标签、指针和中心装饰盖的圆形仪表，
    /// 可选用玻璃高光效果，用于 HMI 中显示压力、温度、流量等模拟量。
    /// </summary>
    public partial class xbdAnalogMeter : UserControl
    {
		#region Properties variables
		//private AnalogMeterStyle meterStyle=AnalogMeterStyle.Circular;
		private Color bodyColor;
		private Color needleColor;
		private Color scaleColor;
		private bool viewGlass;
		private double currValue;
		private double minValue;
		private double maxValue;
		private int scaleDivisions;
		private int scaleSubDivisions;
		private LBAnalogMeterRenderer renderer;
		#endregion

		#region Class variables
		/// <summary>
		/// 指针旋转中心（表盘圆心）坐标。
		/// </summary>
		protected PointF needleCenter;
		/// <summary>
		/// 表盘绘制区域（正方形）。
		/// </summary>
		protected RectangleF drawRect;
		/// <summary>
		/// 玻璃高光绘制区域。
		/// </summary>
		protected RectangleF glossyRect;
		/// <summary>
		/// 指针中心装饰盖的绘制区域。
		/// </summary>
		protected RectangleF needleCoverRect;
		/// <summary>
		/// 表盘刻度起始角度（度）。
		/// </summary>
		protected float startAngle;
		/// <summary>
		/// 表盘刻度终止角度（度）。
		/// </summary>
		protected float endAngle;
		/// <summary>
		/// 绘制比例系数：以 200px 为基准缩放线宽与字体。
		/// </summary>
		protected float drawRatio;
		/// <summary>
		/// 默认渲染器实例，未指定自定义渲染器时使用。
		/// </summary>
		protected LBAnalogMeterRenderer defaultRenderer;
		#endregion

		#region Costructors
		/// <summary>
		/// 构造函数：初始化组件、设置默认颜色/量程/刻度参数，创建默认渲染器并开启双缓冲绘制。
		/// </summary>
		public xbdAnalogMeter()
		{
			// Initialization
			InitializeComponent();

			// Properties initialization
			// 默认外观：深蓝色表盘、橙红色指针、白色刻度
			this.bodyColor = Color.FromArgb(9, 9, 45);
			this.needleColor = Color.FromArgb(192, 64, 0);
			this.scaleColor = Color.White;
			//this.meterStyle = AnalogMeterStyle.Circular;
			this.viewGlass = false;
			// 表盘刻度起止角度：135° ~ 405°，共 270° 可用角度
			this.startAngle = 135;
			this.endAngle = 405;
			// 默认量程 0~10，主刻度 11 段、每两个主刻度之间 4 个副刻度
			this.minValue = 0;
			this.maxValue = 10;
			this.currValue = 0;
			this.scaleDivisions = 11;
			this.scaleSubDivisions = 4;
			this.renderer = null;

			// Set the styles for drawing
			this.SetStyle(ControlStyles.DoubleBuffer, true);
			this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			this.SetStyle(ControlStyles.UserPaint, true);

			// Create the default renderer
			// 创建默认渲染器，并把当前控件交给渲染器
			this.defaultRenderer = new LBDefaultAnalogMeterRenderer();
			this.defaultRenderer.AnalogMeter = this;
		}
		#endregion

		#region Properties

		/// <summary>
		/// 设置或获取仪表盘主体颜色（圆形表盘底色），属性面板中可直接选择颜色。
		/// </summary>
		[Category("自定义属性")]
		[Description("设置或获取仪表盘主体颜色")]
		public Color BodyColor
		{
			get { return bodyColor; }
			set
			{
				bodyColor = value;
				Invalidate();
			}
		}


        /// <summary>
        /// 设置或获取仪表盘指针颜色，指针与中心装饰盖均使用该颜色。
        /// </summary>
        [Category("自定义属性")]
        [Description("设置或获取仪表盘指针颜色")]
        public Color NeedleColor
		{
			get { return needleColor; }
			set
			{
				needleColor = value;
				Invalidate();
			}
		}


        /// <summary>
        /// 设置或获取是否绘制玻璃高光（阴影）效果，开启后表盘上方会叠加半透明高光。
        /// </summary>
        [Category("自定义属性")]
        [Description("设置或获取是否有阴影")]
        public bool ViewGlass
		{
			get { return viewGlass; }
			set
			{
				viewGlass = value;
				Invalidate();
			}
		}


        /// <summary>
        /// 设置或获取刻度颜色，同时用于刻度线与刻度数字。
        /// </summary>
        [Category("自定义属性")]
        [Description("设置或获取刻度颜色")]
        public Color ScaleColor
		{
			get { return scaleColor; }
			set
			{
				scaleColor = value;
				Invalidate();
			}
		}


        /// <summary>
        /// 设置或获取当前值，超出 MinValue~MaxValue 时自动钳位到量程边界。
        /// </summary>
        [Category("自定义属性")]
        [Description("设置或获取当前值")]
        public double Value
		{
			get { return currValue; }
			set
			{
				double val = value;
				if (val > maxValue)
					val = maxValue;

				if (val < minValue)
					val = minValue;

				currValue = val;
				Invalidate();
			}
		}


        /// <summary>
        /// 设置或获取量程最小值（默认 0）。
        /// </summary>
        [Category("自定义属性")]
        [Description("设置或获取最小值")]
        public double MinValue
		{
			get { return minValue; }
			set
			{
				minValue = value;
				Invalidate();
			}
		}


        /// <summary>
        /// 设置或获取量程最大值（默认 10）。
        /// </summary>
        [Category("自定义属性")]
        [Description("设置或获取最大值")]
        public double MaxValue
		{
			get { return maxValue; }
			set
			{
				maxValue = value;
				Invalidate();
			}
		}


        /// <summary>
        /// 设置或获取主刻度分段数量（含首尾，默认 11），修改后会重新计算表盘尺寸。
        /// </summary>
        [Category("自定义属性")]
        [Description("设置或获取主刻度数量")]
        public int ScaleDivisions
		{
			get { return scaleDivisions; }
			set
			{
				scaleDivisions = value;
				CalculateDimensions();
				Invalidate();
			}
		}


        /// <summary>
        /// 设置或获取相邻两个主刻度之间的副刻度数量（默认 4）。
        /// </summary>
        [Category("自定义属性")]
        [Description("设置或获取副刻度数量")]
        public int ScaleSubDivisions
		{
			get { return scaleSubDivisions; }
			set
			{
				scaleSubDivisions = value;
				CalculateDimensions();
				Invalidate();
			}
		}

		/// <summary>
		/// 获取或设置自定义渲染器；为 null 时使用默认渲染器。该属性不在属性面板中显示。
		/// </summary>
		[Browsable(false)]
		public LBAnalogMeterRenderer Renderer
		{
			get { return this.renderer; }
			set
			{
				this.renderer = value;
				if (this.renderer != null)
					renderer.AnalogMeter = this;
				Invalidate();
			}
		}
		#endregion

		#region Public methods
		/// <summary>
		/// 获取绘制比例系数：以 200px 为基准，控件尺寸变化时所有线宽、字体按该比例缩放。
		/// </summary>
		public float GetDrawRatio()
		{
			return this.drawRatio;
		}

		/// <summary>
		/// 获取表盘刻度起始角度（度，默认 135°）。
		/// </summary>
		public float GetStartAngle()
		{
			return this.startAngle;
		}

		/// <summary>
		/// 获取表盘刻度终止角度（度，默认 405°，即 45° 加一圈）。
		/// </summary>
		public float GetEndAngle()
		{
			return this.endAngle;
		}

		/// <summary>
		/// 获取指针旋转中心（表盘圆心）的坐标。
		/// </summary>
		public PointF GetNeedleCenter()
		{
			return this.needleCenter;
		}
		#endregion

		#region Events delegates
		/// <summary>
		/// 控件尺寸变化时重新计算表盘几何参数（比例、绘制区、指针中心等）并触发重绘。
		/// </summary>
		protected override void OnSizeChanged(EventArgs e)
		{
			base.OnSizeChanged(e);

			// Calculate dimensions
			CalculateDimensions();

			this.Invalidate();
		}

		/// <summary>
		/// 重写为空实现：不擦除背景，背景统一在 OnPaint 中绘制，避免闪烁。
		/// </summary>
		protected override void OnPaintBackground(PaintEventArgs e)
		{
		}

		/// <summary>
		/// 绘制入口：按顺序调用渲染器绘制背景、表盘、刻度、数值、指针、中心盖与玻璃高光。
		/// </summary>
		protected override void OnPaint(PaintEventArgs e)
		{
			// 绘制区域取整个控件客户区
			RectangleF _rc = new RectangleF(0, 0, this.Width, this.Height);
			e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

			// 未指定自定义渲染器：按默认顺序逐层绘制各图形
			if (this.renderer == null)
			{
				CalculateDimensions();
				this.defaultRenderer.DrawBackground(e.Graphics, _rc);
				this.defaultRenderer.DrawBody(e.Graphics, drawRect);
				this.defaultRenderer.DrawThresholds(e.Graphics, drawRect);
                this.defaultRenderer.DrawDivisions(e.Graphics, drawRect);
                this.defaultRenderer.DrawUM(e.Graphics, drawRect);
                this.defaultRenderer.DrawValue(e.Graphics, drawRect);
                this.defaultRenderer.DrawNeedle(e.Graphics, drawRect);
                this.defaultRenderer.DrawNeedleCover(e.Graphics, this.needleCoverRect);
                this.defaultRenderer.DrawGlass(e.Graphics, this.glossyRect);
            }
			else
			{
				// 自定义渲染器返回 false 时回退到默认绘制，保证控件始终完整
				if (this.Renderer.DrawBackground(e.Graphics, _rc) == false)
					this.defaultRenderer.DrawBackground(e.Graphics, _rc);
				if (this.Renderer.DrawBody(e.Graphics, drawRect) == false)
					this.defaultRenderer.DrawBody(e.Graphics, drawRect);
				if (this.Renderer.DrawThresholds(e.Graphics, drawRect) == false)
					this.defaultRenderer.DrawThresholds(e.Graphics, drawRect);
                if (this.Renderer.DrawDivisions(e.Graphics, drawRect) == false)
                    this.defaultRenderer.DrawDivisions(e.Graphics, drawRect);
                if (this.Renderer.DrawUM(e.Graphics, drawRect) == false)
                    this.defaultRenderer.DrawUM(e.Graphics, drawRect);
                if (this.Renderer.DrawValue(e.Graphics, drawRect) == false)
                    this.defaultRenderer.DrawValue(e.Graphics, drawRect);
                if (this.Renderer.DrawNeedle(e.Graphics, drawRect) == false)
                    this.defaultRenderer.DrawNeedle(e.Graphics, drawRect);
                if (this.Renderer.DrawNeedleCover(e.Graphics, this.needleCoverRect) == false)
                    this.defaultRenderer.DrawNeedleCover(e.Graphics, this.needleCoverRect);
                if (this.Renderer.DrawGlass(e.Graphics, this.glossyRect) == false)
                    this.defaultRenderer.DrawGlass(e.Graphics, this.glossyRect);
            }
        }
		#endregion

		#region Virtual functions		
		/// <summary>
		/// 根据控件尺寸计算绘制比例、正方形绘制区域、指针中心、中心装饰盖与玻璃高光区域。
		/// </summary>
		protected virtual void CalculateDimensions()
		{
			// Rectangle
			float x, y, w, h;
			x = 0;
			y = 0;
			w = this.Size.Width;
			h = this.Size.Height;

			// Calculate ratio
			// 绘制比例：以 200px 为基准，取宽高较小者计算缩放系数
			drawRatio = (Math.Min(w, h)) / 200;
			if (drawRatio == 0.0)
				drawRatio = 1;

			// Draw rectangle
			drawRect.X = x;
			drawRect.Y = y;
			drawRect.Width = w - 2;
			drawRect.Height = h - 2;

			// 把绘制区域约束为正方形，保证表盘为正圆
			if (w < h)
				drawRect.Height = w;
			else if (w > h)
				drawRect.Width = h;

			if (drawRect.Width < 10)
				drawRect.Width = 10;
			if (drawRect.Height < 10)
				drawRect.Height = 10;

			// Calculate needle center
			// 指针旋转中心取绘制区域中心
			needleCenter.X = drawRect.X + (drawRect.Width / 2);
			needleCenter.Y = drawRect.Y + (drawRect.Height / 2);

			// Needle cover rect
			// 中心装饰盖：以指针中心为中心、边长 40×比例的矩形
			needleCoverRect.X = needleCenter.X - (20 * drawRatio);
			needleCoverRect.Y = needleCenter.Y - (20 * drawRatio);
			needleCoverRect.Width = 40 * drawRatio;
			needleCoverRect.Height = 40 * drawRatio;

			// Glass effect rect
			// 玻璃高光区域：表盘内部偏上的矩形
			glossyRect.X = drawRect.X + (20 * drawRatio);
			glossyRect.Y = drawRect.Y + (10 * drawRatio);
			glossyRect.Width = drawRect.Width - (40 * drawRatio);
			glossyRect.Height = needleCenter.Y + (30 * drawRatio);
		}
		#endregion
	}

    /// <summary>
    /// Base class for the renderers of the analog meter
    /// 模拟仪表渲染器基类：各绘制步骤拆分为可重写的虚方法，便于自定义皮肤。
    /// </summary>
    public class LBAnalogMeterRenderer
    {
        #region Variables
        /// <summary>
        /// Control to render
        /// </summary>
        private xbdAnalogMeter meter = null;
        #endregion

        #region Properies

        /// <summary>
        /// AnalogMeter
        /// </summary>
        public xbdAnalogMeter AnalogMeter
        {
            set { this.meter = value; }
            get { return this.meter; }
        }
        #endregion

        #region Virtual method
        /// <summary>
        /// Draw the background of the control
        /// 绘制控件背景（填充底色）。
        /// </summary>
        /// <param name="gr"></param>
        /// <param name="rc"></param>
        /// <returns></returns>
        public virtual bool DrawBackground(Graphics gr, RectangleF rc)
        {
            return false;
        }

        /// <summary>
        /// Draw the body of the control
        /// 绘制圆形表盘主体（渐变圆盘）。
        /// </summary>
        /// <param name="Gr"></param>
        /// <param name="rc"></param>
        /// <returns></returns>
        public virtual bool DrawBody(Graphics Gr, RectangleF rc)
        {
            return false;
        }

        /// <summary>
        /// Draw the scale of the control
        /// 绘制主刻度线、副刻度线与刻度数值。
        /// </summary>
        /// <param name="Gr"></param>
        /// <param name="rc"></param>
        /// <returns></returns>
        public virtual bool DrawDivisions(Graphics Gr, RectangleF rc)
        {
            return false;
        }

        /// <summary>
        /// Draw the thresholds 
        /// 绘制报警阈值区间（默认实现不绘制）。
        /// </summary>
        /// <param name="gr"></param>
        /// <param name="rc"></param>
        /// <returns></returns>
        public virtual bool DrawThresholds(Graphics gr, RectangleF rc)
        {
            return false;
        }

        /// <summary>
        /// Drawt the unit measure of the control
        /// 绘制测量单位文本（默认实现不绘制）。
        /// </summary>
        /// <param name="gr"></param>
        /// <param name="rc"></param>
        /// <returns></returns>
        public virtual bool DrawUM(Graphics gr, RectangleF rc)
        {
            return false;
        }

        /// <summary>
        /// Draw the current value in numerical form
        /// 绘制当前值的数字显示（默认实现不绘制）。
        /// </summary>
        /// <param name="gr"></param>
        /// <param name="rc"></param>
        /// <returns></returns>
        public virtual bool DrawValue(Graphics gr, RectangleF rc)
        {
            return false;
        }

        /// <summary>
        /// Draw the needle 
        /// 绘制指针多边形。
        /// </summary>
        /// <param name="Gr"></param>
        /// <param name="rc"></param>
        /// <returns></returns>
        public virtual bool DrawNeedle(Graphics Gr, RectangleF rc)
        {
            return false;
        }

        /// <summary>
        /// Draw the needle cover at the center
        /// 绘制指针中心的装饰圆盖。
        /// </summary>
        /// <param name="Gr"></param>
        /// <param name="rc"></param>
        /// <returns></returns>
        public virtual bool DrawNeedleCover(Graphics Gr, RectangleF rc)
        {
            return false;
        }

        /// <summary>
        /// Draw the glass effect
        /// 绘制表盘玻璃高光效果。
        /// </summary>
        /// <param name="Gr"></param>
        /// <param name="rc"></param>
        /// <returns></returns>
        public virtual bool DrawGlass(Graphics Gr, RectangleF rc)
        {
            return false;
        }
        #endregion
    }



    /// <summary>
    /// Default renderer class for the analog meter
    /// 默认渲染器：实现表盘、刻度、指针、中心盖与玻璃高光的具体绘制。
    /// </summary>
    public class LBDefaultAnalogMeterRenderer : LBAnalogMeterRenderer
    {
        /// <summary>
        /// DrawBackground
        /// </summary>
        /// <param name="gr"></param>
        /// <param name="rc"></param>
        /// <returns></returns>
        public override bool DrawBackground(Graphics gr, RectangleF rc)
        {
            if (this.AnalogMeter == null)
                return false;

            Color c = this.AnalogMeter.BackColor;
            SolidBrush br = new SolidBrush(c);
            Pen pen = new Pen(c);

            Rectangle _rcTmp = new Rectangle(0, 0, this.AnalogMeter.Width, this.AnalogMeter.Height);
            gr.DrawRectangle(pen, _rcTmp);
            gr.FillRectangle(br, rc);

            return true;
        }


        /// <summary>
        /// DrawBody
        /// </summary>
        /// <param name="Gr"></param>
        /// <param name="rc"></param>
        /// <returns></returns>
        public override bool DrawBody(Graphics Gr, RectangleF rc)
        {
            if (this.AnalogMeter == null)
                return false;

            Color bodyColor = this.AnalogMeter.BodyColor;
            Color cDark = LBColorManager.StepColor(bodyColor, 20);

            // 用 45° 线性渐变填充圆形表盘，形成主体明暗过渡
            LinearGradientBrush br1 = new LinearGradientBrush(rc,
                                                               bodyColor,
                                                               cDark,
                                                               45);
            Gr.FillEllipse(br1, rc);

            float drawRatio = this.AnalogMeter.GetDrawRatio();

            RectangleF _rc = rc;
            _rc.X += 3 * drawRatio;
            _rc.Y += 3 * drawRatio;
            _rc.Width -= 6 * drawRatio;
            _rc.Height -= 6 * drawRatio;

            LinearGradientBrush br2 = new LinearGradientBrush(_rc,
                                                               cDark,
                                                               bodyColor,
                                                               45);
            Gr.FillEllipse(br2, _rc);

            return true;
        }

        /// <summary>
        /// DrawThresholds
        /// </summary>
        /// <param name="gr"></param>
        /// <param name="rc"></param>
        /// <returns></returns>
        public override bool DrawThresholds(Graphics gr, RectangleF rc)
        {
            return false;
        }


        /// <summary>
        /// DrawDivisions
        /// </summary>
        /// <param name="Gr"></param>
        /// <param name="rc"></param>
        /// <returns></returns>
        public override bool DrawDivisions(Graphics Gr, RectangleF rc)
        {
            if (this.AnalogMeter == null)
                return false;

            PointF needleCenter = this.AnalogMeter.GetNeedleCenter();
            float startAngle = this.AnalogMeter.GetStartAngle();
            float endAngle = this.AnalogMeter.GetEndAngle();
            float scaleDivisions = this.AnalogMeter.ScaleDivisions;
            float scaleSubDivisions = this.AnalogMeter.ScaleSubDivisions;
            float drawRatio = this.AnalogMeter.GetDrawRatio();
            double minValue = this.AnalogMeter.MinValue;
            double maxValue = this.AnalogMeter.MaxValue;
            Color scaleColor = this.AnalogMeter.ScaleColor;

            float cx = needleCenter.X;
            float cy = needleCenter.Y;
            float w = rc.Width;
            float h = rc.Height;

            // 单根刻度线的角度增量 = 总角度 / ((主刻度数-1) × (副刻度数+1))
            float incr = LBMath.GetRadian((endAngle - startAngle) / ((scaleDivisions - 1) * (scaleSubDivisions + 1)));
            float currentAngle = LBMath.GetRadian(startAngle);
            // 刻度线外圈半径取表盘半径的 92%，留出边缘余量
            float radius = (float)(w / 2 - (w * 0.08));
            float rulerValue = (float)minValue;

            Pen pen = new Pen(scaleColor, (2 * drawRatio));
            SolidBrush br = new SolidBrush(scaleColor);

            PointF ptStart = new PointF(0, 0);
            PointF ptEnd = new PointF(0, 0);
            int n = 0;
            for (; n < scaleDivisions; n++)
            {
                //Draw Thick Line
                ptStart.X = (float)(cx + radius * Math.Cos(currentAngle));
                ptStart.Y = (float)(cy + radius * Math.Sin(currentAngle));
                ptEnd.X = (float)(cx + (radius - w / 20) * Math.Cos(currentAngle));
                ptEnd.Y = (float)(cy + (radius - w / 20) * Math.Sin(currentAngle));
                Gr.DrawLine(pen, ptStart, ptEnd);

                //Draw Strings
                Font font = new Font(this.AnalogMeter.Font.FontFamily, (float)(10.0f * drawRatio));

                float tx = (float)(cx + (radius - (20 * drawRatio)) * Math.Cos(currentAngle));
                float ty = (float)(cy + (radius - (20 * drawRatio)) * Math.Sin(currentAngle));
                double val = Math.Round(rulerValue);
                String str = String.Format("{0,0:D}", (int)val);

                SizeF size = Gr.MeasureString(str, font);
                Gr.DrawString(str,
                                font,
                                br,
                                tx - (float)(size.Width * 0.5),
                                ty - (float)(size.Height * 0.5));

                // 每个主刻度递增 (最大值-最小值)/(主刻度数-1)
                rulerValue += (float)((maxValue - minValue) / (scaleDivisions - 1));

                if (n == scaleDivisions - 1)
                    break;

                if (scaleDivisions <= 0)
                    currentAngle += incr;
                else
                {
                    for (int j = 0; j <= scaleSubDivisions; j++)
                    {
                        currentAngle += incr;
                        ptStart.X = (float)(cx + radius * Math.Cos(currentAngle));
                        ptStart.Y = (float)(cy + radius * Math.Sin(currentAngle));
                        ptEnd.X = (float)(cx + (radius - w / 50) * Math.Cos(currentAngle));
                        ptEnd.Y = (float)(cy + (radius - w / 50) * Math.Sin(currentAngle));
                        Gr.DrawLine(pen, ptStart, ptEnd);
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// DrawUM
        /// </summary>
        /// <param name="gr"></param>
        /// <param name="rc"></param>
        /// <returns></returns>
        public override bool DrawUM(Graphics gr, RectangleF rc)
        {
            return false;
        }

        /// <summary>
        /// DrawValue
        /// </summary>
        /// <param name="gr"></param>
        /// <param name="rc"></param>
        /// <returns></returns>

        public override bool DrawValue(Graphics gr, RectangleF rc)
        {
            return false;
        }

        /// <summary>
        /// DrawNeedle
        /// </summary>
        /// <param name="Gr"></param>
        /// <param name="rc"></param>
        /// <returns></returns>

        public override bool DrawNeedle(Graphics Gr, RectangleF rc)
        {
            if (this.AnalogMeter == null)
                return false;

            float w, h;
            w = rc.Width;
            h = rc.Height;

            double minValue = this.AnalogMeter.MinValue;
            double maxValue = this.AnalogMeter.MaxValue;
            double currValue = this.AnalogMeter.Value;
            float startAngle = this.AnalogMeter.GetStartAngle();
            float endAngle = this.AnalogMeter.GetEndAngle();
            PointF needleCenter = this.AnalogMeter.GetNeedleCenter();

            float radius = (float)(w / 2 - (w * 0.12));
            float val = (float)(maxValue - minValue);

            // 把当前值归一化为 0~100 的百分比
            val = (float)((100 * (currValue - minValue)) / val);
            // 把百分比映射到起止角度区间内
            val = ((endAngle - startAngle) * val) / 100;
            val += startAngle;

            float angle = LBMath.GetRadian(val);

            float cx = needleCenter.X;
            float cy = needleCenter.Y;

            PointF ptStart = new PointF(0, 0);
            PointF ptEnd = new PointF(0, 0);

            GraphicsPath pth1 = new GraphicsPath();

            ptStart.X = cx;
            ptStart.Y = cy;
            // 指针为三段线组成的细长多边形：右侧尾部(+10°)、指针尖、左侧尾部(-10°)
            angle = LBMath.GetRadian(val + 10);
            ptEnd.X = (float)(cx + (w * .09F) * Math.Cos(angle));
            ptEnd.Y = (float)(cy + (w * .09F) * Math.Sin(angle));
            pth1.AddLine(ptStart, ptEnd);

            ptStart = ptEnd;
            angle = LBMath.GetRadian(val);
            ptEnd.X = (float)(cx + radius * Math.Cos(angle));
            ptEnd.Y = (float)(cy + radius * Math.Sin(angle));
            pth1.AddLine(ptStart, ptEnd);

            ptStart = ptEnd;
            angle = LBMath.GetRadian(val - 10);
            ptEnd.X = (float)(cx + (w * .09F) * Math.Cos(angle));
            ptEnd.Y = (float)(cy + (w * .09F) * Math.Sin(angle));
            pth1.AddLine(ptStart, ptEnd);

            pth1.CloseFigure();

            SolidBrush br = new SolidBrush(this.AnalogMeter.NeedleColor);
            Pen pen = new Pen(this.AnalogMeter.NeedleColor);
            Gr.DrawPath(pen, pth1);
            Gr.FillPath(br, pth1);

            return true;
        }

        /// <summary>
        /// DrawNeedleCover
        /// </summary>
        /// <param name="Gr"></param>
        /// <param name="rc"></param>
        /// <returns></returns>
        public override bool DrawNeedleCover(Graphics Gr, RectangleF rc)
        {
            if (this.AnalogMeter == null)
                return false;

            Color clr = this.AnalogMeter.NeedleColor;
            RectangleF _rc = rc;
            float drawRatio = this.AnalogMeter.GetDrawRatio();

            Color clr1 = Color.FromArgb(70, clr);

            // 先画一圈半透明的外扩阴影，再叠加渐变圆盖形成立体感
            _rc.Inflate(5 * drawRatio, 5 * drawRatio);

            SolidBrush brTransp = new SolidBrush(clr1);
            Gr.FillEllipse(brTransp, _rc);

            clr1 = clr;
            Color clr2 = LBColorManager.StepColor(clr, 75);
            LinearGradientBrush br1 = new LinearGradientBrush(rc,
                                                               clr1,
                                                               clr2,
                                                               45);
            Gr.FillEllipse(br1, rc);
            return true;
        }

        /// <summary>
        /// DrawGlass
        /// </summary>
        /// <param name="Gr"></param>
        /// <param name="rc"></param>
        /// <returns></returns>
        public override bool DrawGlass(Graphics Gr, RectangleF rc)
        {
            if (this.AnalogMeter == null)
                return false;

            // 未开启玻璃效果时直接返回，不绘制高光
            if (this.AnalogMeter.ViewGlass == false)
                return true;

            Color clr1 = Color.FromArgb(40, 200, 200, 200);

            Color clr2 = Color.FromArgb(0, 200, 200, 200);
            LinearGradientBrush br1 = new LinearGradientBrush(rc,
                                                               clr1,
                                                               clr2,
                                                               45);
            Gr.FillEllipse(br1, rc);

            return true;
        }
    }

    /// <summary>
    /// LBMath
    /// 数学工具类：提供角度制到弧度制换算。
    /// </summary>
    public class LBMath : Object
    {

        /// <summary>
        /// GetRadian
        /// </summary>
        /// <param name="val"></param>
        /// <returns></returns>
		public static float GetRadian(float val)
		{
			// 角度转弧度：弧度 = 角度 × π / 180
			return (float)(val * Math.PI / 180);
		}
    }

    /// <summary>
    /// Manager for color
    /// 颜色管理工具类：按比例与黑/白混合颜色，生成渐变与高光色。
    /// </summary>
    public class LBColorManager : Object
    {
        /// <summary>
        /// 按 alpha 比例把前景色与背景色混合，并把结果限制在 0~255。
        /// </summary>
        public static double BlendColour(double fg, double bg, double alpha)
        {
            double result = bg + (alpha * (fg - bg));
            if (result < 0.0)
                result = 0.0;
            if (result > 255)
                result = 255;
            return result;
        }

        /// <summary>
        /// 按 alpha（0~200）把颜色向黑色或白色偏移：小于 100 变暗、大于 100 变亮，100 时原样返回。
        /// </summary>
        public static Color StepColor(Color clr, int alpha)
        {
            if (alpha == 100)
                return clr;

            byte a = clr.A;
            byte r = clr.R;
            byte g = clr.G;
            byte b = clr.B;
            float bg = 0;

            int _alpha = Math.Min(alpha, 200);
            _alpha = Math.Max(alpha, 0);
            double ialpha = ((double)(_alpha - 100.0)) / 100.0;

            // ialpha>100 表示向白色混合，否则向黑色混合
            if (ialpha > 100)
            {
                // blend with white
                bg = 255.0F;
                ialpha = 1.0F - ialpha;  // 0 = transparent fg; 1 = opaque fg
            }
            else
            {
                // blend with black
                bg = 0.0F;
                ialpha = 1.0F + ialpha;  // 0 = transparent fg; 1 = opaque fg
            }

            r = (byte)(LBColorManager.BlendColour(r, bg, ialpha));
            g = (byte)(LBColorManager.BlendColour(g, bg, ialpha));
            b = (byte)(LBColorManager.BlendColour(b, bg, ialpha));

            return Color.FromArgb(a, r, g, b);
        }
    };
}
