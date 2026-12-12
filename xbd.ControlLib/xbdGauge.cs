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
using System.Threading;
using System.Drawing.Text;

namespace xbd.ControlLib
{
    /// <summary>
    /// 圆形指针式仪表控件：以刻度盘、大小刻度和指针显示模拟量（如压力、液位、温度），
    /// 并可在量程上绘制报警弧段。常用于 HMI 主界面直观显示现场测量值。
    /// </summary>
    public partial class xbdGauge : UserControl
    {
        /// <summary>
        /// 构造函数：初始化组件、创建用于文本居中的 StringFormat，并开启双缓冲等绘制样式。
        /// </summary>
        public xbdGauge()
        {
            InitializeComponent();

            // 中心对齐的字符串格式，用于绘制刻度数字和中心数值
            sf = new StringFormat();
            sf.LineAlignment = StringAlignment.Center;
            sf.Alignment = StringAlignment.Center;

            //设置控件样式
            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            this.SetStyle(ControlStyles.DoubleBuffer, true);
            this.SetStyle(ControlStyles.ResizeRedraw, true);
            this.SetStyle(ControlStyles.Selectable, true);
            this.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            this.SetStyle(ControlStyles.UserPaint, true);
        }


        #region Field

        private Graphics graphics;

        private StringFormat sf;

        #endregion

        #region Property

        private Color gaugeColor = Color.Green;
        /// <summary>
        /// 设置或获取表盘外框颜色，同时用于刻度线与大刻度块的绘制，默认绿色。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("设置或获取仪表盘的外框颜色")]
        public Color GaugeColor
        {
            get { return gaugeColor; }
            set
            {
                gaugeColor = value;
                this.Invalidate();
            }
        }

        private Color pointerColor = Color.Green;
        /// <summary>
        /// 获取或设置指针颜色，同时用于指针中心圆点，默认绿色。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("获取或设置仪表盘指针颜色")]
        public Color PointerColor
        {
            get
            {
                return this.pointerColor;
            }
            set
            {
                this.pointerColor = value;
                this.Invalidate();
            }
        }

        private float rangeMin = 0.0f;
        /// <summary>
        /// 获取或设置量程最小值（默认 0.0），与 RangeMax 共同决定刻度数值范围。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("获取或设置量程最小值")]
        public float RangeMin
        {
            get
            {
                return rangeMin;
            }
            set
            {
                this.rangeMin = value;
                this.Invalidate();
            }
        }


        private float rangeMax = 100.0f;
        /// <summary>
        /// 获取或设置量程最大值（默认 100.0）。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("获取或设置量程最大值")]
        public float RangeMax
        {
            get
            {
                return rangeMax;
            }
            set
            {
                this.rangeMax = value;
                this.Invalidate();
            }
        }


        private float currentValue = 0.0f;
        /// <summary>
        /// 获取或设置当前测量值，绘制时超出量程会自动钳位到量程边界（0~100 之类按实际量程）。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("获取或设置当前值")]
        public float CurrentValue
        {
            get
            {
                return currentValue;
            }
            set
            {
                this.currentValue = value;

                this.Invalidate();
            }
        }


        private float rangeAlarmMin = 20.0f;
        /// <summary>
        /// 获取或设置报警下限，落在量程内时会在表盘左下侧绘制虚线报警弧。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("获取或设置报警最小值")]
        public float RangeAlarmMin
        {
            get
            {
                return rangeAlarmMin;
            }
            set
            {
                this.rangeAlarmMin = value;
                this.Invalidate();
            }
        }


        private float rangeAlarmMax = 80.0f;
        /// <summary>
        /// 获取或设置报警上限，落在量程内时会在表盘右下侧绘制虚线报警弧。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("获取或设置报警最大值")]
        public float RangeAlarmMax
        {
            get
            {
                return rangeAlarmMax;
            }
            set
            {
                this.rangeAlarmMax = value;
                this.Invalidate();
            }
        }

        /// <summary>
        /// 单位文本（如 bar、MPa、℃），显示在中心当前值后面。
        /// </summary>
        public string unitText = "";
        /// <summary>
        /// 单位文本（如 bar、MPa、℃），显示在中心当前值后面。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("单位")]
        public string UnitText
        {
            get
            {
                return this.unitText;
            }
            set
            {
                this.unitText = value;
                this.Invalidate();
            }
        }



