using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using xbd.DataConvertLib;
using xbd.PressurizationStationPro;


namespace xbd.PressurizationSationPro
{
    /// <summary>
    /// PLC 数据服务：界面层唯一与 PLC 打交道的入口。
    /// 提供两类能力：
    ///   1）读取：ReadPLCData() 一次性读 DB1 前 44 字节，解析成 plcData 对象；
    ///   2）控制：各种 XxxControl(bool) 方法，向 DB1 里的控制位置写"点动脉冲"。
    ///
    /// 【点动（脉冲）写法的原理】
    /// PLC 侧把控制位设计成"上升沿触发"：看到该位由 0 变 1 才执行一次动作。
    /// 所以这里每次下发都是：写 true → 等 50ms → 写 false，只留一个上升沿，
    /// 既保证了动作被触发，又不会让位一直保持 1 导致重复触发。
    /// </summary>
    public class plcDataServer
    {
        /// <summary>是否首次扫描。true 表示程序刚启动、从未连接过（首次连接不需要先断开重试）</summary>
        public bool isFirstScan { get; set; } = true;

        /// <summary>当前是否与 PLC 保持连接（界面上的连接指示灯直接绑定这个值）</summary>
        public bool isConnceted { get; set; } = false;

        /// <summary>预留属性（暂未使用）</summary>
        public int MyProperty3 { get; set; }

        /// <summary>连续读取失败次数，读取成功后清零</summary>
        public int ErrorTimes { get; set; }

        /// <summary>允许的连续失败次数，超过则认为掉线，触发重连</summary>
        public int AllowErrorTimes { get; set; } = 3;

        //私有字段
        /// <summary>S7 通信对象，负责实际的报文收发</summary>
        private S7NetLib s7Net = null;

        /// <summary>
        /// 按配置建立与 PLC 的连接。
        /// 每次都新建一个 S7NetLib 实例，避免复用已失效的旧连接。
        /// </summary>
        /// <param name="sysinfo">系统配置（含 IP、CPU 型号、机架号、插槽号）</param>
        /// <returns>成功/失败结果，失败时 Message 里带异常信息</returns>
        public OperateResult Connect(Sysinfo sysinfo)
        {
            s7Net = new S7NetLib(sysinfo.CpuType, sysinfo.IpAddress, sysinfo.Rock, sysinfo.Slot);
            return s7Net.Connect();
        }

        /// <summary>
        /// 断开与 PLC 的连接（掉线重连前先调用，释放底层 Socket）
        /// </summary>
        public void DisConnect( )
        {
            if (s7Net != null)
            {
                s7Net.Disconnect();
            }
        }

        /// <summary>
        /// 1# 进水泵 启动/停止。
        /// 启动位 DB1.DBX100.0，停止位 DB1.DBX100.1。
        /// </summary>
        /// <param name="value">true=启动，false=停止</param>
        /// <returns>两次写操作是否都成功</returns>
        public bool InPump1Control(bool value)
        {
            string startAddress = "DB1.DBX100.0";
            string stopAddress = "DB1.DBX100.1";
            string controlAddress=value? startAddress : stopAddress;   // 按动作选对应的地址
            bool result = s7Net.WriteVarable(controlAddress, true).IsSuccess;   // 置 1，制造上升沿
            Thread.Sleep(50);                                                   // 保持 50ms，保证 PLC 扫描到
            result &= s7Net.WriteVarable(controlAddress, false).IsSuccess;      // 复位，为下次触发做准备
            return result;
        }
        /// <summary>
        /// 2# 进水泵 启动/停止（启动 DB1.DBX100.2，停止 DB1.DBX100.3）
        /// </summary>
        /// <param name="value">true=启动，false=停止</param>
        public bool InPump2Control(bool value)
        {
            string startAddress = "DB1.DBX100.2";
            string stopAddress = "DB1.DBX100.3";
            string controlAddress = value ? startAddress : stopAddress;
            bool result = s7Net.WriteVarable(controlAddress, true).IsSuccess;    // 置 1
            Thread.Sleep(50);
            result &= s7Net.WriteVarable(controlAddress, false).IsSuccess;       // 复位
            return result;
        }

