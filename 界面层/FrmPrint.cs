using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace xbd.PressurizationStationPro
{
    /// <summary>
    /// 打印选项窗体（在打印预览之前弹出）。
    /// 让用户决定三件事：
    ///   1）要打印哪些列（复选框列表，默认全选）；
    ///   2）页眉标题写什么；
    ///   3）打印全部行还是只打印表格里选中的行，以及是否把列拉伸铺满纸宽。
    /// 本窗体只负责收集选择，实际绘制由 DataGridViewHelper.PrintDoc_PrintPage 完成。
    /// </summary>
    public partial class FrmPrint : Form
    {
        /// <summary>无参构造（设计器需要）</summary>
        public FrmPrint()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 常用构造：传入表格的所有可见列表头，逐个生成为可勾选项（默认勾上）。
        /// </summary>
        /// <param name="availableFields">可打印的列名集合</param>
        public FrmPrint(List<string> availableFields)
        {
            InitializeComponent();
            this.Load += FrmPrint_Load;
            foreach (string field in availableFields)
                chklst.Items.Add(field, true);   // 第二参数 true = 默认勾选
        }

        /// <summary>
        /// 窗体加载时给单选/复选设默认值：打印全部行、列铺满页宽。
        /// </summary>
        void FrmPrint_Load(object sender, EventArgs e)
        {
            rdoAllRows.Checked = true;
            chkFitToPageWidth.Checked = true;
        }

        /// <summary>确定：把结果以 OK 返回给调用方</summary>
        private void btn_OK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        /// <summary>取消：以 Cancel 返回，调用方据此中止打印</summary>
        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        /// <summary>
        /// 取出用户勾选的列名，供打印逻辑按表头文字过滤列。
        /// </summary>
        /// <returns>勾选的列名列表</returns>
        public List<string> GetSelectedColumns()
        {
            List<string> lst = new List<string>();
            foreach (object item in chklst.CheckedItems)
                lst.Add(item.ToString());
            return lst;
        }

        /// <summary>用户填写的页眉标题</summary>
        public string PrintTitle
        {
            get { return txtTitle.Text; }
        }

        /// <summary>true = 打印全部行；false = 只打印表格中选中的行</summary>
        public bool PrintAllRows
        {
            get { return rdoAllRows.Checked; }
        }

        /// <summary>true = 选中的列按比例拉伸铺满纸宽；false = 按屏幕列宽原样打印</summary>
        public bool FitToPageWidth
        {
            get { return chkFitToPageWidth.Checked; }
        }

        /// <summary>标题栏的关闭按钮</summary>
        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        #region 无边框拖动 
        // 窗体设置了 FormBorderStyle=None，没有系统标题栏，
        // 所以在标题区域（Panel）上按下并移动鼠标来模拟拖动窗口。

        /// <summary>按下时记录鼠标在窗体客户区内的坐标</summary>
        private Point mPoint;
        private void Panel_MouseDown(object sender, MouseEventArgs e)
        {
            mPoint = new Point(e.X, e.Y);
        }

        /// <summary>按住左键移动时，按位移量同步移动窗体位置</summary>
        private void Panel_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Location = new Point(this.Location.X + e.X - mPoint.X, this.Location.Y + e.Y - mPoint.Y);
            }
        }

        #endregion
    }
}