        private int bigScaleCount = 4;
        /// <summary>
        /// 获取或设置大刻度分段数量（1~100），决定粗刻度块与刻度数字的个数。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("获取或设置大刻度分段数量，1-100之间")]
        public int BigScaleCount
        {
            get
            {
                return bigScaleCount;
            }
            set
            {
                this.bigScaleCount = value;
                this.Invalidate();
            }
        }

        private int smallScaleCount = 10;
        /// <summary>
        /// 获取或设置每个大刻度内的小刻度分段数量（1~100），决定细刻度线的疏密。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("获取或设置小刻度分段数量，1-100之间")]
        public int SmallScaleCount
        {
            get
            {
                return smallScaleCount;
            }
            set
            {
                this.smallScaleCount = value;
                this.Invalidate();
            }
        }


        private bool isAllowFullCircle = false;
        /// <summary>
        /// 获取或设置是否允许绘制完整圆形表盘：false 为半圆/扇形表盘，true 为整圆表盘。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("是否允许完整圆形")]
        public bool IsAllowFullCircle
        {
            get
            {
                return this.isAllowFullCircle;
            }
            set
            {
                this.isAllowFullCircle = value;
                base.Invalidate();
            }
        }


        private Color textColor = Color.Black;
        /// <summary>
        /// 文本颜色，用于绘制刻度数字与中心数值。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("文本颜色")]
        public Color TextColor
        {
            get
            {
                return this.textColor;
            }
            set
            {
                this.textColor = value;
                base.Invalidate();
            }
        }


        private Color alarmColor = Color.Red;
        /// <summary>
        /// 报警颜色，用于绘制量程上的虚线报警弧。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("报警颜色")]
        public Color AlarmColor
        {
            get
            {
                return this.alarmColor;
            }
            set
            {
                this.alarmColor = value;
                this.Invalidate();
            }
        }


        private int pointerRadius = 5;
        /// <summary>
        /// 指针半径（px），即指针根部中心圆点的半径，同时决定指针尾部宽度。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("指针半径")]
        public int PointerRadius
        {
            get
            {
                return pointerRadius;
            }
            set
            {
                this.pointerRadius = value;
                this.Invalidate();
            }
        }


        private int topGap = 10;
        /// <summary>
        /// 上方间隙（px），表盘顶部与控件边缘的距离。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("上方间隙")]
        public int TopGap
        {
            get
            {
                return topGap;
            }
            set
            {
                this.topGap = value;
                this.Invalidate();
            }
        }

        private int leftGap = 10;
        /// <summary>
        /// 左方间隙（px），表盘左右两侧与控件边缘的距离。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("左方间隙")]
        public int LeftGap
        {
            get
            {
                return leftGap;
            }
            set
            {
                this.leftGap = value;
                this.Invalidate();
            }
        }

        private int scaleGap = 30;
        /// <summary>
        /// 刻度值间隙（px），刻度数字与刻度线之间的径向距离。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("刻度值间隙")]
        public int ScaleGap
        {
            get
            {
                return scaleGap;
            }
            set
            {
                this.scaleGap = value;
                this.Invalidate();
            }
        }

        private int textGap = 50;
        /// <summary>
        /// 文本间隙（px），中心当前值文本距圆心的距离。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("文本间隙")]
        public int TextGap
        {
            get
            {
                return textGap;
            }
            set
            {
                this.textGap = value;
                this.Invalidate();
            }
        }

        private int scaleWidth = 200;
        /// <summary>
        /// 刻度值宽度（px），绘制刻度数字所用矩形的宽度。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("刻度值宽度")]
        public int ScaleWidth
        {
            get
            {
                return scaleWidth;
            }
            set
            {
                this.scaleWidth = value;
                this.Invalidate();
            }
        }


        private int scaleHeight = 80;
        /// <summary>
        /// 刻度值高度（px），绘制刻度数字所用矩形的高度。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("刻度值高度")]
        public int ScaleHeight
        {
            get
            {
                return scaleHeight;
            }
            set
            {
                this.scaleHeight = value;
                this.Invalidate();
            }
        }