        /// <summary>
        /// 1# 循环泵 启动/停止（启动 DB1.DBX100.4，停止 DB1.DBX100.5）
        /// </summary>
        /// <param name="value">true=启动，false=停止</param>
        public bool CirclePump1Control(bool value)
        {
            string startAddress = "DB1.DBX100.4";
            string stopAddress = "DB1.DBX100.5";
            string controlAddress = value ? startAddress : stopAddress;
            bool result = s7Net.WriteVarable(controlAddress, true).IsSuccess;
            Thread.Sleep(50);
            result &= s7Net.WriteVarable(controlAddress, false).IsSuccess;
            return result;
        }

        /// <summary>
        /// 2# 循环泵 启动/停止（启动 DB1.DBX100.6，停止 DB1.DBX100.7）
        /// </summary>
        /// <param name="value">true=启动，false=停止</param>
        public bool CirclePump2Control(bool value)
        {
            string startAddress = "DB1.DBX100.6";
            string stopAddress = "DB1.DBX100.7";
            string controlAddress = value ? startAddress : stopAddress;
            bool result = s7Net.WriteVarable(controlAddress, true).IsSuccess;
            Thread.Sleep(50);
            result &= s7Net.WriteVarable(controlAddress, false).IsSuccess;
            return result;
        }

        /// <summary>
        /// 系统复位（DB1.DBX101.4）。
        /// 只写一个脉冲，PLC 收到后清除报警/故障状态。
        /// </summary>
        public bool SysReset( )
        {

            string controlAddress = "DB1.DBX101.4";
            bool result = s7Net.WriteVarable(controlAddress, true).IsSuccess;
            Thread.Sleep(50);
            result &= s7Net.WriteVarable(controlAddress, false).IsSuccess;
            return result;
        }

        /// <summary>
        /// 进水阀 开/关（开 DB1.DBX101.0，关 DB1.DBX101.1）
        /// </summary>
        /// <param name="value">true=打开，false=关闭</param>
        public bool ValveinControl(bool value)
        {
            string startAddress = "DB1.DBX101.0";
            string stopAddress = "DB1.DBX101.1";
            string controlAddress = value ? startAddress : stopAddress;
            bool result = s7Net.WriteVarable(controlAddress, true).IsSuccess;
            Thread.Sleep(50);
            result &= s7Net.WriteVarable(controlAddress, false).IsSuccess;
            return result;
        }

