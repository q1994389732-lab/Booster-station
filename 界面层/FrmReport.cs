using MiniExcelLibs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using xbd.DataConvertLib;
using xbd.PressurizationStationPro;
using xbd.s7netplus.Types;
using DateTime = System.DateTime;

namespace xbd.PressurizationSationPro
{
    public partial class FrmReport : Form
    {
        /// <summary>
        /// 进行报表连接读取报表
        /// </summary>
        public FrmReport()
        {
            InitializeComponent();
            this.com_reportType.Items.Add("小时报表");
            this.com_reportType.Items.Add("日报表");
            this.com_reportType.SelectedIndex = 0;
        }
        private List<string> maxCondition = new List<string>();
        private List<string> minCondition = new List<string>();
        private List<string> avgConditions = new List<string>();   
        private  HistoryDataService historyService = new HistoryDataService();
        private void InitialColumnList()
        {
            List<string> columnList = new List<string>();
            columnList.Add("PressureIn");
            columnList.Add("PressureOut");
            columnList.Add("TempIn1");
            columnList.Add("TempIn2");
            columnList.Add("TempOut");
            columnList.Add("PressureTank1");
            columnList.Add("PressureTank2");
            columnList.Add("LevelTank1");
            columnList.Add("LevekTank2");
            columnList.Add("PressureTankOut");
            foreach (var iteam in columnList)
            {
                maxCondition.Add($"{iteam}");
                minCondition.Add($"{iteam}");
                avgConditions.Add($"{iteam}");
            }
        }
       
        private void lab_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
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

        private void com_reportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (com_reportType.SelectedIndex)
            {
               case 0:
                    this.dtp_ReportTime.CustomFormat = "yyyy-MM-dd HH:00:00";
                    break;
               case 1:
                    this.dtp_ReportTime.CustomFormat = "yyyy-MM-dd 00:00:00";
                    break;

            }
        }
        /// <summary>
        ///数据报表查询
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_Check_Click(object sender, EventArgs e)
        {
            List<string> startList = new List<string>();
            List<string> endList = new List<string>();
            DateTime dataTime = Convert.ToDateTime(this.dtp_ReportTime.Text);
            switch (com_reportType.SelectedIndex)
            {
                case 0:
                    for (int i = 0; i < 60; i++)
                    {
                        startList.Add(dataTime.AddMinutes(i).ToString("yyyy-MM-dd HH:mm:ss"));
                        endList.Add(dataTime.AddMinutes(i).ToString("yyyy-MM-dd HH:mm:ss"));
                    }
                    break;
                case 1:
                    for (int i = 0; i < 24; i++)
                    {
                        startList.Add(dataTime.AddMinutes(i).ToString("yyyy-MM-dd HH:mm:ss"));
                        endList.Add(dataTime.AddMinutes(i).ToString("yyyy-MM-dd HH:mm:ss"));
                    }
                    break;
                default:
                    break;
            }

            List<string> columnList = this.rdo_Max.Checked ? maxCondition : (this.rdo_Min.Checked ? minCondition : avgConditions);
            Task.Run(() =>
            {
                Task<OperateResult<DataTable>>[] taskList = new Task<OperateResult<DataTable>>[startList.Count];

                for (int i = 0; i < taskList.Length; i++)
                {
                    taskList[i] = Task.Factory.StartNew((index) =>
                    {
                        return historyService.GetReportDataByCondition(startList[(int)index], endList[(int)index], columnList, i.ToString());
                    }, i);
                }


                Task<OperateResult<DataTable>[]> task = Task.WhenAll(taskList);
                if (task.Result.Length > 0 && task.Result.First().IsSuccess)
                {
                    DataTable dataTable =GetAlIDataTable(task.Result);
                    if (dataTable != null)
                    {
                        updataDataTable(dataTable ,startList);
                    }
                    else
                    {
                        this.Invoke(new Action(() => { new FrmMsgNoAck("查询数据为空!", "数据查询").ShowDialog(); }));
                       

                    }
                }
                else
                {
                    this.Invoke(new Action(() => { new FrmMsgNoAck("此时间段未查询到数据!", "数据查询").ShowDialog(); }));

                }
            });
        }

