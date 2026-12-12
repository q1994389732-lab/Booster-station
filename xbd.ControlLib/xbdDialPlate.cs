using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace xbd.ControlLib
{
    /// <summary>
    /// 半圆形刻度盘控件：外环为满量程底色，内环彩色圆弧表示当前值，中间显示刻度数字，
    /// 适合 HMI 面板中作紧凑型模拟量显示（如泵出口压力、流量）。
    /// </summary>
    public partial class xbdDialPlate : UserControl
    {
        /// <summary>
        /// 构造函数：初始化组件，并开启双缓冲、自绘等样式以减少闪烁。
        /// </summary>
        public xbdDialPlate()
        {
            InitializeComponent();
            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            this.SetStyle(ControlStyles.DoubleBuffer, true);
            this.SetStyle(ControlStyles.ResizeRedraw, true);
            this.SetStyle(ControlStyles.Selectable, true);
            this.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            this.SetStyle(ControlStyles.UserPaint, true);



        }

        #region Public Member

        private Color leftColor = Color.FromArgb(36, 184, 196);
        /// <summary>
        /// 获取或设置外环左半部分（已达到部分）及内环进度弧的颜色，默认青蓝色。
        /// </summary>
        [Browsable(true), Category("自定义属性"), Description("外环左边颜色")]
        public Color LeftColor
        {
            get { return leftColor; }
            set
            {
                leftColor = value;

                this.Invalidate();
            }
        }


        private Color rightColor = Color.FromArgb(187, 187, 187);
        /// <summary>
        /// 获取或设置外环右半部分（未达到部分）的颜色，默认灰色。
        /// </summary>
        [Browsable(true), Category("自定义属性"), Description("外环右边颜色")]
        public Color RightColor
        {
            get { return rightColor; }
            set
            {
                rightColor = value;
                this.Invalidate();
            }
        }

        private Color textColor = Color.FromArgb(187, 187, 187);
        /// <summary>
        /// 获取或设置刻度数字的颜色。
        /// </summary>
        [Browsable(true), Category("自定义属性"), Description("字体颜色")]
        public Color TextColor
        {
            get { return textColor; }
            set
            {
                textColor = value;
                this.Invalidate();
            }
        }


        private float leftAngle = 120.0f;
        /// <summary>
        /// 获取或设置外环左半部分所占的角度（度），左半段用 LeftColor 绘制，其余用 RightColor。
        /// </summary>
        [Browsable(true), Category("自定义属性"), Description("左半部分的角度")]
        public float LeftAngle
        {
            get { return leftAngle; }
            set
            {
                leftAngle = value;
                this.Invalidate();
            }
        }

        private float inScale = 0.5f;
        /// <summary>
        /// 获取或设置内环直径占控件宽度的比例（0~1.0），值越大内环越大。
        /// </summary>
        [Browsable(true), Category("自定义属性"), Description("内环圆占的比例，设置要小于1.0")]
        public float InScale
        {
            get { return inScale; }
            set
            {
                if (value <= 1.0)
                {
                    inScale = value;
                    this.Invalidate();
                }
            }
        }

        private float textScale = 0.85f;
        /// <summary>
        /// 获取或设置刻度数字所在圆的直径占控件宽度的比例（0~1.0）。
        /// </summary>
        [Browsable(true), Category("自定义属性"), Description("文本圆占的比例，设置要小于1.0")]
        public float TextScale
        {
            get { return textScale; }
            set
            {
                if (value <= 1.0)
                {
                    textScale = value;
                    this.Invalidate();
                }
            }
        }

        private float textshowScale = 0.8f;
        /// <summary>
        /// 获取或设置中心实时数值的垂直位置比例（0~1.0），值越小越靠上。
        /// </summary>
        [Browsable(true), Category("自定义属性"), Description("文本显示高度占的比例，设置要小于1.0，值越小越靠上")]
        public float TextshowScale
        {
            get { return textshowScale; }
            set
            {
                if (value <= 1.0)
                {
                    textshowScale = value;
                    this.Invalidate();
                }
            }
        }

        private float range = 160.0f;
        /// <summary>
        /// 获取或设置仪表满量程值，刻度数字按 0~Range 平均分成 6 段。
        /// </summary>
        [Browsable(true), Category("自定义属性"), Description("仪表对应量程")]
        public float Range
        {
            get { return range; }
            set
            {
                range = value;
                this.Invalidate();
            }
        }


        private int inThickness = 16;
        /// <summary>
        /// 获取或设置内环（当前值圆弧）的线宽（px）。
        /// </summary>
        [Browsable(true), Category("自定义属性"), Description("内环宽度")]
        public int InThickness
        {
            get { return inThickness; }
            set
            {
                inThickness = value;
                this.Invalidate();
            }
        }

        private int outThickness = 8;
        /// <summary>
        /// 获取或设置外环（满量程圆弧）的线宽（px）。
        /// </summary>
        [Browsable(true), Category("自定义属性"), Description("外环宽度")]
        public int OutThickness
        {
            get { return outThickness; }
            set
            {
                outThickness = value;
                this.Invalidate();
            }
        }

        private float currentValue = 100.0f;
        /// <summary>
        /// 获取或设置当前显示的数值，用于换算内环圆弧的扫过角度。
        /// </summary>
        [Browsable(true), Category("自定义属性"), Description("显示数值")]
        public float CurrentValue
        {
            get { return currentValue; }
            set
            {
                currentValue = value;
                this.Invalidate();
            }
        }


        private Font scaleFont = new Font(new FontFamily("微软雅黑"), 8.0f);
        /// <summary>
        /// 获取或设置刻度数字使用的字体，默认微软雅黑 8pt。
        /// </summary>
        [Browsable(true), Category("自定义属性"), Description("刻度字体")]
        public Font ScaleFont
        {
            get { return scaleFont; }
            set
            {
                scaleFont = value;
                this.Invalidate();
            }
        }

        private Font showFont = new Font(new FontFamily("微软雅黑"), 12.0f, FontStyle.Bold);
        /// <summary>
        /// 获取或设置中心实时数值使用的字体，默认微软雅黑 12pt 加粗。
        /// </summary>
        [Browsable(true), Category("自定义属性"), Description("显示字体")]
        public Font ShowFont
        {
            get { return showFont; }
            set
            {
                showFont = value;
                this.Invalidate();
            }
        }

        private bool textShow = true;
        /// <summary>
        /// 获取或设置是否显示中心实时数值。
        /// </summary>
        [Browsable(true), Category("自定义属性"), Description("是否显示实时数值")]
        public bool TextShow
        {
            get { return textShow; }
            set
            {
                textShow = value;
                this.Invalidate();
            }
        }

        private Color textShowColor = Color.FromArgb(36, 184, 196);
        /// <summary>
        /// 获取或设置中心实时数值的字体颜色。
        /// </summary>
        [Browsable(true), Category("自定义属性"), Description("实时数值显示字体颜色")]
        public Color TextShowColor
        {
            get { return textShowColor; }
            set
            {
                textShowColor = value;
                this.Invalidate();
            }
        }

        #endregion

        #region Public Field

        Graphics g;

        int width;

        int height;

        Pen p;

        SolidBrush sb;

        #endregion


        #region Invalidate
        /// <summary>
        /// 绘制控件：依次绘制外环（左右两段）、刻度线、刻度数字、内环当前值圆弧和中心实时数值。
        /// </summary>
        /// <param name="e">绘图参数，包含 Graphics 对象。</param>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;

            width = this.Width;
            height = this.Height;

            if (this.width <= 20 || this.height <= 20)
            {
                // 控件过小不绘制，避免出现异常图形
                return;
            }

            if (this.height < this.width * 0.5f)
            {
                // 高度不足半个宽度，半圆表盘放不下，直接跳过绘制
                return;
            }

            //画外环
            // 外环矩形：四周各留 10px，直径 = 控件宽度 - 20
            p = new Pen(leftColor, outThickness);

            // 从左端(-180°)开始，按 LeftAngle 绘制左半段（已达到部分）
            g.DrawArc(p, new RectangleF(10, 10, this.width - 20, this.width - 20), -180.0f, leftAngle);

            p = new Pen(rightColor, outThickness);

            // 接着左半段终点继续绘制剩余角度（180°-LeftAngle），作为未达到部分
            g.DrawArc(p, new RectangleF(10, 10, this.width - 20, this.width - 20), -180.0f + leftAngle, 180.0f - leftAngle);

            //画刻度
            // 坐标原点移到表盘圆心，再旋转 -90° 使 0° 指向正上方
            g.TranslateTransform(this.width * 0.5f, this.width * 0.5f);

            g.RotateTransform(-90.0f);

            for (int i = 0; i < 7; i++)
            {
                // 0~180° 均分 6 段，每段 30°；超过 LeftAngle 的刻度用右侧颜色
                if (30.0 * i > leftAngle)
                {
                    sb = new SolidBrush(rightColor);
                }
                else
                {
                    sb = new SolidBrush(leftColor);
                }
                // 在半径末端画一根 6x12 的矩形刻度，然后顺时针旋转 30° 画下一根
                g.FillRectangle(sb, new RectangleF(-3.0f, this.width * 0.5f * (-1) + 4.5f, 6.0f, 12.0f));
                g.RotateTransform(30.0f);
            }

            //画刻度值
            //30+180.0
            // 先把刻度线循环累计的 210° 旋转复位，再转 90° 回到数学坐标系
            g.RotateTransform(-210.0f);

            g.RotateTransform(90.0f);

            for (int i = 0; i < 7; i++)
            {
                // 第 i 个刻度数字的方向角：从 -180° 起每格 30°
                float angle = -180.0f + i * 30.0f;

                // 极坐标转直角坐标：单位圆上的 cos/sin 分量
                Double x1 = Math.Cos(angle * Math.PI / 180);
                Double y1 = Math.Sin(angle * Math.PI / 180);
                string val = (range / 6 * i).ToString();

                // 刻度数字所在半径 = 控件宽度 * TextScale * 0.5
                float x = Convert.ToSingle((this.width) * textScale * x1 * 0.5f);
                float y = Convert.ToSingle((this.width) * textScale * y1 * 0.5f);
                StringFormat sf = new StringFormat();
                if (i == 3)
                {
                    // 正中间的刻度数字：向左偏移 30px 并水平居中
                    x = x - 30;
                    sf.Alignment = StringAlignment.Center; //居中
                }
                else if (i > 3)
                {
                    // 右半边的刻度数字：向左偏移 60px 并右对齐，避免超出控件
                    x = x - 60;
                    sf.Alignment = StringAlignment.Far; //居中
                }
                else if (i < 3)
                {
                    // 左半边的刻度数字：左对齐
                    sf.Alignment = StringAlignment.Near; //居中
                }

                RectangleF rec = new RectangleF(x, y,60, 20);
              
                if (range % 6 == 0)
                {
                    // 量程能被 6 整除时显示整数
                    g.DrawString((range / 6 * i).ToString("f0"), scaleFont, new SolidBrush(textColor), rec, sf);
                }
                else
                {
                    // 否则保留一位小数
                    g.DrawString((range / 6 * i).ToString("f1"), scaleFont, new SolidBrush(textColor), rec, sf);
                }
            }

            //画实际值
            p = new Pen(leftColor, inThickness);

            // 内环圆弧扫过角度 = 当前值 / 满量程 * 180°
            float sweepangle = currentValue / range * 180.0f;

            // 内环矩形以圆心为中心、边长 = 控件宽度 * InScale
            float xx = this.width * inScale * -0.5f;

            float yy = this.width * inScale * -0.5f;

            g.DrawArc(p, new RectangleF(xx, yy, this.width * inScale, this.width * inScale), -180.0f, sweepangle);


            if (textShow)
            {
                // 在中心偏下位置居中显示当前值
                StringFormat sf = new StringFormat();
                sf.Alignment = StringAlignment.Center; //居中

                g.DrawString(currentValue.ToString(), showFont, new SolidBrush(textShowColor), new RectangleF(this.width * (0.5f) * (-1.0f), (this.height * textshowScale - this.width * 0.5f), this.width, this.height *(1.0f - textshowScale)), sf);

            }
        }
        #endregion
    }
}
