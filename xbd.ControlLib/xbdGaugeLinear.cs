using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;
using System;
using System.Collections.Generic;

namespace xbd.ControlLib
{
    /// <summary>
    /// 线性标尺/滑动条控件：可横向或纵向显示带主副刻度和数值标签的导轨，并用可拖动滑块指示当前值，
    /// 支持鼠标拖动改值并触发 ValueChanged 事件。常用于 HMI 中模拟量显示与给定值设定（如阀位给定、频率给定）。
    /// </summary>
    public partial class xbdGaugeLinear : UserControl
    {

        /// <summary>
        /// Represents the method that will handle a change in value.
        /// 数值改变事件委托：sender 为控件，value 为新的数值。
        /// </summary>
        public delegate void ValueChangedHandler(object sender, double value);

        /// <summary>
        /// 枚举：方向
        /// </summary>
        private enum Direction
        {
            Up,
            Down,
            Left,
            Right
        }

        //public enum ScaleType
        //{
        //    Linear,
        //    Log10
        //}

        /// <summary>
        /// 枚举：SideDirection
        /// 刻度显示方向：LeftToRight 刻度在左/上，RightToLeft 刻度在右/下。
        /// </summary>
        public enum SideDirection
        {
            LeftToRight,
            RightToLeft
        }

        #region Fields
        /// <summary>
        /// SideDirection变量
        /// </summary>
        private SideDirection m_Direction;
        /// <summary>
        /// 保存大Tick List
        /// </summary>
        List<TickMajor> m_ListTickMajor = new List<TickMajor>();
        /// <summary>
        /// 保存小Tick List
        /// </summary>
        List<TickMinor> m_ListTickMinor = new List<TickMinor>();
        /// <summary>
        /// 主Tick的长度
        /// </summary>
        private int m_TickMajorLength;
        /// <summary>
        /// 从Tick的长度
        /// </summary>
        private int m_TickMinorLength;
        /// <summary>
        /// Tick的颜色
        /// </summary>
        private Color m_TickColor;
        /// <summary>
        /// Color of Text
        /// </summary>
        private Color m_TextColor;
        /// <summary>
        /// 文本与边界间隔距离，程序内可以调
        /// </summary>
        private int m_TextOverlapPixels;
        /// <summary>
        /// 
        /// </summary>
        private int m_MaxTickStackingDepth;
        /// <summary>
        /// 区间间隔像素
        /// </summary>
        private int m_PixelSpanTotal;
        /// <summary>
        /// Text与杠杆间隔
        /// </summary>
        private int m_LabelSpace;
        /// <summary>
        /// 边界间隔
        /// </summary>
        private int m_Margin;
        /// <summary>
        /// 滑块大小
        /// </summary>
        // private int m_trackerSize.Width;
        //  private int m_PointerHeight;
        /// <summary>
        /// Tick Text最大高度
        /// </summary>
        private int m_MaxTickTextHeight;
        /// <summary>
        /// Tick Text最大宽度
        /// </summary>
        private int m_MaxTickTextWidth;
        /// <summary>
        /// 最小值设定
        /// </summary>
        private double m_Minimum = 0;
        /// <summary>
        /// 最大值设定
        /// </summary>
        private double m_Maximum = 100;
        /// <summary>
        /// 当前Value
        /// </summary>
        private double m_Value;
        /// <summary>
        /// 方向设定
        /// </summary>
        private Orientation m_Orientation;
        /// <summary>
        /// 主Tick步进
        /// </summary>
        private double m_MajorStepSize;
        /// <summary>
        /// 主Tick数量
        /// </summary>
        private int m_MajorCount;
        /// <summary>
        /// 最大Tick数量
        /// </summary>
        private int m_MaxTicks;
        /// <summary>
        /// PixelsLow标记
        /// </summary>
        private int m_PixelsLow;
        /// <summary>
        /// ClipLow标记
        /// </summary>
        private int m_ClipLow;
        /// <summary>
        /// PixelsHigh标记
        /// </summary>
        private int m_PixelsHigh;
        /// <summary>
        /// ClipHigh标记
        /// </summary>
        private int m_ClipHigh;

        private bool m_IsMouseDown;

        private double m_MouseDownValue;
        private int m_decimals;
        private Color m_trackerColor;
        private Size m_trackerSize;
        private Color m_trackLineColor;
        /// <summary>
        /// Occurs when the property Value has been changed.
        /// 当 Value 发生变化（且未被钳位成原值）时触发，可用于联动其它控件或回写 PLC。
        /// </summary>
        public event ValueChangedHandler ValueChanged;
        #endregion

        #region Properties


        /// <summary>
        /// 设置或获取控件显示方向：Vertical 为竖向（刻度在左右两侧），Horizontal 为横向（刻度在上下两侧）。
        /// </summary>
        [Category("自定义属性")]
        [Description("设置或获取控件显示方向")]
        public Orientation Orientation
        {
            get
            {
                return m_Orientation;
            }
            set
            {
                if (value != m_Orientation)
                {
                    Size tempSize;
                    tempSize = m_trackerSize;
                    m_trackerSize = new Size(tempSize.Height, tempSize.Width);
                    m_Orientation = value;
                    if (m_Orientation == Orientation.Horizontal)
                    {
                        if (this.Width < this.Height)
                        {
                            int temp = this.Width;
                            this.Width = this.Height;
                            this.Height = temp;
                        }
                    }
                    else //Vertical 
                    {
                        if (this.Width > this.Height)
                        {
                            int temp = this.Width;
                            this.Width = this.Height;
                            this.Height = temp;
                        }
                    }
                    this.Invalidate();
                }
            }
        }


        /// <summary>
        /// 设置或获取刻度显示位置：LeftToRight 表示刻度在左侧/上方，RightToLeft 表示刻度在右侧/下方。
        /// </summary>
        [Category("自定义属性")]
        [Description("设置或获取刻度显示位置")]
        public SideDirection Sidedirection
        {
            get
            {
                return this.m_Direction;
            }
            set
            {
                if (this.Sidedirection != value)
                {
                    this.m_Direction = value;
                    this.Invalidate();
                }
            }
        }

        /// <summary>
        /// 设置或获取刻度导轨（滑槽）的填充颜色。
        /// </summary>
        [Category("自定义属性")]
        [Description("设置或获取控件线条颜色")]
        public Color LineColor
        {
            get { return m_trackLineColor; }
            set
            {
                if (value != m_trackLineColor)
                {
                    m_trackLineColor = value;
                    Invalidate();
                }
            }
        }