        /// <summary>
        /// 出水阀 开/关（开 DB1.DBX101.2，关 DB1.DBX101.3）
        /// </summary>
        /// <param name="value">true=打开，false=关闭</param>
        public bool ValveoutControl(bool value)
        {
            string startAddress = "DB1.DBX101.2";
            string stopAddress = "DB1.DBX101.3";
            string controlAddress = value ? startAddress : stopAddress;
            bool result = s7Net.WriteVarable(controlAddress, true).IsSuccess;
            Thread.Sleep(50);
            result &= s7Net.WriteVarable(controlAddress, false).IsSuccess;
            return result;
        }
        /// <summary>
        /// 批量读取 PLC 数据并解析成 plcData 对象。
        ///
        /// 【DB1 数据块布局】（共读 44 字节，一次报文全取，减少通信次数）
        ///   字节 0        ：8 个状态位 DB1.DBX0.0 ~ DB1.DBX0.7
        ///   字节 4 / 8    ：进口压力 / 出口压力       （DB1.DBD4、DB1.DBD8，REAL 4 字节）
        ///   字节 12 / 16  ：进口温度1 / 进口温度2
        ///   字节 20       ：出口温度
        ///   字节 24 / 28  ：1# / 2# 水箱压力
        ///   字节 32 / 36  ：1# / 2# 水箱液位
        ///   字节 40       ：水箱出口压力
        /// 注意：REAL 类型在 S7 里是大端序，FloatLib 内部已做字节反转处理。
        /// </summary>
        /// <returns>成功时 Content 为解析好的 plcData；失败时 Message 带原因</returns>
        public OperateResult<plcData> ReadPLCData()
        {
            // 批量读取 44 个字节（覆盖上面所有模拟量 + 状态位）
            int byteCount = 44;

            // 读 DB1，从第 0 字节开始，共 byteCount 字节
            var result = this.s7Net.ReadByteArry(xbd.s7netplus.DataType.DataBlock, 1, 0, byteCount);

            // 成功且长度符合预期才解析，防止 PLC 返回短报文时越界
            if (result.IsSuccess && result.Content.Length == byteCount)
            {
                // 数据解析
                plcData plcData = new plcData();

                // 布尔解析 DB1.DBX0.0 先确定类，再确定方法
                // 参数说明：(字节数组, 字节下标, 位下标)，第 0 字节的第 0~7 位依次对应 8 个状态
                plcData.InPump1State = BitLib.GetBitFromByteArray(result.Content, 0, 0);      // 1# 进水泵运行
                plcData.InPump2State = BitLib.GetBitFromByteArray(result.Content, 0, 1);      // 2# 进水泵运行
                plcData.CirclePump1State = BitLib.GetBitFromByteArray(result.Content, 0, 2);  // 1# 循环泵运行
                plcData.CirclePump2State = BitLib.GetBitFromByteArray(result.Content, 0, 3);  // 2# 循环泵运行
                plcData.ValveInState = BitLib.GetBitFromByteArray(result.Content, 0, 4);      // 进水阀开到位
                plcData.ValveOutState = BitLib.GetBitFromByteArray(result.Content, 0, 5);     // 出水阀开到位
                plcData.SysRunState = BitLib.GetBitFromByteArray(result.Content, 0, 6);       // 系统运行中
                plcData.SysAlarmState = BitLib.GetBitFromByteArray(result.Content, 0, 7);     // 系统报警

                // 浮点数解析 DB1.DBD4 起，每个 REAL 占 4 字节，下标即字节偏移
                plcData.PressureIn = FloatLib.GetFloatFromByteArray(result.Content, 4);       // 进口压力 bar
                plcData.PressureOut = FloatLib.GetFloatFromByteArray(result.Content, 8);      // 出口压力 bar
                plcData.TempIn1 = FloatLib.GetFloatFromByteArray(result.Content, 12);         // 进口温度1 ℃
                plcData.TempIn2 = FloatLib.GetFloatFromByteArray(result.Content, 16);         // 进口温度2 ℃
                plcData.TempOut = FloatLib.GetFloatFromByteArray(result.Content, 20);         // 出口温度 ℃
                plcData.PressureTank1 = FloatLib.GetFloatFromByteArray(result.Content, 24);   // 1# 水箱压力
                plcData.PressureTank2 = FloatLib.GetFloatFromByteArray(result.Content, 28);   // 2# 水箱压力
                plcData.LevelTank1 = FloatLib.GetFloatFromByteArray(result.Content, 32);      // 1# 水箱液位 m
                plcData.LevelTank2 = FloatLib.GetFloatFromByteArray(result.Content, 36);      // 2# 水箱液位 m
                plcData.PressureTankOut = FloatLib.GetFloatFromByteArray(result.Content, 40); // 水箱出口压力

                // 修复报错：显式指定泛型类型 <PlcData>
                return OperateResult.CreateSuccessResult<plcData>(plcData);
            }
            else
            {
                // 修复报错：确保这里返回失败结果
                // 失败时把底层报文的错误信息透传给上层，便于界面提示"检查 PLC 连接"
                return OperateResult.CreateFailResult<plcData>(result.Message);
            }
        }
    }
}