        private void updataDataTable(DataTable dataTable, List<string> startList)
        {
            if (this.dgv_Data.InvokeRequired)
            {
                this.dgv_Data.Invoke(new Action<DataTable, List<string>>(updataDataTable), dataTable, startList);
            }
            else
            {
                this.dgv_Data.Rows.Clear();
                for (int i = 0; i < dataTable.Rows.Count; i++)
                {
                    int rowindex = this.dgv_Data.Rows.Add();
                    this.dgv_Data.Rows[rowindex].Cells[0].Value =startList[i];
                    for (int j = 0; j < dataTable.Rows.Count; j++)
                    {
                        if (dataTable.Rows[rowindex][j] is DBNull)
                        {
                            this.dgv_Data.Rows[rowindex].Cells[j + 1].Value = "0.00";
                        }
                        else
                        {
                            this.dgv_Data.Rows[rowindex].Cells[j + 1].Value = dataTable.Rows[rowindex][j];
                        }
                    }
                }

            }

        }

        private DataTable GetAlIDataTable(OperateResult<DataTable>[] dataResult)
        {
            //获取所有成功的DataTable集合
            List<DataTable> dataTables = new List<DataTable>();

            foreach (var item in dataResult)

                if (item.IsSuccess)
                { dataTables.Add(item.Content); }



            if (dataTables.Count > 0)
            {

                dataTables = dataTables.OrderBy(c => Convert.ToInt32(c.TableName)).ToList();

                //再把这些DataTable合并成一个
                //复制己有的表的结构
                DataTable resultTable = dataTables.First().Clone();

                object[] rowData = new object[resultTable.Columns.Count];
                for (int i = 0; i < dataTables.Count; i++)
                {
                    for (int j = 0; j < dataTables[i].Rows.Count; j++)
                    {
                        dataTables[i].Rows[j].ItemArray.CopyTo(rowData, 0);
                        resultTable.Rows.Add(rowData);
                    }

                }
                return resultTable;
            }
            else
            {
                return null;
            }


        }

        private void dgv_Data_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            DataGridViewHelper.DgvRowPostPaint(this.dgv_Data, e);

        }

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
            saveFileDialog.FileName = "数据报表" + "_" + this.com_reportType.Text + "_" + Convert.ToDateTime(this.com_reportType.Text).ToString("yyyyMMddHHmmss");

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // MiniExcel 按对象的 [ExcelColumnName] 特性生成中文表头
                    MiniExcel.SaveAs(saveFileDialog.FileName, GetHistoryDatasFromDGV());
                    Process.Start(saveFileDialog.FileName);   // 导出后用默认程序打开
                }
                catch (Exception ex)
                {
                    new FrmMsgNoAck("导出失败: " + ex.Message, "数据导出").ShowDialog();
                }
            }
        }
        private List<HistoryData> GetHistoryDatasFromDGV()
        {
            if (this.dgv_Data.Rows.Count>0)
            {
                List<HistoryData> historyDatas = new List<HistoryData>();
                foreach (DataGridViewRow item in this.dgv_Data.Rows)
                {
                    historyDatas.Add(new HistoryData()
                    {
                        insertTime = Convert.ToDateTime(item.Cells[0].Value),
                        PressureIn = item.Cells[1].Value.ToString(),
                        PressureOut = item.Cells[2].Value.ToString(),
                        TempIn1 = item.Cells[3].Value.ToString(),
                        TempIn2 = item.Cells[4].Value.ToString(),
                        TempOut = item.Cells[5].Value.ToString(),
                        LeverTank1 = item.Cells[6].Value.ToString(),
                        LeverTank2 = item.Cells[7].Value.ToString(),
                        PressureTank1 = item.Cells[8].Value.ToString(),
                        PressureTank2 = item.Cells[9].Value.ToString(),
                        pressureTankout = item.Cells[10].Value.ToString(),

                    });
                }
                return historyDatas;
            }
            
           else { return new List<HistoryData>(); }
        }

        private void btn_print_Click(object sender, EventArgs e)
        {
             DataGridViewHelper .Print_DataGridView(this.dgv_Data);
        }
    }
     
    
}