        /// <summary>
        /// 设置或获取控件当前显示值，超出 Minimum~Maximum 时自动钳位到边界，并在值变化时触发 ValueChanged 事件。
        /// </summary>
        [Category("自定义属性")]
        [Description("设置或获取控件当前显示值")]
        public double Value
        {
            get
            {
                return m_Value;
            }

            set
            {
                //  m_Value = value;
                if (m_Value != value)
                {
                    // 超出量程时钳位到上下限，保证滑块始终位于导轨内
                    if (value < m_Minimum)
                        m_Value = m_Minimum;
                    else
                        if (value > m_Maximum)
                        m_Value = m_Maximum;
                    else
                        m_Value = value;

                    OnValueChanged(m_Value);
                }
                this.Invalidate();
            }
        }
        /// <summary>
        /// 设置或获取主刻度线的长度（px）。
        /// </summary>
        [Category("自定义属性")]
        [Description("设置或获取主刻度数量")]
        public int TickMajorLength
        {
            get
            {
                return m_TickMajorLength;
            }

            set
            {
                m_TickMajorLength = value;
                this.Invalidate();
            }
        }
        /// <summary>
        /// 设置或获取副刻度线的长度（px）。
        /// </summary>
        [Category("自定义属性")]
        [Description("设置或获取副刻度数量")]
        public int TickMinorLength
        {
            get
            {
                return m_TickMinorLength;
            }

            set
            {
                m_TickMinorLength = value;
                this.Invalidate();
            }
        }
        /// <summary>
        /// 设置或获取刻度线的颜色。
        /// </summary>
        [Category("自定义属性")]
        [Description("设置或获取刻度颜色")]
        public Color TickColor
        {
            get
            {
                return m_TickColor;
            }

            set
            {
                m_TickColor = value;
                this.Invalidate();
            }
        }
        /// <summary>
        /// 设置或获取量程最小值（默认 0），修改时会同步修正最大值与当前值。
        /// </summary>
        [Category("自定义属性")]
        [Description("设置或获取最小值")]
        public double Minimum
        {
            get
            {
                return m_Minimum;
            }

            set
            {
                if (m_Minimum > m_Maximum)
                    m_Maximum = m_Minimum;
                if (m_Minimum > m_Value)
                    m_Value = m_Minimum;

                m_Minimum = value;
                this.Invalidate();
            }
        }


        /// <summary>
        /// 设置或获取滑块（游标）的填充颜色。
        /// </summary>
        [Category("自定义属性")]
        [Description("设置或获取滑块颜色")]
        public Color TrackerColor
        {
            get
            {
                return m_trackerColor;
            }
            set
            {
                if (m_trackerColor != value)
                {
                    m_trackerColor = value;
                    this.Invalidate();
                }
            }
        }

        /// <summary>
        /// 设置或获取量程最大值（默认 100），修改时会同步修正最小值与当前值。
        /// </summary>
        [Category("自定义属性")]
        [Description("设置或获取最大值")]
        public double Maximum
        {
            get
            {
                return m_Maximum;
            }

            set
            {
                if (m_Maximum < m_Value)
                    m_Value = m_Maximum;
                if (m_Maximum < m_Minimum)
                    m_Minimum = m_Maximum;

                m_Maximum = value;
                this.Invalidate();
            }
        }
        /// <summary>
        /// 设置或获取刻度数值文本的颜色。
        /// </summary>
        [Category("自定义属性")]
        [Description("设置或获取文本显示颜色")]
        public Color TextColor
        {
            get
            {
                return m_TextColor;
            }

            set
            {
                m_TextColor = value;
                this.Invalidate();
            }
        }


        /// <summary>
        /// 设置或获取刻度数值保留的小数位数（0~10）。
        /// </summary>
        [Category("自定义属性")]
        [Description("设置或获取数小数点后的位数")]
        public int TextDecimals
        {
            get
            {
                return m_decimals;
            }

            set
            {
                if (value >= 0 && value <= 10)
                {
                    m_decimals = value;
                    this.Invalidate();
                }
            }
        }

        /// <summary>
        /// 设置或获取滑块尺寸（宽×高，px），切换方向时会自动交换宽高。
        /// </summary>
        [Category("自定义属性")]
        [Description("设置或获取滑块尺寸")]
        public Size TrackerSize
        {
            get { return m_trackerSize; }

            set
            {
                if (m_trackerSize != value)
                {
                    m_trackerSize = value;
                    this.Invalidate();
                }

            }
        }
        #endregion
        /// <summary>
        /// 构造函数：初始化组件，设置默认刻度长度、滑块尺寸、颜色与方向，并挂接鼠标拖动事件。
        /// </summary>
        public xbdGaugeLinear()
        {
            InitializeComponent();
            // 设计器中自动配置了Name会导致在设计时获取控件名称失败
            this.Name = "";
            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            this.SetStyle(ControlStyles.DoubleBuffer, true);
            this.SetStyle(ControlStyles.ResizeRedraw, true);
            this.SetStyle(ControlStyles.Selectable, true);
            this.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            this.SetStyle(ControlStyles.UserPaint, true);


            m_TickMajorLength = 10;

            m_TickMinorLength = 3;


            m_trackerSize = new Size(20, 10);
            // m_PointerHeight = 20;

            m_TickColor = Color.Black;

            m_TextColor = Color.Black;

            m_LabelSpace = 2;

            m_Margin = 2;

            m_trackLineColor = Color.White;

            m_trackerColor = SystemColors.Control;

            m_IsMouseDown = false;

            m_Orientation = Orientation.Vertical;
            this.Cursor = Cursors.Arrow;
            this.Size = new Size(100, 200);

            base.MouseDown += new MouseEventHandler(OnMouseDownSlider);
            base.MouseUp += new MouseEventHandler(OnMouseUpSlider);
            base.MouseMove += new MouseEventHandler(OnMouseMoveSlider);

        }


        /// <summary>
        /// 鼠标移动处理：按住鼠标拖动时，把鼠标位置换算成数值并更新 Value。
        /// </summary>
        /// <param name="sender">事件源。</param>
        /// <param name="e">鼠标事件参数。</param>
        private void OnMouseMoveSlider(object sender, MouseEventArgs e)
        {
            if (!m_IsMouseDown)
            {
                return;
            }
            if (m_Orientation == Orientation.Vertical)
                this.Value = ValueClamped(PixelsToValue(e.Y));
            else
                this.Value = ValueClamped(PixelsToValue(e.X));
        }

        /// <summary>
        /// 鼠标抬起处理：结束拖动状态。
        /// </summary>
        /// <param name="sender">事件源。</param>
        /// <param name="e">鼠标事件参数。</param>
        private void OnMouseUpSlider(object sender, MouseEventArgs e)
        {

            if (m_IsMouseDown)
            {
                m_IsMouseDown = false;
            }
            m_IsMouseDown = false;
        }

