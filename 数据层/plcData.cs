using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace xbd.PressurizationSationPro
{
    /// <summary>
    /// PLC 实时数据模型（一次采集的结果）。
    /// 由 plcDataServer.ReadPLCData() 逐字节解析后填充，再由主界面的 UpdataUidata() 显示到控件上。
    /// 字段顺序与 DB1 的物理布局一致：先 8 个状态位，再 10 个 REAL 模拟量。
    /// </summary>
    public class plcData
    {

 
        // ===== 状态位（BOOL，DB1.DBX0.0 ~ DB1.DBX0.7）=====
        /// <summary>2# 进水泵运行状态</summary>
        public bool InPump2State { get; set; }
        /// <summary>1# 进水泵运行状态</summary>
        public bool InPump1State { get; set; }
        /// <summary>1# 循环泵运行状态</summary>
        public bool CirclePump1State { get; set; }
        /// <summary>2# 循环泵运行状态</summary>
        public bool CirclePump2State { get; set; }
        /// <summary>进水阀开到位（true=已打开）</summary>
        public bool ValveInState { get; set; }
        /// <summary>出水阀开到位（true=已打开）</summary>
        public bool ValveOutState { get; set; }
        /// <summary>系统运行状态（true=运行中）</summary>
        public bool SysRunState { get; set; }
        /// <summary>系统报警状态（true=有报警）</summary>
        public bool SysAlarmState { get; set; }

        // ===== 模拟量（REAL，每个占 4 字节，从 DB1.DBD4 开始）=====
        /// <summary>进口压力，单位 bar</summary>
        public float PressureIn { get; set; }
        /// <summary>出口压力，单位 bar</summary>
        public float PressureOut { get; set; }
        /// <summary>进口温度 1，单位 ℃</summary>
        public float TempIn1 { get; set; }
        /// <summary>进口温度 2，单位 ℃</summary>
        public float TempIn2 { get; set; }
        /// <summary>出口温度，单位 ℃</summary>
        public float TempOut { get; set; }
        /// <summary>1# 水箱压力，单位 bar</summary>
        public float PressureTank1 { get; set; }
        /// <summary>2# 水箱压力，单位 bar</summary>
        public float PressureTank2 { get; set; }
        /// <summary>1# 水箱液位，单位 m（界面柱状图按 0~2m 换算成百分比）</summary>
        public float LevelTank1 { get; set; }
        /// <summary>2# 水箱液位，单位 m</summary>
        public float LevelTank2 { get; set; }
        /// <summary>水箱出口压力，单位 bar</summary>
        public float PressureTankOut { get; set; }


    }
}
