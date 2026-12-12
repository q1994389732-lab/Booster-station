using MiniExcelLibs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using xbd.ControlLib;
using xbd.PressurizationStationPro;

namespace xbd.PressurizationSationPro
{
    /// <summary>
    /// 历史数据窗体（顶部"历史记录"和"数据报表"两个按钮都打开它）。
    /// 功能：按时间段查询 HistoryData 表 → 显示在表格里 → 可导出 Excel/CSV → 可打印。
    /// </summary>
    public partial class frmHistory : Form
    {
        /// <summary>
        /// 构造函数：关闭自动生成列（列是设计器里手工定义好的，中文表头 + 绑定字段），
        /// 设置时间列格式，并把查询区间默认设为"最近 2 小时"。
        /// </summary>
        public frmHistory()
        {
            InitializeComponent();
            this.dgv_Data.AutoGenerateColumns = false;   // 用设计器里定义好的列，不按数据源自动生成
            // Columns[0] 是"日期时间"列，统一显示到秒
            this.dgv_Data.Columns[0].DefaultCellStyle.Format = "yyyy-MM-dd HH-mm-ss";
            this.dtp_start.Value = DateTime.Now.AddHours(-2.0);   // 开始时间：2 小时前
            this.dtp_end.Value = DateTime.Now;                    // 结束时间：现在

        }

        /// <summary>右上角关闭</summary>
        private void lab_Exit_Click(object sender, EventArgs e)
        {
            Close();
        }
        #region 无边框拖动 
        // 窗体无系统标题栏，用标题区域（Panel）的按下/移动事件模拟拖动窗口。

        /// <summary>按下时记录的鼠标客户区坐标</summary>
        private Point mPoint;
        private void Panel_MouseDown(object sender, MouseEventArgs e)
        {
            mPoint = new Point(e.X, e.Y);
        }

        private void Panel_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Location = new Point(this.Location.X + e.X - mPoint.X, this.Location.Y + e.Y - mPoint.Y);
            }
        }
        #endregion
        /// <summary>历史数据读写服务</summary>
        private HistoryDataService dataService = new HistoryDataService();
        /// <summary>当前查询结果，导出和打印都用这份缓存</summary>
        private List<HistoryData> historyData = new List<HistoryData>();

        /// <summary>
        /// "查询"按钮：校验时间区间 → 查库 → 绑定到表格。
        /// 查询失败或结果为空都会弹提示，避免用户面对空白表格不知所措。
        /// </summary>
        private void btn_Check_Click(object sender, EventArgs e)
        {
            // 先校验：开始时间不能晚于结束时间
            TimeSpan timeSpan = this.dtp_end.Value - this.dtp_start.Value;
            if (timeSpan.TotalMilliseconds < 0)
            {
                new FrmMsgNoAck("开始时间不能大于结束时间", "数据查询").ShowDialog();
                return;
            }
            var Result = dataService.GetHistoryDateByTime(this.dtp_start.Value, this.dtp_end.Value);
            if (Result.IsSuccess)
            {
                if (Result.Content.Count > 0)
                {
                    this.historyData = Result.Content;      // 缓存一份给导出用
                    this.dgv_Data.DataSource = null;        // 先置空再赋值，强制表格重新绑定刷新
                    this.dgv_Data.DataSource = Result.Content;

                }
                else { new FrmMsgNoAck("为查询到数据来源", "数据查询").ShowDialog(); }
            }
            else
            {
                new FrmMsgNoAck("查询出错" + Result.Message, "数据查询").ShowDialog();
            }
        }

        /// <summary>
        /// 表格行绘制后回调：借这个时机给每行画上行号。
        /// </summary>
        private void dgv_Data_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            DataGridViewHelper.DgvRowPostPaint(this.dgv_Data, e);
        }

        /// <summary>
        /// "打印记录"按钮：交给通用打印帮助类，先弹打印选项、再预览、最后打印。
        /// 表格为空时直接提示，避免打出空白页。
        /// </summary>
        private void btn_print_Click(object sender, EventArgs e)
        {
            if (this.dgv_Data.Rows.Count == 0)
            {
                new FrmMsgNoAck("没有可打印的数据，请先查询", "打印记录").ShowDialog();
                return;
            }
            DataGridViewHelper.Print_DataGridView(this.dgv_Data);
        }

        /// <summary>
        /// "导出"按钮：弹出保存对话框，用 MiniExcel 把当前查询结果写成 .xlsx 或 .csv，
        /// 写完后自动用系统默认程序打开该文件。
        /// 注意：导出的是 historyData 缓存（即"上一次查询的结果"），不是表格里显示的行。
        /// </summary>
        private void btn_Export_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            //标题
            saveFileDialog.Title = "请选择文件";
            // 过滤器：第一项是默认的 Excel，第二项是 CSV
            saveFileDialog.Filter = "Excel文件(*.xlsx)|*.xlsx|CSV文件(*.csv)|*.csv";
            saveFileDialog.FilterIndex = 1;
            saveFileDialog.RestoreDirectory = true;
            // 默认文件名带上查询的时间段，便于区分多次导出
            saveFileDialog.FileName = "数据记录_" + this.dtp_start.Text + "_" + this.dtp_end.Text;

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // MiniExcel 按对象的 [ExcelColumnName] 特性生成中文表头
                    MiniExcel.SaveAs(saveFileDialog.FileName, historyData);
                    Process.Start(saveFileDialog.FileName);   // 导出后用默认程序打开
                }
                catch (Exception ex)
                {
                    new FrmMsgNoAck("导出失败: " + ex.Message, "数据导出").ShowDialog();
                }
            }
        }

    }
}

