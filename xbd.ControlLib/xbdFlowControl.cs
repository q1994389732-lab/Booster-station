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
using System.Drawing.Text;

namespace xbd.ControlLib
{

    /// <summary>
    /// 管道端点朝向枚举：Up/Down/Left/Right 表示端点向对应方向弯折，None 表示直通。
    /// </summary>
    public enum PipeTurnDirection
    {
        Up = 1,
        Down,
        Left,
        Right,
        None
    }

    /// <summary>
    /// 方向样式枚举：Horizontal 为横向，Vertical 为纵向。
    /// </summary>
    public enum DirectionStyle
    {
        Horizontal = 1,
        Vertical
    }
    /// <summary>
    /// 管道流动指示控件：绘制带渐变高光的管道，并以循环流动的虚线表示介质流向，
    /// 支持横向/纵向、两端弯头朝向与流动速度设置。常用于 HMI 工艺流程图表示管路内介质流动。
    /// </summary>
    public partial class xbdFlowControl : UserControl
    {
        /// <summary>
        /// 构造函数：初始化组件并开启双缓冲，创建 50ms 定时器用于驱动流动动画。
        /// </summary>
        public xbdFlowControl()
        {
            InitializeComponent();

            base.SetStyle(ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            base.SetStyle(ControlStyles.ResizeRedraw, true);
            base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            this.timer = new Timer();
            this.timer.Interval = 50;
            this.timer.Tick += new EventHandler(this.Timer_Tick);
        }

        private Timer timer = null;


        /// <summary>
        /// 定时器回调：按 MoveSpeed 偏移虚线起点，超过一个周期后归零，形成循环流动。
        /// </summary>
        private void Timer_Tick(object sender, EventArgs e)
        {
            // 每 50ms 把虚线偏移量推进 MoveSpeed 像素
            this.startOffset -= this.moveSpeed;
            // 偏移超过一个虚线周期后归零，保证动画首尾衔接
            if (this.startOffset <= (this.pipeLineLength + this.pipeLineGap )* (-1.0f) || this.startOffset >= (this.pipeLineLength+this.pipeLineGap))
            {
                this.startOffset = 0f;
            }
            this.Invalidate();
        }

        private DirectionStyle pipeLineStyle = DirectionStyle.Horizontal;

        private Pen edgePen = new Pen(Color.DimGray, 1f);

        private float startOffset = 0f;


        private int pipeLineLength =2;
        /// <summary>
        /// 获取或设置流动条（每段虚线）的长度，默认 2。
        /// </summary>
        [Browsable(true), Category("自定义属性"), Description("获取或设置流动条长度")]
        public int PipeLineLength
        {
            get { return pipeLineLength; }
            set
            {
                pipeLineLength = value;
                this.Invalidate();
            }
        }

        private int pipeLineGap = 2;
        /// <summary>
        /// 获取或设置相邻流动条之间的间隙长度，默认 2。
        /// </summary>
        [Browsable(true), Category("自定义属性"), Description("获取或设置流动条间隙长度")]
        public int PipeLineGap
        {
            get { return pipeLineGap; }
            set
            {
                pipeLineGap = value;
                this.Invalidate();
            }
        }

        private int pipeLineWidth = 5;
        /// <summary>
        /// 获取或设置流动线的宽度（px），默认 5。
        /// </summary>
        [Browsable(true), Category("自定义属性"), Description("获取或设置流动条宽度")]
        public int PipeLineWidth
        {
            get { return pipeLineWidth; }
            set
            {
                pipeLineWidth = value;
                this.Invalidate();
            }
        }

        private Color colorPipeLineCenter = Color.DodgerBlue;
        /// <summary>
        /// 获取或设置流动线的颜色（介质颜色），默认 DodgerBlue。
        /// </summary>
        [Browsable(true), Category("自定义属性"), Description("获取或设置管道控件的流动颜色")]
        public Color ColorPipeLineCenter
        {
            get { return colorPipeLineCenter; }
            set
            {
                colorPipeLineCenter = value;
                this.Invalidate();
            }
        }


        /// <summary>
        /// 获取或设置控件背景色。
        /// </summary>
        [Browsable(true), Category("自定义属性"), Description("获取或设置控件的背景色"), EditorBrowsable(EditorBrowsableState.Always)]
        public override Color BackColor
        {
            get
            {
                return base.BackColor;
            }
            set
            {
                base.BackColor = value;
                base.Invalidate();
            }
        }

        private Color edgeColor = Color.DimGray;
        /// <summary>
        /// 获取或设置管道边缘（轮廓）颜色。
        /// </summary>
        [Browsable(true), Category("自定义属性"), Description("获取或设置管道控件的边缘颜色")]
        public Color EdgeColor
        {
            get
            {
                return this.edgeColor;
            }
            set
            {
                this.edgeColor = value;
                this.edgePen.Dispose();
                this.edgePen = new Pen(value, 1f);
                base.Invalidate();
            }
        }

        private Color centerColor = Color.LightGray;
        /// <summary>
        /// 获取或设置管道中心高光颜色，与边缘色组成渐变色。
        /// </summary>
        [Browsable(true), Category("自定义属性"), Description("获取或设置管道控件的中心颜色")]
        public Color LineCenterColor
        {
            get
            {
                return this.centerColor;
            }
            set
            {
                this.centerColor = value;
                base.Invalidate();
            }
        }

        private PipeTurnDirection pipeTurnLeft = PipeTurnDirection.None;
        /// <summary>
        /// 获取或设置管道左端（纵向时为上端）的弯头朝向。
        /// </summary>
        [Browsable(true), Category("自定义属性"), Description("获取或设置管道控件左侧或是上方的端点朝向")]
        public PipeTurnDirection PipeTurnLeft
        {
            get
            {
                return this.pipeTurnLeft;
            }
            set
            {
                this.pipeTurnLeft = value;
                base.Invalidate();
            }
        }

        private PipeTurnDirection pipeTurnRight = PipeTurnDirection.None;
        /// <summary>
        /// 获取或设置管道右端（纵向时为下端）的弯头朝向。
        /// </summary>
        [Browsable(true), Category("自定义属性"), Description("获取或设置管道控件左侧或是上方的端点朝向")]
        public PipeTurnDirection PipeTurnRight
        {
            get
            {
                return this.pipeTurnRight;
            }
            set
            {
                this.pipeTurnRight = value;
                base.Invalidate();
            }
        }

        /// <summary>
        /// 获取或设置管道方向：Horizontal 横向、Vertical 纵向。
        /// </summary>
        [Browsable(true), Category("自定义属性"), Description("获取或设置管道控件是否是横向的还是纵向的")]
        public DirectionStyle PipeLineStyle
        {
            get
            {
                return this.pipeLineStyle;
            }
            set
            {
                this.pipeLineStyle = value;
                base.Invalidate();
            }
        }

        private bool isPipeLineActive = false;
        /// <summary>
        /// 获取或设置是否显示流动液体：true 时启动定时器驱动虚线滚动。
        /// </summary>
        [Browsable(true), Category("自定义属性"), Description("获取或设置管道线是否激活液体显示")]
        public bool PipeLineActive
        {
            get
            {
                return this.isPipeLineActive;
            }
            set
            {
                this.isPipeLineActive = value;
                this.timer.Enabled = value;
                base.Invalidate();

            }
        }

        private float moveSpeed = 0.2f;
        /// <summary>
        /// 获取或设置流动速度：0 为静止，正数为正向流动，负数为反向流动。
        /// </summary>
        [Browsable(true), Category("自定义属性"), Description("获取或设置管道线液体流动的速度，0为静止，正数为正向流动，负数为反向流动")]
        public float MoveSpeed
        {
            get
            {
                return this.moveSpeed;
            }
            set
            {
                this.moveSpeed = value;
                base.Invalidate();
            }
        }

        /// <summary>
        /// 绘制管道：先画渐变管体与两端弯头，再按当前状态叠加流动虚线。
        /// 绘制管道与流动虚线。
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = SmoothingMode.HighQuality;
            e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            ColorBlend colorBlend = new ColorBlend();
            colorBlend.Positions = new float[]
            {
                    0f,
                    0.5f,
                    1f
            };
            // 三段渐变：边缘色 → 中心高光色 → 边缘色，模拟圆柱管道
            colorBlend.Colors = new Color[]
            {
                    this.edgeColor,
                    this.centerColor,
                    this.edgeColor
            };
            GraphicsPath graphicsPath = new GraphicsPath(FillMode.Alternate);

            // 横向管道：按左右端点朝向绘制弯头或直边
            if (this.PipeLineStyle == DirectionStyle.Horizontal)
            {
                LinearGradientBrush linearGradientBrush = new LinearGradientBrush(new Point(0, 0), new Point(0, base.Height - 1), this.edgeColor, this.centerColor);
                linearGradientBrush.InterpolationColors = colorBlend;
                if (this.PipeTurnLeft == PipeTurnDirection.Up)
                {
                    this.PaintEllipse(e.Graphics, colorBlend, new Rectangle(0, -base.Height - 1, 2 * base.Height, 2 * base.Height), 90f, 90f);
                }
                else if (this.PipeTurnLeft == PipeTurnDirection.Down)
                {
                    this.PaintEllipse(e.Graphics, colorBlend, new Rectangle(0, 0, 2 * base.Height, 2 * base.Height), 180f, 90f);
                }
                else
                {
                    this.PaintRectangleBorderUpDown(e.Graphics, linearGradientBrush, this.edgePen, new Rectangle(0, 0, base.Height, base.Height));
                }

                if (this.PipeTurnRight == PipeTurnDirection.Up)
                {
                    this.PaintEllipse(e.Graphics, colorBlend, new Rectangle(base.Width - 1 - base.Height * 2, -base.Height - 1, 2 * base.Height, 2 * base.Height), 0f, 90f);
                }
                else if (this.PipeTurnRight == PipeTurnDirection.Down)
                {
                    this.PaintEllipse(e.Graphics, colorBlend, new Rectangle(base.Width - 1 - base.Height * 2, 0, 2 * base.Height, 2 * base.Height), 270f, 90f);
                }
                else
                {
                    this.PaintRectangleBorderUpDown(e.Graphics, linearGradientBrush, this.edgePen, new Rectangle(base.Width - base.Height, 0, base.Height, base.Height));
                }

                // 两端弯头之间仍有空间时，补齐中间直管段
                if (base.Width - base.Height * 2 >= 0)
                {
                    this.PaintRectangleBorderUpDown(e.Graphics, linearGradientBrush, this.edgePen, new Rectangle(base.Height - 1, 0, base.Width - 2 * base.Height + 2, base.Height));
                }
                linearGradientBrush.Dispose();
                // 激活状态下构造液体流动路径：沿管道中心线走线
                if (this.isPipeLineActive)
                {
                    if (base.Width < base.Height)
                    {
                        graphicsPath.AddLine(0, base.Height / 2, base.Height, base.Height / 2);
                    }
                    else
                    {
                        if (this.pipeTurnLeft == PipeTurnDirection.Up)
                        {
                            graphicsPath.AddArc(new Rectangle(base.Height / 2, -base.Height / 2 - 1, base.Height, base.Height), 180f, -90f);
                        }
                        else if (this.pipeTurnLeft == PipeTurnDirection.Down)
                        {
                            graphicsPath.AddArc(new Rectangle(base.Height / 2, base.Height / 2, base.Height, base.Height), 180f, 90f);
                        }
                        else
                        {
                            graphicsPath.AddLine(0, base.Height / 2, base.Height, base.Height / 2);
                        }

                        if (base.Width - base.Height * 2 > 0)
                        {
                            graphicsPath.AddLine(base.Height, base.Height / 2, base.Width - base.Height - 1, base.Height / 2);
                        }
                        if (this.pipeTurnRight == PipeTurnDirection.Up)
                        {
                            graphicsPath.AddArc(new Rectangle(base.Width - 1 - base.Height * 3 / 2, -base.Height / 2 - 1, base.Height, base.Height), 90f, -90f);
                        }
                        else if (this.pipeTurnRight == PipeTurnDirection.Down)
                        {
                            graphicsPath.AddArc(new Rectangle(base.Width - 1 - base.Height * 3 / 2, base.Height / 2, base.Height, base.Height), 270f, 90f);
                        }
                        else
                        {
                            graphicsPath.AddLine(base.Width - base.Height, base.Height / 2, base.Width - 1, base.Height / 2);
                        }
                    }
                }
            }
            else
            {
                LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(new Point(0, 0), new Point(base.Width - 1, 0), this.edgeColor, this.centerColor);
                linearGradientBrush2.InterpolationColors = colorBlend;
                if (this.PipeTurnLeft == PipeTurnDirection.Left)
                {
                    this.PaintEllipse(e.Graphics, colorBlend, new Rectangle(-base.Width - 1, 0, 2 * base.Width, 2 * base.Width), 270f, 90f);
                }
                else if (this.PipeTurnLeft == PipeTurnDirection.Right)
                {
                    this.PaintEllipse(e.Graphics, colorBlend, new Rectangle(0, 0, 2 * base.Width, 2 * base.Width), 180f, 90f);
                }
                else
                {
                    this.PaintRectangleBorderLeftRight(e.Graphics, linearGradientBrush2, this.edgePen, new Rectangle(0, 0, base.Width, base.Width));
                }

                if (this.PipeTurnRight == PipeTurnDirection.Left)
                {
                    this.PaintEllipse(e.Graphics, colorBlend, new Rectangle(-base.Width - 1, base.Height - base.Width * 2, 2 * base.Width, 2 * base.Width), 0f, 90f);
                }
                else if (this.PipeTurnRight == PipeTurnDirection.Right)
                {
                    this.PaintEllipse(e.Graphics, colorBlend, new Rectangle(0, base.Height - base.Width * 2, 2 * base.Width, 2 * base.Width), 90f, 90f);
                }
                else
                {
                    this.PaintRectangleBorderLeftRight(e.Graphics, linearGradientBrush2, this.edgePen, new Rectangle(0, base.Height - base.Width, base.Width, base.Width));
                }
                if (base.Height - base.Width * 2 >= 0)
                {
                    this.PaintRectangleBorderLeftRight(e.Graphics, linearGradientBrush2, this.edgePen, new Rectangle(0, base.Width - 1, base.Width, base.Height - base.Width * 2 + 2));
                }
                linearGradientBrush2.Dispose();
                if (this.isPipeLineActive)
                {
                    if (base.Width > base.Height)
                    {
                        graphicsPath.AddLine(0, base.Height / 2, base.Height, base.Height / 2);
                    }
                    else
                    {
                        if (this.PipeTurnLeft == PipeTurnDirection.Left)
                        {
                            graphicsPath.AddArc(new Rectangle(-base.Width / 2, base.Width / 2 - 1, base.Width, base.Width), 270f, 90f);
                        }
                        else if (this.PipeTurnLeft == PipeTurnDirection.Right)
                        {
                            graphicsPath.AddArc(new Rectangle(base.Width / 2, base.Width / 2 - 1, base.Width, base.Width), 270f, -90f);
                        }
                        else
                        {
                            graphicsPath.AddLine(base.Width / 2, 0, base.Width / 2, base.Width);
                        }

                        if (base.Height - base.Width * 2 >= 0)
                        {
                            graphicsPath.AddLine(base.Width / 2, base.Width, base.Width / 2, base.Height - base.Width - 1);
                        }
                        if (this.PipeTurnRight == PipeTurnDirection.Left)
                        {
                            graphicsPath.AddArc(new Rectangle(-base.Width / 2, base.Height - 1 - base.Width * 3 / 2, base.Width, base.Width), 0f, 90f);
                        }
                        else if (this.PipeTurnRight == PipeTurnDirection.Right)
                        {
                            graphicsPath.AddArc(new Rectangle(base.Width / 2, base.Height - 1 - base.Width * 3 / 2, base.Width, base.Width), -180f, -90f);
                        }
                        else
                        {
                            graphicsPath.AddLine(base.Width / 2, base.Height - base.Width, base.Width / 2, base.Height - 1);
                        }

                    }
                }
            }
            using (Pen pen = new Pen(this.ColorPipeLineCenter, (float)this.pipeLineWidth))
            {
                // 用自定义虚线 + DashOffset 偏移实现流动效果
                pen.DashStyle = DashStyle.Custom;
                pen.DashPattern = new float[]
                {
                        this.pipeLineLength,
                            this.pipeLineGap,
                };
                pen.DashOffset = this.startOffset;
                e.Graphics.DrawPath(pen, graphicsPath);
            }
            base.OnPaint(e);

        }