        /// <summary>
        /// 鼠标按下处理：进入拖动状态，记录按下时的数值，并立即按点击位置更新一次值。
        /// </summary>
        /// <param name="sender">事件源。</param>
        /// <param name="e">鼠标事件参数。</param>
        private void OnMouseDownSlider(object sender, MouseEventArgs e)
        {
            //throw new NotImplementedException();
            m_IsMouseDown = true;
            this.m_MouseDownValue = this.Value;
            this.OnMouseMoveSlider(sender, e);
        }



        /// <summary>
        /// 计算并生成主/副刻度集合：根据控件长度与字体大小估算可容纳的标签数量，
        /// 自动选择 1/2/5×10^n 的主刻度步进，再按 4 等分生成副刻度。
        /// </summary>
        /// <param name="p">绘图参数，用于测量文本尺寸。</param>
        private void DrawTicks(PaintEventArgs p)
        {
            // 每次重绘前清空旧的刻度缓存
            m_ListTickMajor.Clear();
            m_ListTickMinor.Clear();

            int GetMaxTicks;
            if (m_Orientation == Orientation.Vertical)
            {
                // 竖向：可用长度取控件高度，用"0.0"的文本高度 * 2 估算每个标签占用高度
                m_PixelSpanTotal = this.Height;
                //Calulate the MaxTicks
                SizeF sizeF = p.Graphics.MeasureString("0.0", this.Font, 0, StringFormat.GenericTypographic);
                var TextSize = new Size((int)Math.Ceiling((double)sizeF.Width) + 1, (int)Math.Ceiling((double)sizeF.Height) + 1);
                var LabelMaxHeight = TextSize.Height * 2;

                GetMaxTicks = (int)(m_PixelSpanTotal / LabelMaxHeight);
            }
            else
            {
                // 横向：可用长度取控件宽度，用"0.000"的文本宽度 * 2 估算每个标签占用宽度
                m_PixelSpanTotal = this.Width;
                //Calulate the MaxTicks
                SizeF sizeF = p.Graphics.MeasureString("0.000", this.Font, 0, StringFormat.GenericTypographic);
                var TextSize = new Size((int)Math.Ceiling((double)sizeF.Width) + 1, (int)Math.Ceiling((double)sizeF.Height) + 1);
                var LabelMaxWidth = TextSize.Width * 2;

                GetMaxTicks = (int)(m_PixelSpanTotal / LabelMaxWidth);
            }

            if (GetMaxTicks < 1)
            {
                // 至少保证能显示 1 个刻度
                GetMaxTicks = 1;
            }
            this.m_MaxTicks = GetMaxTicks;

            // 由量程跨度和可容纳刻度数估算步进的 10 的幂次
            int num = (int)(Math.Log10(m_Maximum - m_Minimum) - 1.0 - Math.Log10((double)GetMaxTicks));
            while (true)
            {
                double num2 = Math.Pow(10.0, (double)num);
                // 依次尝试 1×、2×、5×10^n 作为主刻度步进，能放下标签就采用
                if (LabelsFit((m_Maximum - m_Minimum), num2 * 1.0))
                {
                    break;
                }
                if (LabelsFit((m_Maximum - m_Minimum), num2 * 2.0))
                {
                    break;
                }
                if (LabelsFit((m_Maximum - m_Minimum), num2 * 5.0))
                {
                    break;
                }
                num++;
            }

            // 每个主刻度之间均分 4 个副刻度
            int MinorCount = 4;
            double MinorStepSize = (double)(m_MajorStepSize / (double)(MinorCount + 1));


            double startValue = this.GetStartValue();
            double stopValue = this.GetStopValue();

            while (true)
            {
                // 落在量程内才加入主刻度集合
                bool flag = InRangeDelta(startValue, m_Minimum, m_Maximum);
                if (flag)
                {
                    SizeF sizeF = p.Graphics.MeasureString("0.0", this.Font, 0, StringFormat.GenericTypographic);

                    m_ListTickMajor.Add(new TickMajor()
                    {
                        LocationValue = Math.Round(startValue, m_decimals),
                        Length = m_TickMajorLength,
                        TextSize = new Size((int)Math.Ceiling((double)sizeF.Width) + 1, (int)Math.Ceiling((double)sizeF.Height) + 1)
                    });
                }
                if (startValue >= stopValue)
                {
                    break;
                }
                for (int i = 0; i < MinorCount; i++)
                {
                    // 逐个累加副刻度步进并记录
                    startValue += MinorStepSize;
                    flag = InRangeDelta(startValue, m_Minimum, m_Maximum);
                    if (flag)
                    {
                        m_ListTickMinor.Add(new TickMinor()
                        {
                            LocationValue = startValue,
                            Length = m_TickMinorLength,

                        });
                    }
                }
                startValue += MinorStepSize;
            }

            // 按最终的小数位数重新测量每个主刻度文本的实际尺寸
            foreach (var item in m_ListTickMajor)
            {
                SizeF tempSize = p.Graphics.MeasureString(item.LocationValue.ToString("F" + m_decimals.ToString()), this.Font);
                item.TextSize = (new Size((int)Math.Ceiling((double)tempSize.Width) + 1, (int)Math.Ceiling((double)tempSize.Height) + 1));
            }

            //每一次都要讲最大值清空
            // 统计所有刻度文本的最大宽高与最大堆叠深度，供后续布局留白使用
            m_MaxTickTextWidth = 0;
            m_MaxTickTextHeight = 0;
            m_MaxTickStackingDepth = 0;
            //为帮助

            foreach (var item in m_ListTickMajor)
            {
                int tempStacking;
                if (m_Orientation == Orientation.Vertical)
                    tempStacking = item.TextSize.Height;
                else
                    tempStacking = item.TextSize.Width;
                int tempHigh = item.TextSize.Height;
                int tempWidth = item.TextSize.Width;
                if (m_MaxTickStackingDepth < tempStacking)
                {
                    m_MaxTickStackingDepth = tempStacking;
                }
                if (m_MaxTickTextHeight < tempHigh)
                {
                    m_MaxTickTextHeight = tempHigh;
                }
                if (m_MaxTickTextWidth < tempWidth)
                {
                    m_MaxTickTextWidth = tempWidth;
                }
            }

        }