        /// <summary>
        /// 是否在表盘中心显示当前值文本（含单位）。
        /// </summary>
        public bool isTextVisible = false;
        /// <summary>
        /// 获取或设置是否在表盘中心显示当前值文本（含单位）。
        /// </summary>
        [Browsable(true)]
        [Category("自定义属性")]
        [Description("指针直径")]
        public bool IsTextVisible
        {
            get
            {
                return this.isTextVisible;
            }
            set
            {
                this.isTextVisible = value;
                this.Invalidate();
            }
        }


        #endregion

        #region Method

        /// <summary>
        /// 判断 a 除以 b 的结果是否为有限小数（用于决定刻度数字保留 0 位还是 1 位小数）。
        /// </summary>
        /// <param name="a">被除数，通常为量程跨度。</param>
        /// <param name="b">除数，通常为大刻度分段数。</param>
        /// <returns>true 表示相除结果含小数，需要按一位小数显示。</returns>
        private bool IsDivExactly(float a, float b)
        {
            double result = a / b;

            return (result * 1000).ToString().Contains(".");
        }


        /// <summary>
        /// 根据控件尺寸与量程配置计算表盘的圆心、半径，以及两侧被裁掉部分对应的角度，
        /// 供 OnPaint 中做坐标变换与刻度布局使用。
        /// </summary>
        /// <returns>表盘几何参数；控件尺寸过小时返回 null。</returns>
        private Result GetResult()
        {
            //排除特殊情况
            if (this.Height <= 2 * this.topGap)
            {
                return null;
            }
            if (this.Width <= 2 * this.leftGap)
            {
                return null;
            }

            Result result = new Result();

            if (this.isAllowFullCircle == false)
            {
                //获取到圆的半径
                // 半圆表盘：半径 = 控件高度 - 上下留白，圆心位于底边中点上方 topGap 处
                result.Radius = this.Height - 2 * this.topGap;

                if (this.Width >= this.leftGap * 2 + result.Radius * 2)
                {
                    // 宽度足够容纳整个半圆，两侧无裁切
                    result.Angle = 0.0f;
                }
                else
                {
                    // 宽度不足：用 acos(半宽/半径) 求出被裁掉部分对应的圆心角（弧度转角度）
                    result.Angle = Convert.ToSingle(Math.Acos((this.Width - 2 * leftGap) * 0.5f / result.Radius) * 180.0 / Math.PI);
                }

                result.Center = new Point(this.Width / 2, this.Height - this.topGap);

            }
            else
            {
                // 整圆表盘：半径先按宽度的一半计算
                result.Radius = (this.Width - 2 * leftGap) / 2;

                if (this.Height < result.Radius + 2 * topGap)
                {
                    // 高度不足：改由高度决定半径，只保留上半圆
                    result.Radius = this.Height - 2 * topGap;
                    result.Angle = 0.0f;
                    result.Center = new Point(this.Width / 2, this.Height - this.topGap);
                }
                else
                {
                    // 圆心可上移的距离，最多不超过半径；asin(偏移/半径) 换算成两侧裁切角度（弧度转角度）
                    int num = this.Height - 2 * topGap - result.Radius;

                    if (num > result.Radius)
                    {
                        num = result.Radius;
                    }

                    result.Angle = Convert.ToSingle(Math.Asin(num / result.Radius) * 180.0 / Math.PI);
                    result.Center = new Point(this.Width / 2, result.Radius + topGap);
                }
            }
            return result;
        }



        #endregion

        #region Override

        /// <summary>
        /// 绘制表盘：依次绘制大/小刻度、刻度数字、中心数值、指针与报警弧。
        /// </summary>
        /// <param name="e">绘图参数。</param>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // 获取绘图对象并设置高质量文本渲染与抗锯齿，保证表盘线条平滑
            graphics = e.Graphics;

            graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;

            Result result = GetResult();