        /// <summary>
        /// 绘制管道弯头：用路径渐变填充扇形，并描边外轮廓。
        /// </summary>
        private void PaintEllipse(Graphics g, ColorBlend colorBlend, Rectangle rect, float startAngle, float sweepAngle)
        {
            GraphicsPath graphicsPath = new GraphicsPath();
            graphicsPath.AddEllipse(rect);
            PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath);
            pathGradientBrush.CenterPoint = new Point(rect.X + rect.Width / 2, rect.Y + rect.Height / 2);
            pathGradientBrush.InterpolationColors = colorBlend;
            g.FillPie(pathGradientBrush, rect, startAngle, sweepAngle);
            g.DrawArc(this.edgePen, rect, startAngle, sweepAngle);
            pathGradientBrush.Dispose();
            graphicsPath.Dispose();
        }

        /// <summary>
        /// 填充矩形管体，并按需描边指定方向（左/右/上/下）。
        /// </summary>
        private void PaintRectangleBorder(Graphics g, Brush brush, Pen pen, Rectangle rectangle, bool left, bool right, bool up, bool down)
        {
            g.FillRectangle(brush, rectangle);
            if (left)
            {
                g.DrawLine(pen, rectangle.X, rectangle.Y, rectangle.X, rectangle.Y + rectangle.Height - 1);
            }
            if (up)
            {
                g.DrawLine(pen, rectangle.X, rectangle.Y, rectangle.X + rectangle.Width - 1, rectangle.Y);
            }
            if (right)
            {
                g.DrawLine(pen, rectangle.X + rectangle.Width - 1, rectangle.Y, rectangle.X + rectangle.Width - 1, rectangle.Y + rectangle.Height - 1);
            }
            if (down)
            {
                g.DrawLine(pen, rectangle.X, rectangle.Y + rectangle.Height - 1, rectangle.X + rectangle.Width - 1, rectangle.Y + rectangle.Height - 1);
            }
        }

        /// <summary>
        /// 绘制纵向管体：只描左右两条边。
        /// </summary>
        private void PaintRectangleBorderLeftRight(Graphics g, Brush brush, Pen pen, Rectangle rectangle)
        {
            this.PaintRectangleBorder(g, brush, pen, rectangle, true, true, false, false);
        }

        /// <summary>
        /// 绘制横向管体：只描上下两条边。
        /// </summary>
        private void PaintRectangleBorderUpDown(Graphics g, Brush brush, Pen pen, Rectangle rectangle)
        {
            this.PaintRectangleBorder(g, brush, pen, rectangle, false, false, true, true);
        }

        /// <summary>
        /// 绘制矩形管体并四边全描边。
        /// </summary>
        private void PaintRectangleBorder(Graphics g, Brush brush, Pen pen, Rectangle rectangle)
        {
            this.PaintRectangleBorder(g, brush, pen, rectangle, true, true, true, true);
        }
    }
}