        /// <summary>
        /// 按当前方向（横/竖）与刻度位置（左/右、上/下）绘制导轨、滑块、刻度线及刻度数值。
        /// </summary>
        /// <param name="p">绘图参数。</param>
        private void DrawgaugeLinear(PaintEventArgs p)
        {
            // 文本半高/半宽，作为刻度值绘制时的边界避让量
            m_TextOverlapPixels = (int)Math.Ceiling((double)m_MaxTickStackingDepth / 2.0);


            if (m_Orientation == Orientation.Vertical)
            {
                // 竖向：像素坐标范围为 0 ~ 高度-1
                m_PixelsHigh = this.Size.Height - 1;
            }
            else
            {
                // 横向：像素坐标范围为 0 ~ 宽度-1
                m_PixelsHigh = this.Size.Width - 1;
            }

            m_PixelsLow = 0;

            m_ClipLow = m_PixelsLow;
            m_ClipHigh = m_PixelsHigh;
            //上下边界进行初始化确认
            // 上下各留出半个文本的空间，防止首尾刻度数字被裁掉
            if (this.m_PixelsLow < this.m_ClipLow + m_TextOverlapPixels)
            {
                this.m_PixelsLow = this.m_ClipLow + m_TextOverlapPixels;
            }
            if (this.m_PixelsHigh > this.m_ClipHigh - m_TextOverlapPixels)
            {
                this.m_PixelsHigh = this.m_ClipHigh - m_TextOverlapPixels;
            }

            if (m_Orientation == Orientation.Vertical)
            {
                if (m_Direction == SideDirection.LeftToRight)
                {
                    // ===== 竖向，刻度在右侧 =====
                    Pen TickPen = new Pen(m_TickColor, 1);

                    // 绘制刻度导轨（滑槽）矩形并加凹陷边框
                    var r4 = new Rectangle(this.Width - m_Margin - 4 - (m_trackerSize.Width - 8), m_PixelsLow, m_trackerSize.Width - 8, m_PixelsHigh - m_PixelsLow);
                    p.Graphics.FillRectangle(new SolidBrush(m_trackLineColor), r4);
                    BorderSimple.Draw(p, r4, BorderStyleSimple.Sunken, Color.Gray);
                    //p.Graphics.DrawLine(TickPen, m_Margin + m_TickMajorLength+m_PointerSize, m_PixelsHigh, m_Margin + m_TickMajorLength+ m_PointerSize, m_PixelsLow);

                    //Draw Pointer
                    // 滑块纵向位置 = 顶边 - 当前值换算的像素高度（Y 轴向下，故用减）
                    var r3 = new Rectangle(this.Width - m_Margin - m_trackerSize.Width, m_ClipHigh - ValueToPixels(m_Value) - m_trackerSize.Height / 2, m_trackerSize.Width, m_trackerSize.Height);
                    var points = GetPointerPoints(r3, Direction.Right);
                    p.Graphics.FillRectangle(new SolidBrush(m_trackerColor), r3);
                    BorderSimple.Draw(p, r3, BorderStyleSimple.Raised, m_trackerColor);



                    foreach (var item in m_ListTickMajor)
                    {
                        // 主刻度线：从滑槽左边缘向左延伸 TickMajorLength 像素
                        p.Graphics.DrawLine(TickPen, this.Width - m_Margin - m_TickMajorLength - m_trackerSize.Width, ValueToPixels(item.LocationValue), this.Width - m_Margin - m_trackerSize.Width, ValueToPixels(item.LocationValue));

                        //  var r = new Rectangle(this.Width - m_Margin -m_trackerSize.Width - m_TickMajorLength - m_LabelSpace - m_MaxTickTextWidth, m_ClipHigh - ValueToPixels(item.LocationValue) - m_MaxTickTextHeight / 2, m_MaxTickTextWidth, m_MaxTickTextHeight);
                        var r = new Rectangle(this.Width - m_Margin - m_trackerSize.Width - m_TickMajorLength - m_LabelSpace - m_MaxTickTextWidth, m_ClipHigh - ValueToPixels(item.LocationValue) - m_MaxTickTextHeight / 2, m_MaxTickTextWidth, m_MaxTickTextHeight);

                        p.Graphics.DrawString(Math.Round(item.LocationValue, m_decimals).ToString("F" + m_decimals.ToString()), this.Font, new SolidBrush(m_TextColor), r);
                        //  p.Graphics.DrawString("0.000", this.Font, new SolidBrush(m_TextColor), r);
                    }


                    foreach (var item in m_ListTickMinor)
                    {
                        // 副刻度线：紧贴滑槽边缘，长度较短
                        p.Graphics.DrawLine(TickPen, this.Width - m_trackerSize.Width - m_Margin, ValueToPixels(item.LocationValue), this.Width - m_trackerSize.Width - m_Margin - m_TickMinorLength, ValueToPixels(item.LocationValue));
                    }
                }
                else
                {
                    ////画边框线
                    // ===== 竖向，刻度在左侧 =====
                    Pen TickPen = new Pen(m_TickColor, 1);
                    var r4 = new Rectangle(m_Margin + 4, m_PixelsLow, m_trackerSize.Width - 8, m_PixelsHigh - m_PixelsLow);
                    p.Graphics.FillRectangle(new SolidBrush(m_trackLineColor), r4);
                    BorderSimple.Draw(p, r4, BorderStyleSimple.Sunken, Color.Gray);
                    //p.Graphics.DrawLine(TickPen, m_Margin + m_TickMajorLength+m_PointerSize, m_PixelsHigh, m_Margin + m_TickMajorLength+ m_PointerSize, m_PixelsLow);


                    //Draw Pointer
                    var r3 = new Rectangle(m_Margin, m_ClipHigh - ValueToPixels(m_Value) - m_trackerSize.Height / 2, m_trackerSize.Width, m_trackerSize.Height);
                    var points = GetPointerPoints(r3, Direction.Right);
                    p.Graphics.FillRectangle(new SolidBrush(m_trackerColor), r3);
                    BorderSimple.Draw(p, r3, BorderStyleSimple.Raised, m_trackerColor);


                    foreach (var item in m_ListTickMajor)
                    {
                        p.Graphics.DrawLine(TickPen, m_Margin + m_trackerSize.Width, ValueToPixels(item.LocationValue), m_Margin + m_trackerSize.Width + item.Length, ValueToPixels(item.LocationValue));
                        //确认画Label数值的位置
                        var r = new Rectangle(m_Margin + m_TickMajorLength + m_trackerSize.Width + m_LabelSpace, m_ClipHigh - ValueToPixels(item.LocationValue) - m_MaxTickTextHeight / 2, m_MaxTickTextWidth, m_MaxTickTextHeight);
                        p.Graphics.DrawString(Math.Round(item.LocationValue, m_decimals).ToString("F" + m_decimals.ToString()), this.Font, new SolidBrush(m_TextColor), r);
                    }
                    foreach (var item in m_ListTickMinor)
                    {
                        p.Graphics.DrawLine(TickPen, m_Margin + m_trackerSize.Width, ValueToPixels(item.LocationValue), 2 + m_TickMinorLength + m_trackerSize.Width, ValueToPixels(item.LocationValue));
                    }

                }
            }
            //水平状态下的内容
            else
            {
                if (m_Direction == SideDirection.LeftToRight)
                {
                    // ===== 横向，刻度在下方 =====
                    // 绘制横向刻度导轨并加凹陷边框
                    var r4 = new Rectangle(m_PixelsLow, m_Margin + 4, m_PixelsHigh - m_PixelsLow, m_trackerSize.Height - 8);
                    p.Graphics.FillRectangle(new SolidBrush(m_trackLineColor), r4);
                    BorderSimple.Draw(p, r4, BorderStyleSimple.Sunken, Color.Gray);

                    //Draw Pointer
                    // 滑块横向位置 = 当前值换算的像素 X 坐标 - 半个滑块宽度，使滑块中心对准读数
                    var r3 = new Rectangle(ValueToPixels(m_Value) - m_trackerSize.Width / 2, m_Margin, m_trackerSize.Width, m_trackerSize.Height);
                    var points = GetPointerPoints(r3, Direction.Right);
                    p.Graphics.FillRectangle(new SolidBrush(m_trackerColor), r3);
                    BorderSimple.Draw(p, r3, BorderStyleSimple.Raised, m_trackerColor);



                    Pen TickPen = new Pen(m_TickColor, 1);

                    //p.Graphics.DrawLine(TickPen, m_PixelsHigh, m_Margin + m_TickMajorLength + m_trackerSize.Height, m_PixelsLow, m_Margin + m_TickMajorLength + m_trackerSize.Height);


                    foreach (var item in m_ListTickMajor)
                    {
                        p.Graphics.DrawLine(TickPen, ValueToPixels(item.LocationValue), m_Margin + m_trackerSize.Height, ValueToPixels(item.LocationValue), m_Margin + m_trackerSize.Height + m_TickMajorLength);

                        var r = new Rectangle(ValueToPixels(item.LocationValue) - item.TextSize.Width / 4, m_Margin + m_trackerSize.Height + m_TickMajorLength + m_LabelSpace, item.TextSize.Width, item.TextSize.Height);

                        p.Graphics.DrawString(Math.Round(item.LocationValue, m_decimals).ToString("F" + m_decimals.ToString()), this.Font, new SolidBrush(m_TextColor), r);
                    }


                    foreach (var item in m_ListTickMinor)
                    {
                        p.Graphics.DrawLine(TickPen, ValueToPixels(item.LocationValue), m_trackerSize.Height + m_TickMajorLength + m_Margin, ValueToPixels(item.LocationValue), m_trackerSize.Height + m_TickMajorLength + m_Margin - m_TickMinorLength);
                    }
                }
                else
                {
                    // ===== 横向，刻度在上方 =====
                    // 导轨贴近控件底部绘制
                    var r4 = new Rectangle(m_PixelsLow, this.Height - (m_Margin + m_trackerSize.Height - 4), m_PixelsHigh - m_PixelsLow, m_trackerSize.Height - 8);
                    p.Graphics.FillRectangle(new SolidBrush(m_trackLineColor), r4);
                    BorderSimple.Draw(p, r4, BorderStyleSimple.Sunken, Color.Gray);

                    //Draw Pointer
                    // 滑块贴底放置，横向位置同样由 ValueToPixels 换算
                    var r3 = new Rectangle(ValueToPixels(m_Value) - m_trackerSize.Width / 2, this.Height - m_Margin - m_trackerSize.Height, m_trackerSize.Width, m_trackerSize.Height);
                    p.Graphics.FillRectangle(new SolidBrush(m_trackerColor), r3);
                    BorderSimple.Draw(p, r3, BorderStyleSimple.Raised, m_trackerColor);



                    Pen TickPen = new Pen(m_TickColor, 1);

                    //   p.Graphics.DrawLine(TickPen, m_PixelsHigh,this.Height- m_Margin - m_TickMajorLength - m_trackerSize.Width, m_PixelsLow, this.Height - m_Margin - m_TickMajorLength - m_trackerSize.Width);


                    foreach (var item in m_ListTickMajor)
                    {
                        p.Graphics.DrawLine(TickPen, ValueToPixels(item.LocationValue), this.Height - m_Margin - m_trackerSize.Height, ValueToPixels(item.LocationValue), this.Height - m_Margin - m_trackerSize.Height - m_TickMajorLength);

                        var r = new Rectangle(ValueToPixels(item.LocationValue) - item.TextSize.Width / 4, this.Height - m_Margin * 2 - m_TickMajorLength - m_trackerSize.Height - m_LabelSpace - m_MaxTickTextHeight / 2, item.TextSize.Width, item.TextSize.Height);

                        p.Graphics.DrawString(Math.Round(item.LocationValue, m_decimals).ToString("F" + m_decimals.ToString()), this.Font, new SolidBrush(m_TextColor), r);
                    }


                    foreach (var item in m_ListTickMinor)
                    {
                        p.Graphics.DrawLine(TickPen, ValueToPixels(item.LocationValue), this.Height - m_TickMajorLength - m_trackerSize.Height - m_Margin, ValueToPixels(item.LocationValue), this.Height - m_TickMajorLength - m_trackerSize.Height - m_Margin + m_TickMinorLength);
                    }
                }
            }



        }

