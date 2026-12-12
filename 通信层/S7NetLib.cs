using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using xbd.s7netplus;
using xbd.DataConvertLib;
using DataType = xbd.s7netplus.DataType;
using System.Diagnostics.Eventing.Reader;

namespace xbd.PressurizationSationPro
{
    /// <summary>
    /// 西门子 S7 通信封装（对 xbd.s7netplus 的再包一层）。
    /// 为什么要再包一层：底层 Plc 类出错是直接抛异常，界面层用起来很容易崩；
    /// 这里把所有方法统一改成"返回 OperateResult"的风格——成功带数据、失败带消息，
    /// 调用方用 IsSuccess 判断即可，不用到处写 try/catch。
    ///
    /// 线程安全：所有读写都走同一把锁 objlock，因为 S7 的 PDU 报文是一问一答的，
    /// 采集线程和界面线程同时读写会串包，必须串行化。
    /// </summary>
    public class S7NetLib
    {
        /// <summary>全局锁对象，保证同一时刻只有一个线程在用 TCP 连接收发报文</summary>
        private static object objlock = new object();
        /// <summary>底层 S7 通信实例（xbd.s7netplus.Plc）</summary>
        private Plc siemens;
        /// <summary>CPU 型号（S7-200/300/400/1200/1500），决定报文格式</summary>
        public CpuType CpuType { get; set; }
        /// <summary>PLC 的 IP 地址，如 192.168.10.100</summary>
        public string IPAddress { get; set; }
        /// <summary>机架号（Rack），S7-1500 通常为 0</summary>
        public short Rack { get; set; }

        /// <summary>插槽号（Slot），S7-1500 通常为 0 或 1，S7-300 通常为 2</summary>
        public short Slot { get; set; }
        /// <summary>
        /// 无参构造函数。仅用于"先创建对象、再逐个赋属性"的用法（例如构造主窗体时的试连接）。
        /// </summary>
        public S7NetLib()
        {

        }
        /// <summary>
        /// 有参构造函数：一次性给全通信参数，创建后可以直接 Connect()。
        /// </summary>
        /// <param name="cpuType">CPU 型号</param>
        /// <param name="iPAddress">PLC 的 IP 地址</param>
        /// <param name="rack">机架号</param>
        /// <param name="slot">插槽号</param>
        public S7NetLib( CpuType cpuType, string iPAddress, short rack, short slot)
        {
            
            CpuType = cpuType;
            IPAddress = iPAddress;
            this.Rack = rack;
            this.Slot = slot;
        }

        /// <summary>
        /// 建立与 PLC 的连接。
        /// 如果已经连着一个，会先关掉旧的再建新的，避免 Socket 泄漏。
        /// </summary>
        /// <returns>成功返回 success；失败返回 fail，Message 为异常信息（如超时、拒绝连接）</returns>
        public OperateResult Connect()
        {
            try
            {
                // 旧连接还在就关掉，防止重复占用端口
                if (this.siemens != null && this.siemens.IsConnected)
                {
                    this.siemens.Close();
                }
                siemens = new Plc(this.CpuType, this.IPAddress, this.Rack, this.Slot);
                siemens.Open();   // 内部会完成 TCP 连接 + COTP 连接 + 协商 PDU 长度
                return OperateResult.CreateSuccessResult();
            }
            catch (Exception ex)
            {

                return OperateResult.CreateFailResult(ex.Message);
            }


        }