            if (result != null)
            {
                //变换矩阵
                // 把绘图原点平移到表盘圆心，后续所有坐标都以圆心为基准
                graphics.TranslateTransform(result.Center.X, result.Center.Y);
                //旋转矩阵
                // 再旋转 -90°+Angle，使表盘起始刻度（量程最小值）指向左下方
                graphics.RotateTransform(-90 + result.Angle);

                //先画大刻度

                // 每个大刻度所占的角度 = 表盘可用总角度(180°-两侧裁切) / 大刻度分段数
                float transangle = (180.0f - 2 * result.Angle) / this.bigScaleCount;

                for (int i = 0; i <= this.bigScaleCount; i++)
                {
                    // 根据半径自适应调整大刻度块的宽高，表盘越大刻度块越粗
                    int polygonWidth = result.Radius > 200 ? 6 : 4;
                    int polygonHeight = result.Radius > 200 ? 12 : 8;

                    PointF[] point = new PointF[] {
                    //第一个点
                    // 大刻度块为一个五边形：以半径末端为顶点，向圆心方向延伸 2 倍高度
                    new PointF(polygonWidth*0.5f*(-1),result.Radius*(-1)),
                    new PointF(polygonWidth*0.5f,result.Radius*(-1)),
                    new PointF(polygonWidth*0.5f,result.Radius*(-1)+polygonHeight),
                    new PointF(0,result.Radius*(-1)+2*polygonHeight),
                    new PointF(polygonWidth*0.5f*(-1),result.Radius*(-1)+polygonHeight),
                    new PointF(polygonWidth*0.5f*(-1),result.Radius*(-1)),
                    };

                    graphics.FillPolygon(new SolidBrush(gaugeColor), point);

                    //再画小刻度
                    for (int j = 0; j < this.smallScaleCount; j++)
                    {
                        // 每画一根小刻度就旋转一个小刻度角度
                        graphics.RotateTransform(transangle / this.smallScaleCount);

                        using (Pen pen = new Pen(gaugeColor, (this.Width > 300) ? 3.0f : 2.0f))
                        {
                            if (i != this.bigScaleCount && j != this.smallScaleCount)
                            {
                                // 从外圆向圆心方向画一段长度 6px 的短线作为小刻度
                                graphics.DrawLine(pen, 0, result.Radius * (-1), 0, result.Radius * (-1) + 6);
                            }
                        }
                    }
                }

                //角度归零
                // 画小刻度时累计旋转了一个大刻度的角度，这里先反向旋转回去，再复位的起始角
                graphics.RotateTransform(transangle * (-1));
                graphics.RotateTransform(result.Angle);
                graphics.RotateTransform(-90.0f);

                //绘制刻度值

                for (int k = 0; k <= this.bigScaleCount; k++)
                {
                    //数值
                    // 按比例插值：第 k 个刻度的数值 = (上限-下限)/分段数 * k + 下限
                    double textvalue = (this.rangeMax - this.rangeMin) / this.bigScaleCount * k + this.rangeMin;

                    //角度
                    // 第 k 个刻度对应的方向角（以圆心为原点、角度制）
                    double textangle = (-1) * (180.0 - 2 * result.Angle) / this.bigScaleCount * k + 180.0f - result.Angle;

                    ////顶点
                    // 极坐标转直角坐标：x = R*cos(θ)，y = -R*sin(θ)，R 为刻度数字所在半径
                    PointF pointF = new PointF(Convert.ToSingle((result.Radius - this.scaleGap) * Math.Cos(textangle / 180.0 * Math.PI)), Convert.ToSingle((-1) * (result.Radius - this.scaleGap) * Math.Sin(textangle / 180.0 * Math.PI)));

                    if (IsDivExactly(this.rangeMax - this.rangeMin, this.bigScaleCount))
                    {
                        // 量程不能被分段数整除时保留一位小数显示
                        graphics.DrawString(textvalue.ToString("f1"), this.Font, new SolidBrush(this.textColor), new RectangleF(pointF.X - this.scaleWidth * 0.5f, pointF.Y - this.scaleHeight * 0.5f, (float)this.scaleWidth, (float)this.scaleHeight), this.sf);
                    }
                    else
                    {
                        // 能整除时直接显示整数
                        graphics.DrawString(textvalue.ToString(), this.Font, new SolidBrush(this.textColor), new RectangleF(pointF.X - this.scaleWidth * 0.5f, pointF.Y - this.scaleHeight * 0.5f, (float)this.scaleWidth, (float)this.scaleHeight), this.sf);
                    }
                }

                Rectangle rec;
                // 当前值钳位到量程范围内，避免指针转到表盘之外
                float value = currentValue >= this.rangeMax ? this.rangeMax : currentValue <= this.rangeMin ? this.rangeMin : currentValue;
                if (isTextVisible)
                {
                    // 在圆心上方按 TextGap 距离居中显示“当前值 + 单位”
                    rec = new Rectangle(-100, (result.Radius - textGap) * (-1), 200, this.Font.Height);

                    graphics.DrawString(value.ToString() + " " + this.unitText, this.Font, new SolidBrush(textColor), rec, this.sf);
                }

                //绘制原点

                // 以圆心为中心画一个直径 2*PointerRadius 的指针轴心圆点
                graphics.FillEllipse(new SolidBrush(pointerColor), new Rectangle(pointerRadius * (-1), pointerRadius * (-1), 2 * pointerRadius, 2 * pointerRadius));

                //角度旋转
                // 先回到起始角位置
                graphics.RotateTransform(-90 + result.Angle);

                // 指针转角 = 表盘总角度 / 量程跨度 * (当前值 - 量程下限)
                graphics.RotateTransform((180.0f - 2 * result.Angle) / (this.rangeMax - rangeMin) * (value - rangeMin));


                // 指针为菱形多边形：以圆心为底，半径末端为尖，两侧为指针根部宽度
                Point[] points = new Point[]
                    {
                    new Point(this.pointerRadius,0),
                    new Point( this.pointerRadius/2<1?1:  this.pointerRadius/2,-result.Radius+20),
                    new Point(0,result.Radius*(-1)),
                    new Point(( this.pointerRadius/2<1?1:  this.pointerRadius/2)*(-1),-result.Radius+20),
                    new Point(this.pointerRadius*(-1),0),
                    new Point(this.pointerRadius,0),
                    };

                graphics.FillPolygon(new SolidBrush(pointerColor), points);


                //绘制报警

                //角度恢复
                // 先把指针旋转角度反向还原，回到表盘起始角
                graphics.RotateTransform(90 - result.Angle);

                graphics.RotateTransform((180.0f - 2 * result.Angle) / (this.rangeMax - rangeMin) * (value - rangeMin) * (-1.0f));

                //确定矩形
                // 报警弧所用矩形比表盘半径略大 5px，使虚线圈位于刻度外侧
                rec = new Rectangle(-result.Radius - 5, -result.Radius - 5, result.Radius * 2 + 10, result.Radius * 2 + 10);

                // 报警弧画笔：3px 宽、自定义虚线（5 实 1 空）
                Pen alarmPen = new Pen(this.alarmColor, 3.0f);
                alarmPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Custom;
                alarmPen.DashPattern = new float[] { 5.0f, 1.0f };


                //先画左边的
                // 报警下限位于量程内时，从起始角开始按比例画出下限对应的报警弧
                if (this.rangeAlarmMin > this.rangeMin && this.rangeAlarmMin < this.rangeMax)
                {
                    graphics.DrawArc(alarmPen, rec, result.Angle - 180.0f, (180.0f - 2 * result.Angle) / (this.rangeMax - rangeMin) * (this.rangeAlarmMin - rangeMin));
                }

                if (this.rangeAlarmMax > this.rangeMin && this.rangeAlarmMax < this.rangeMax)
                {
                    // 报警上限位于量程内时，从上限对应角度画到量程终点（负扫过角表示逆时针）
                    float end = -result.Angle;

                    float sweep = (this.rangeMax - this.rangeAlarmMax) / (this.rangeMax - this.rangeMin) * (180.0f - 2 * result.Angle);

                    graphics.DrawArc(alarmPen, rec, end, -sweep);

                }

                graphics.ResetTransform();


            }
        }
        #endregion

        #region Event

        #endregion

    }

    /// <summary>
    /// 表盘几何参数计算结果：绘制表盘所需的圆心、半径与两侧留白对应的角度。
    /// </summary>
    public class Result
    {
        /// <summary>
        /// 表盘圆心坐标。
        /// </summary>
        //中心点
        public Point Center { get; set; }

        /// <summary>
        /// 表盘半径（px）。
        /// </summary>
        //半径
        public int Radius { get; set; }

        /// <summary>
        /// 表盘两侧被裁掉部分对应的圆心角（度）。
        /// </summary>
        //角度
        public float Angle { get; set; }
    }
}