        /// <summary>
        /// 取得滑块（游标）的五个顶点，按方向生成箭头形状的多边形。
        /// </summary>
        /// <param name="r">滑块矩形范围。</param>
        /// <param name="direction">箭头指向（上/下/左/右）。</param>
        /// <returns>构成滑块多边形的顶点数组。</returns>
        private static Point[] GetPointerPoints(Rectangle r, Direction direction)
        {
            if (direction == Direction.Up)
            {
                return new Point[]
                {
                    new Point(r.Left, r.Bottom),
                    new Point(r.Right, r.Bottom),
                    new Point(r.Right, r.Top + r.Width / 2),
                    new Point((r.Left + r.Right) / 2, r.Top),
                    new Point(r.Left, r.Top + r.Width / 2)
                };
            }
            if (direction == Direction.Down)
            {
                return new Point[]
                {
                    new Point(r.Left, r.Top),
                    new Point(r.Right, r.Top),
                    new Point(r.Right, r.Bottom - r.Width / 2),
                    new Point((r.Left + r.Right) / 2, r.Bottom),
                    new Point(r.Left, r.Bottom - r.Width / 2)
                };
            }
            if (direction == Direction.Left)
            {
                return new Point[]
                {
                    new Point(r.Right, r.Top),
                    new Point(r.Right, r.Bottom),
                    new Point(r.Left + r.Height / 2, r.Bottom),
                    new Point(r.Left, (r.Top + r.Bottom) / 2),
                    new Point(r.Left + r.Height / 2, r.Top)
                };
            }
            return new Point[]
            {
                new Point(r.Left, r.Top),
                new Point(r.Left, r.Bottom),
                new Point(r.Right - r.Height / 2, r.Bottom),
                new Point(r.Right, (r.Top + r.Bottom) / 2),
                new Point(r.Right - r.Height / 2, r.Top)
            };
        }