        /// <summary>
        /// 断开与 PLC 的连接。没有连接时什么都不做，可以安全重复调用。
        /// </summary>
        public void Disconnect()
        {
            if (this.siemens != null && this.siemens.IsConnected)
            { this.siemens.Close(); }
        }
        /// <summary>
        /// 读取一段连续的字节（数据块读取的核心方法）。
        /// </summary>
        /// <param name="dataType">区域类型，本项目固定用 DataBlock（即 DB 块）</param>
        /// <param name="db">DB 块号，本项目为 1</param>
        /// <param name="start">起始字节偏移，例如 0 表示从 DB1.DBB0 开始</param>
        /// <param name="count">要读取的字节数</param>
        /// <returns>成功时 Content 为读到的字节数组；失败时 Message 说明原因</returns>
        public OperateResult<byte[]> ReadByteArry(DataType dataType, int db, int start, int count)
        {
            if (this.siemens != null && this.siemens.IsConnected)
            {
                try
                {
                    lock (objlock)   // 串行化，防止与其他线程的报文交叉
                    {
                        return OperateResult.CreateSuccessResult(siemens.ReadBytes(dataType, db, start, count));
                    }
                }
                catch (Exception ex)
                {
                    return OperateResult.CreateFailResult<byte[]>("读取失败" + ex.Message);
                }
            }
            else
            {
                // 没连接就不用发报文了，直接返回失败，省一次超时等待
                return OperateResult.CreateFailResult<byte[]>("检查plc是否连接正常");
            }
        }
        /// <summary>
        /// 按地址字符串读取单个变量，例如 "DB1.DBD4"、"M10.0"。
        /// 适合少量、零散读取；批量数据建议用 ReadByteArry 一次读回再解析。
        /// </summary>
        /// <param name="VarAddress">S7 绝对地址字符串</param>
        /// <returns>成功时 Content 为解析后的对象（boxed），需要自行转换成目标类型</returns>
        public OperateResult<object> ReadVarable(string VarAddress)
        {
            if (this.siemens != null && this.siemens.IsConnected)
            {
                try
                {
                    lock (objlock)
                    {
                        return OperateResult.CreateSuccessResult(siemens.Read(VarAddress));
                    }
                }
                catch (Exception ex)
                {
                    return OperateResult.CreateFailResult<object>("读取失败" + ex.Message);
                }
            }
            else
            {
                return OperateResult.CreateFailResult<object>("检查plc是否连接正常");
            }
        }
        /// <summary>
        /// 按"类"读取整个数据块：传入一个所有字段都是 public 属性的类，
        /// 库会按属性声明顺序自动计算偏移并逐个填充，适合结构固定的工艺数据。
        /// </summary>
        /// <param name="ab">DB 块号</param>
        /// <param name="start">起始字节偏移</param>
        /// <returns>成功时 Content 为填充好的对象实例</returns>
        public OperateResult<T> ReadClass<T>(int ab, int start ) where T : class
        {
            if (this.siemens != null && this.siemens.IsConnected)
            {
                try
                {
                    lock (objlock)
                    {
                        return OperateResult.CreateSuccessResult(siemens.ReadClass<T>( ab,  start));
                    }
                }
                catch (Exception ex)
                {
                    return OperateResult.CreateFailResult<T>("读取失败" + ex.Message);
                }
            }
            else
            {
                return OperateResult.CreateFailResult<T>("检查plc是否连接正常");
            }
        }

        /// <summary>
        /// 按地址字符串写入单个变量。设备控制指令（启泵/停泵/开关阀）都走这里。
        /// </summary>
        /// <param name="Address">S7 绝对地址，如 "DB1.DBX100.0"</param>
        /// <param name="vale">要写入的值，类型必须与地址对应的 PLC 类型一致（如位写 bool）</param>
        /// <returns>成功/失败结果</returns>
        public OperateResult WriteVarable(string Address , object vale) 
        {
            if (this.siemens != null && this.siemens.IsConnected)
            {
                try
                {
                    lock (objlock)
                    {
                        siemens.Write(Address, vale);
                        return OperateResult.CreateSuccessResult();

                    }
                }
                catch (Exception ex)
                {
                    return OperateResult.CreateFailResult("读取失败" + ex.Message);
                }
            }
            else
            {
                return OperateResult.CreateFailResult("检查plc是否连接正常");
            }
        }
    }
}
