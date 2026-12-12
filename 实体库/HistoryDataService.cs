using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using xbd.DataConvertLib;
using xbd.PressurizationStationPro;

namespace xbd.PressurizationSationPro
{
    /// <summary>
    /// 历史数据服务：负责 HisteryData 表的读写（表名以数据库里实际的 HisteryData 为准，注意少一个 o）。
    /// 写：主界面采集线程每秒调用一次 AddHistoryData()；
    /// 读：历史记录/数据报表窗体按时间段调用 GetHistoryDateByTime()。
    /// 数据库为 SQLite，连接字符串由 SQLiteService 在程序启动时统一设置。
    /// </summary>
    public class HistoryDataService
    {
        /// <summary>
        /// 向历史表插入一条记录。
        /// 用参数化 SQL（@参数名）而不是拼字符串，既能防注入，也能避免中文/时间格式问题。
        /// </summary>
        /// <param name="historyData">一条采集记录</param>
        /// <returns>受影响行数为 1 时返回 true</returns>
        public bool AddHistoryData(HistoryData historyData)
        {
            // 表名用库里实际的名字 HisteryData（当初建表时拼写少了个 o，代码这边统一跟着库走）
            // 字段顺序必须和下面的参数顺序对应：时间 → 压力 → 温度 → 水箱压力 → 液位 → 出口压力
            string sql = "insert into HisteryData (insertTime,PressureIn,PressureOut,TempIn1,TempIn2,TempOut,PressureTank1,PressureTank2,LeverTank1,LeverTank2,pressureTankout)values(@insertTime, @PressureIn, @PressureOut, @TempIn1, @TempIn2, @TempOut, @PressureTank1, @PressureTank2, @LeverTank1, @LeverTank2, @pressureTankout)";

            SQLiteParameter[] sQLiteParameters =new SQLiteParameter[]
            {
                new SQLiteParameter("@insertTime",historyData .insertTime.ToString("yyyy-MM-dd HH:mm:ss")),   // 统一成可排序的字符串格式
                new SQLiteParameter("@PressureIn",historyData.PressureIn),
                new SQLiteParameter("@PressureOut",historyData.PressureOut),
                new SQLiteParameter("@TempIn1",historyData.TempIn1),
                  new SQLiteParameter("@TempIn2",historyData.TempIn2),
                            new SQLiteParameter("@TempOut",historyData.TempOut),
                               new SQLiteParameter("@PressureTank1",historyData.PressureTank1),
                                  // 原来写成 " @PressureTank2"（带前导空格），SQL 里的 @PressureTank2 就匹配不上参数
                                  new SQLiteParameter("@PressureTank2",historyData.PressureTank2),
                                     new SQLiteParameter("@LeverTank1",historyData.LeverTank1),
                                        new SQLiteParameter("@LeverTank2",historyData.LeverTank2),
                                           new SQLiteParameter("@pressureTankout",historyData.pressureTankout),
                                           
            };
            try
            {
                // ExecuteNonQuery 返回受影响行数，插入成功即为 1
                return SQLiteHelper.ExecuteNonQuery(sql, sQLiteParameters) == 1;
            }
            catch (Exception)
            {
                // 这里是每秒执行一次的采集线程在调用：写库失败（如时间主键重复、库被锁）只返回 false，
                // 绝不能把异常抛回后台线程，否则未处理异常会直接把整个程序结束掉
                return false;
            }
        }

        /// <summary>
        /// 按时间段查询历史记录（左闭右闭，含起止时刻）。
        /// </summary>
        /// <param name="start">开始时间</param>
        /// <param name="end">结束时间</param>
        /// <returns>成功时 Content 为记录列表（可能为空列表）；失败时 Message 为异常信息</returns>
         public  OperateResult<List<HistoryData>> GetHistoryDateByTime(DateTime start ,DateTime end)

        {
            // between @start and @end 同时包含两端，SQLite 里时间以字符串存储，按字典序比较即是时间顺序
            // 表名跟着库走：HisteryData
            string sql = " select insertTime,PressureIn,PressureOut,TempIn1,TempIn2,TempOut,PressureTank1,PressureTank2,LeverTank1,LeverTank2,pressureTankout from HisteryData where insertTime between @start and @end";
            SQLiteParameter[] sQLiteParameters = new SQLiteParameter[]
            {
                new SQLiteParameter("@start",start), new SQLiteParameter ("@end" ,end),
            };
            SQLiteDataReader dataReader = null;
            try
            {
                dataReader = SQLiteHelper.ExecuteReader(sql,sQLiteParameters);
                List<HistoryData> historyDatas = new List<HistoryData>();
                // 逐行读取，把每条记录映射成 HistoryData 对象
                while (dataReader.Read()) 
                {
                    historyDatas.Add(new HistoryData() 
                    {
                        insertTime = Convert.ToDateTime(dataReader["insertTime"]),
                        PressureIn = dataReader["PressureIn"].ToString(),
                        PressureOut = dataReader["PressureOut"].ToString(),
                        TempIn1 = dataReader["TempIn1"].ToString() ,
                        TempIn2 = dataReader["TempIn2"].ToString(),
                        TempOut = dataReader["TempOut"].ToString(),
                        PressureTank1 = dataReader["PressureTank1"].ToString(),
                        PressureTank2 = dataReader["PressureTank2"].ToString(),
                        pressureTankout = dataReader["pressureTankout"].ToString(),
                        LeverTank1 = dataReader["LeverTank1"].ToString(),
                        LeverTank2 = dataReader["LeverTank2"].ToString(),
                        

                    });
                       
                }
                // 关闭读取器必须放在循环外面：若放在循环内，第一行读完就关掉，只能拿到一条记录
                dataReader.Close();
                return OperateResult.CreateSuccessResult(historyDatas);
            }
            catch (Exception ex)
            {
                // 查询失败（如数据库被占用、表不存在）把异常信息交给界面提示
                return OperateResult.CreateFailResult<List<HistoryData>>(ex.Message);
            }
            finally
            {
                // 异常路径也要关闭读器，否则 ExecuteReader 打开的连接会一直挂着（CloseConnection 不生效）
                if (dataReader != null && !dataReader.IsClosed) dataReader.Close();
            }

        }
        public OperateResult<DataTable> GetReportDataByCondition(string start, string end,List<string>condition,string DatatableName)
        {
            StringBuilder stringBuilder = new StringBuilder();
        
            stringBuilder.Append("Select ");
            stringBuilder.Append(string.Join(",", condition));
            stringBuilder.Append(" from HisteryData where insertTime between @Start and @End");

            SQLiteParameter[] parameters = new SQLiteParameter[]
                {
                    new SQLiteParameter("@Start", start),
                    new SQLiteParameter("@End", end),
                };



         try
            {
                DataSet dataSet = SQLiteHelper.GetDataSet(stringBuilder.ToString(), parameters, DatatableName);

                if (dataSet.Tables.Count > 0)

                    return OperateResult.CreateSuccessResult(dataSet.Tables[0]);

                else

                    return OperateResult.CreateFailResult<DataTable>("DataTable数量为0");
            }
      

          catch (Exception ex)
            {
                return OperateResult.CreateFailResult<DataTable>(ex.Message);
            }
        }
    }
}