        /// <summary>
        /// 把量程数值换算为绘制像素坐标：先归一化到 0~1，再乘以可用像素跨度。
        /// </summary>
        /// <param name="value">要换算的数值。</param>
        /// <returns>对应的像素坐标（限制在 -32768~32768 之间）。</returns>
        public int ValueToPixels(double value)
        {
            double num2;
            {
                // 归一化比例 = (数值 - 下限) / 量程跨度
                double num = (value - m_Minimum) / (m_Maximum - m_Minimum);

                // 像素坐标 = 起始像素 + 比例 × 像素跨度
                num2 = (double)this.m_PixelsLow + num * (double)(m_PixelsHigh - m_PixelsLow);

            }
            if (num2 > 32768.0)
            {
                return 32768;
            }
            if (num2 < -32768.0)
            {
                return -32768;
            }
            return (int)Math.Round(num2);
        }


        /// <summary>
        /// 由数值取得刻度点坐标（x 固定为 3，y 为换算后的像素坐标），供内部辅助使用。
        /// </summary>
        /// <param name="Value">刻度对应的数值。</param>
        /// <returns>刻度点坐标。</returns>
        private Point GetTickPoint(double Value)
        {
            int num2 = this.ValueToPixels(Value);
            // x 方向固定 3px，作为刻度线起点的水平偏移
            int num3 = 3;

            return new Point(num3, num2);
        }


        /// <summary>
        /// 判断数值是否落在 [min, max] 区间内，比较时带 1E-14 量级的浮点误差容差。
        /// </summary>
        public static bool InRangeDelta(double value, double min, double max)
        {
            return value >= min - Math.Abs(min * 1E-14) && value <= max + Math.Abs(max * 1E-14);
        }

        /// <summary>
        /// 取得刻度生成时的终止值：量程上限再往上加一个主刻度步进，保证循环能覆盖到上限。
        /// </summary>
        /// <returns>刻度循环终止值。</returns>
        private double GetStopValue()
        {
            return m_Maximum + m_MajorStepSize;
        }

        /// <summary>
        /// 取得刻度生成时的起始值：从 0 出发向前/向后按主刻度步进对齐，再折算到以量程下限为起点。
        /// </summary>
        /// <returns>第一个刻度的数值（相对于量程下限）。</returns>
        private double GetStartValue()
        {
            double num;
            {
                num = 0;
            }
            if (num < m_Minimum)
            {
                double num2 = Math.Round((m_Minimum - num) / m_Minimum);
                num += num2 * m_MajorStepSize;
            }
            else if (num > m_Minimum)
            {
                double num2 = Math.Round((num - m_Minimum) / m_MajorStepSize);
                num -= (num2 + 1.0) * m_MajorStepSize;
            }
            if (num >= m_Minimum)
            {
                num -= m_Minimum;
            }
            return num;
        }


        /// <summary>
        /// 判断以 increment 为主刻度步进时标签数量是否不超过可容纳数量；满足时记录主刻度步进与数量。
        /// </summary>
        public bool LabelsFit(double span, double increment)
        {
            // 主刻度数量 = 量程跨度 / 主刻度步进
            double num = span / increment;
            if (num > 1000.0)
            {
                // 刻度数量过多直接判定放不下，避免无效计算
                return false;
            }
            this.m_MajorStepSize = increment;
            this.m_MajorCount = (int)num;
            return (this.m_MajorCount <= this.m_MaxTicks);
        }
        /// <summary>
        /// 重新绘制
        /// 重写绘制入口：先计算刻度集合，再按方向与刻度位置绘制导轨、滑块与刻度文本。
        /// </summary>
        /// <param name="e"></param>
        protected override void OnPaint(PaintEventArgs e)
        {
            DrawTicks(e);
            DrawgaugeLinear(e);
            return;
        }

        /// <summary>
        /// 把传入数值限制在量程 [Minimum, Maximum] 内并返回。
        /// </summary>
        public double ValueClamped(double value)
        {
            // 低于量程下限按下限处理
            if (value <= m_Minimum)
            {
                return m_Minimum;
            }
            // 高于量程上限按上限处理
            if (value >= m_Maximum)
            {
                return m_Maximum;
            }
            return value;
        }

        /// <summary>
        /// 把像素坐标换算为量程数值，是 ValueToPixels 的逆运算。
        /// </summary>
        public double PixelsToValue(double value)
        {

            double num;

            // 竖向时像素 y 向下增大，用 (像素高 - 当前像素)/像素跨度 得到 0~1 的比例
            num = (double)(m_PixelsHigh - value) / (double)(m_PixelsHigh - m_PixelsLow);
            //           }
            if (m_Orientation == Orientation.Vertical)
            {
                // 竖向：比例 × 量程跨度 + 量程下限
                return num * (m_Maximum - m_Minimum) + m_Minimum;
            }
            else
            {
                // 横向：像素 x 向右增大，方向相反，故用上限减去比例 × 跨度
                return m_Maximum - num * (m_Maximum - m_Minimum);
            }

            //}
        }

        /// <summary>
        /// Raises the ValueChanged event.
        /// </summary>
        /// <param name="value">The new value</param>
        private void OnValueChanged(double value)
        {
            // Any attached event handlers?
            if (ValueChanged != null)
                ValueChanged(this, value);

        }

    }
    /// <summary>
    /// 主刻度数据：记录刻度对应数值、刻度线长度和刻度文本的像素尺寸。
    /// </summary>
    public class TickMajor
    {
        private int m_Length;

        private int m_Thickness;

        private Color m_Color;

        private double m_LocationValue;

        private Size m_TextSize;

        /// <summary>
        /// 获取或设置刻度线长度（px）。
        /// </summary>
        public int Length
        {
            get
            {
                return m_Length;
            }

            set
            {
                m_Length = value;
            }
        }

        /// <summary>
        /// 获取或设置刻度线宽度（px）。
        /// </summary>
        public int Thickness
        {
            get
            {
                return m_Thickness;
            }

            set
            {
                m_Thickness = value;
            }
        }

        /// <summary>
        /// 获取或设置刻度的绘制颜色。
        /// </summary>
        public Color Color
        {
            get
            {
                return m_Color;
            }

            set
            {
                m_Color = value;
            }
        }

        /// <summary>
        /// 获取或设置该刻度对应的量程数值。
        /// </summary>
        public double LocationValue
        {
            get
            {
                return m_LocationValue;
            }

            set
            {
                m_LocationValue = value;
            }
        }

        /// <summary>
        /// 获取或设置该刻度数值文本所占的像素尺寸，用于计算标签避让。
        /// </summary>
        public Size TextSize
        {
            get
            {
                return m_TextSize;
            }

            set
            {
                m_TextSize = value;
            }
        }
    }

  /// <summary>
  /// 副刻度数据：记录副刻度对应数值、刻度线长度等绘制信息。
  /// </summary>
  public   class TickMinor
    {
        private int m_Length;

        private int m_Thickness;

        private Color m_Color;

        private double m_LocationValue;

        /// <summary>
        /// 获取或设置副刻度线长度（px）。
        /// </summary>
        public int Length
        {
            get
            {
                return m_Length;
            }

            set
            {
                m_Length = value;
            }
        }

        /// <summary>
        /// 获取或设置副刻度线宽度（px）。
        /// </summary>
        public int Thickness
        {
            get
            {
                return m_Thickness;
            }

            set
            {
                m_Thickness = value;
            }
        }

        /// <summary>
        /// 获取或设置副刻度的绘制颜色。
        /// </summary>
        public Color Color
        {
            get
            {
                return m_Color;
            }

            set
            {
                m_Color = value;
            }
        }

        /// <summary>
        /// 获取或设置副刻度对应的量程数值。
        /// </summary>
        public double LocationValue
        {
            get
            {
                return m_LocationValue;
            }

            set
            {
                m_LocationValue = value;
            }
        }
    }

    /// <summary>
    /// BorderStyleSimple
    /// 边框立体样式：凸起、凹陷、蚀刻、平面等。
    /// </summary>
    public enum BorderStyleSimple
    {
        /// <summary>
        /// None
        /// </summary>
        None,
        /// <summary>
        /// Bump
        /// </summary>
        Bump,
        /// <summary>
        /// Etched
        /// </summary>
        Etched,
        /// <summary>
        /// Flat
        /// </summary>
        Flat,
        /// <summary>
        /// Raised
        /// </summary>
        Raised,
        /// <summary>
        /// RaisedInner
        /// </summary>
        RaisedInner,
        /// <summary>
        /// RaisedOuter
        /// </summary>
        RaisedOuter,
        /// <summary>
        /// Sunken
        /// </summary>
        Sunken,
        /// <summary>
        /// SunkenInner
        /// </summary>
        SunkenInner,
        /// <summary>
        /// SunkenOuter
        /// </summary>
        SunkenOuter
    }

    /// <summary>
    /// BorderSimple
    /// 用于绘制滑块立体边框的工具类。
    /// </summary>
    public sealed class BorderSimple
    {
        private BorderSimple()
        {
        }



        private static Point[] GetBorderUpperLeftPoints(PaintEventArgs p, Rectangle r)
        {
            Point[] array = new Point[3];
            //      if (p.Rotation == RotationQuad.X000)
            {
                array[0] = new Point(r.Left, r.Bottom - 1);
                array[1] = new Point(r.Left, r.Top);
                array[2] = new Point(r.Right - 1, r.Top);
            }
            //else if (p.Rotation == RotationQuad.X090)
            //{
            //    array[0] = new Point(r.Left, r.Top + 1);
            //    array[1] = new Point(r.Left, r.Bottom);
            //    array[2] = new Point(r.Right - 1, r.Bottom);
            //}
            //else if (p.Rotation == RotationQuad.X180)
            //{
            //    array[0] = new Point(r.Left + 1, r.Bottom);
            //    array[1] = new Point(r.Right, r.Bottom);
            //    array[2] = new Point(r.Right, r.Top + 1);
            //}
            //else
            //{
            //    array[0] = new Point(r.Right, r.Bottom - 1);
            //    array[1] = new Point(r.Right, r.Top);
            //    array[2] = new Point(r.Left + 1, r.Top);
            //}
            return array;
        }

        private static Point[] GetBorderLowerRightPoints(PaintEventArgs p, Rectangle r)
        {
            Point[] array = new Point[3];
            //   if (p.Rotation == RotationQuad.X000)
            {
                array[0] = new Point(r.Left, r.Bottom - 1);
                array[1] = new Point(r.Right - 1, r.Bottom - 1);
                array[2] = new Point(r.Right - 1, r.Top);
            }
            //else if (p.Rotation == RotationQuad.X090)
            //{
            //    array[0] = new Point(r.Left, r.Top - 1);
            //    array[1] = new Point(r.Right - 1, r.Top - 1);
            //    array[2] = new Point(r.Right - 1, r.Bottom);
            //}
            //else if (p.Rotation == RotationQuad.X180)
            //{
            //    array[0] = new Point(r.Left - 1, r.Bottom);
            //    array[1] = new Point(r.Left - 1, r.Top - 1);
            //    array[2] = new Point(r.Right, r.Top - 1);
            //}
            //else
            //{
            //    array[0] = new Point(r.Right, r.Bottom - 1);
            //    array[1] = new Point(r.Left - 1, r.Bottom - 1);
            //    array[2] = new Point(r.Left - 1, r.Top);
            //}
            return array;
        }

        /// <summary>
        /// 绘制
        /// 按指定样式沿矩形四边绘制高光与阴影线，形成凸起或凹陷的立体效果。
        /// </summary>
        /// <param name="p"></param>
        /// <param name="r"></param>
        /// <param name="style"></param>
        /// <param name="color"></param>
        public static void Draw(PaintEventArgs p, Rectangle r, BorderStyleSimple style, Color color)
        {
            Color color2;
            Color color3;
            Color color4;
            Color color5;
            if (color != SystemColors.Control)
            {
                color2 = iColors.Lighten2(color);
                color3 = iColors.Darken4(color);
                color4 = iColors.Lighten4(color);
                color5 = iColors.Darken2(color);
            }
            else
            {
                color2 = SystemColors.ControlLight;
                color3 = SystemColors.ControlDarkDark;
                color4 = SystemColors.ControlLightLight;
                color5 = SystemColors.ControlDark;
            }
            Color[] array = new Color[4];
            if (style == BorderStyleSimple.Raised)
            {
                array[0] = color2;
                array[1] = color3;
                array[2] = color4;
                array[3] = color5;
            }
            else if (style == BorderStyleSimple.Sunken)
            {
                array[0] = color5;
                array[1] = color4;
                array[2] = color3;
                array[3] = color2;
            }
            else if (style == BorderStyleSimple.Bump)
            {
                array[0] = color2;
                array[1] = color3;
                array[2] = color3;
                array[3] = color2;
            }
            else if (style == BorderStyleSimple.Etched)
            {
                array[0] = color5;
                array[1] = color4;
                array[2] = color4;
                array[3] = color5;
            }
            else if (style == BorderStyleSimple.RaisedInner)
            {
                array[0] = color4;
                array[1] = color5;
            }
            else if (style == BorderStyleSimple.RaisedOuter)
            {
                array[0] = color2;
                array[1] = color3;
            }
            else if (style == BorderStyleSimple.SunkenInner)
            {
                array[0] = color3;
                array[1] = color2;
            }
            else if (style == BorderStyleSimple.SunkenOuter)
            {
                array[0] = color5;
                array[1] = color4;
            }
            else if (style == BorderStyleSimple.Flat)
            {
                array[0] = Color.Black;
                array[1] = Color.Black;
            }
            Point[] points = GetBorderUpperLeftPoints(p, r);
            p.Graphics.DrawLines(new Pen(array[0]), points);
            points = GetBorderLowerRightPoints(p, r);
            p.Graphics.DrawLines(new Pen(array[1]), points);
            if (style == BorderStyleSimple.Raised || style == BorderStyleSimple.Sunken || style == BorderStyleSimple.Bump || style == BorderStyleSimple.Etched)
            {
                r.Inflate(-1, -1);
                points = GetBorderUpperLeftPoints(p, r);
                p.Graphics.DrawLines(new Pen(array[2]), points);

                points = GetBorderLowerRightPoints(p, r);
                p.Graphics.DrawLines(new Pen(array[3]), points);
            }
        }
    }

    /// <summary>
    /// iColors
    /// 颜色计算工具类，供立体边框生成高光/阴影色。
    /// </summary>
    public class iColors
    {
        private static Color m_FaceColorLight;

        private static Color m_FaceColorDark;

        private static Color m_FaceColorFlat;

        /// <summary>
        /// FaceColorLight
        /// </summary>
        public static Color FaceColorLight
        {
            get
            {
                return iColors.m_FaceColorLight;
            }
            set
            {
                iColors.m_FaceColorLight = value;
            }
        }

        /// <summary>
        /// FaceColorDark
        /// </summary>
        public static Color FaceColorDark
        {
            get
            {
                return iColors.m_FaceColorDark;
            }
            set
            {
                iColors.m_FaceColorDark = value;
            }
        }

        /// <summary>
        /// FaceColorFlat
        /// </summary>
        public static Color FaceColorFlat
        {
            get
            {
                return iColors.m_FaceColorFlat;
            }
            set
            {
                iColors.m_FaceColorFlat = value;
            }
        }

        private static Color Lighten(Color color, float multiplier)
        {
            int a = (int)color.A;
            int num = (int)((float)color.R + (float)(255 - color.R) * multiplier);
            int num2 = (int)((float)color.G + (float)(255 - color.G) * multiplier);
            int num3 = (int)((float)color.B + (float)(255 - color.B) * multiplier);
            if (num > 255)
            {
                num = 255;
            }
            if (num2 > 255)
            {
                num2 = 255;
            }
            if (num3 > 255)
            {
                num3 = 255;
            }
            if (num < 0)
            {
                num = 0;
            }
            if (num2 < 0)
            {
                num2 = 0;
            }
            if (num3 < 0)
            {
                num3 = 0;
            }
            return Color.FromArgb(a, num, num2, num3);
        }

        private static Color Darken(Color color, float multiplier)
        {
            int a = (int)color.A;
            int num = (int)((float)color.R - (float)color.R * multiplier);
            int num2 = (int)((float)color.G - (float)color.G * multiplier);
            int num3 = (int)((float)color.B - (float)color.B * multiplier);
            if (num > 255)
            {
                num = 255;
            }
            if (num2 > 255)
            {
                num2 = 255;
            }
            if (num3 > 255)
            {
                num3 = 255;
            }
            if (num < 0)
            {
                num = 0;
            }
            if (num2 < 0)
            {
                num2 = 0;
            }
            if (num3 < 0)
            {
                num3 = 0;
            }
            return Color.FromArgb(a, num, num2, num3);
        }

        private static Color ColorOffset(Color color, int value)
        {
            int a = (int)color.A;
            int num = (int)color.R + value;
            int num2 = (int)color.G + value;
            int num3 = (int)color.B + value;
            if (num > 255)
            {
                num = 255;
            }
            if (num2 > 255)
            {
                num2 = 255;
            }
            if (num3 > 255)
            {
                num3 = 255;
            }
            if (num < 0)
            {
                num = 0;
            }
            if (num2 < 0)
            {
                num2 = 0;
            }
            if (num3 < 0)
            {
                num3 = 0;
            }
            return Color.FromArgb(a, num, num2, num3);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="color"></param>
        /// <returns></returns>
        public static Color Lighten1(Color color)
        {
            return iColors.Lighten(color, 0.15f);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="color"></param>
        /// <returns></returns>
        public static Color Lighten2(Color color)
        {
            return iColors.Lighten(color, 0.25f);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="color"></param>
        /// <returns></returns>
        public static Color Lighten3(Color color)
        {
            return iColors.Lighten(color, 0.5f);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="color"></param>
        /// <returns></returns>
        public static Color Lighten4(Color color)
        {
            return iColors.Lighten(color, 0.75f);
        }

        /// <summary>
        /// Darken1
        /// </summary>
        /// <param name="color"></param>
        /// <returns></returns>
        public static Color Darken1(Color color)
        {
            return iColors.Darken(color, 0.15f);
        }


        /// <summary>
        /// Darken2
        /// </summary>
        /// <param name="color"></param>
        /// <returns></returns>
        public static Color Darken2(Color color)
        {
            return iColors.Darken(color, 0.25f);
        }

        /// <summary>
        /// Darken3
        /// </summary>
        /// <param name="color"></param>
        /// <returns></returns>
        public static Color Darken3(Color color)
        {
            return iColors.Darken(color, 0.5f);
        }

        /// <summary>
        /// Darken4
        /// </summary>
        /// <param name="color"></param>
        /// <returns></returns>
        public static Color Darken4(Color color)
        {
            return iColors.Darken(color, 0.75f);
        }

        /// <summary>
        /// ToCornerHighlight
        /// </summary>
        /// <param name="color"></param>
        /// <returns></returns>
        public static Color ToCornerHighlight(Color color)
        {
            return iColors.Lighten(color, 0.6f);
        }

        /// <summary>
        /// ToCornerShadow
        /// </summary>
        /// <param name="color"></param>
        /// <returns></returns>
        public static Color ToCornerShadow(Color color)
        {
            return iColors.Darken(color, 0.05f);
        }

        /// <summary>
        /// ToBright
        /// </summary>
        /// <param name="color"></param>
        /// <returns></returns>
        public static Color ToBright(Color color)
        {
            return iColors.ColorOffset(color, 128);
        }

        /// <summary>
        /// ToDim
        /// </summary>
        /// <param name="color"></param>
        /// <returns></returns>
        public static Color ToDim(Color color)
        {
            return iColors.ColorOffset(color, -128);
        }

        /// <summary>
        /// ToOffColor
        /// </summary>
        /// <param name="color"></param>
        /// <returns></returns>
        public static Color ToOffColor(Color color)
        {
            return iColors.ToDim(color);
        }
    }
}


