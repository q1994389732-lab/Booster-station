# 智慧加压站 SCADA 监控系统

基于 **.NET Framework 4.7.2 + WinForms** 的工业上位机软件，面向加压站 / 泵站的实时监控与远程控制。

系统通过西门子 S7 协议与现场 PLC 通讯，周期采集压力、流量、液位、温度等工艺参数，以自绘仪表和工艺图元呈现，并支持泵阀远程操作、分级报警、历史数据存储、Excel 报表导出与用户权限管理。

---

## 功能特性

### 实时监控
- 500 ms 定时刷新，工艺量以仪表盘、液位计、温度计、流动动画等图元动态呈现
- PLC 连接状态指示灯、系统时间、通讯异常提示
- 无操作息屏、超时自动注销两项安防策略，时长可配置

### PLC 通讯
- 基于二次封装的 S7 客户端，支持 **S7-200 / S7-200 Smart / S7-300 / S7-400 / S7-1200 / S7-1500 / Logo 0BA8**
- 通讯参数（IP 地址、CPU 型号、机架号、插槽号）通过 INI 文件配置，更换现场无需改代码
- 方法统一返回 `OperateResult` 风格，调用方以 `IsSuccess` 判断，避免界面层到处写 `try/catch`
- 所有报文收发走同一把锁串行化，防止采集线程与界面线程并发读写导致 PDU 串包

### 设备控制
- 泵启停、阀门开度调节，操作直接下发写 PLC 指令
- 关键操作二次确认，防止误触

### 报警管理
- 未确认报警与已确认报警两级弹窗
- 报警记录持久化存储，支持查询

### 历史数据与报表
- SQLite 本地存储，采集线程按分钟粒度写入历史表
- 历史数据按时间段、设备条件筛选查询
- MiniExcel 导出 Excel 报表，支持打印预览

### 用户与安防
- 登录窗展示用户列表，校验密码后进入主界面
- 管理员 / 操作员两级角色权限
- 密码加密存储（`StringSecurityHelper`）
- 开机自启动可配

### 现场视频
- AForge.NET 采集 USB 摄像头或采集卡画面

---

## 技术栈

| 类别 | 选型 |
|---|---|
| 运行时 | .NET Framework 4.7.2 |
| 界面框架 | WinForms |
| 编程语言 | C# |
| 数据库 | SQLite（System.Data.SQLite） |
| PLC 通讯 | 西门子 S7 协议（`xbd.s7netplus`） |
| 视频采集 | AForge.NET 2.2.5 |
| 报表导出 | MiniExcel 1.28.5 |

---

## 项目结构

```
xbd.PressurizationSationPro/
├── Program.cs                     程序入口：全局异常兜底、SQLite 初始化、登录校验、启动主窗体
├── App.config                     程序配置与程序集绑定重定向
├── 界面层/                        窗体层（主界面、登录、参数设置、报表、用户管理、阀门控制、报警）
│   ├── Frm.cs                     监控主界面
│   ├── FrmLogin.cs                登录窗
│   ├── FrmParamSet.cs             参数设置
│   ├── FrmValveControl.cs         阀门控制
│   ├── FrmMsgNoAck.cs             未确认报警
│   ├── FrmMsgWithAck.cs           已确认报警
│   ├── FrmUserManage.cs           用户管理
│   ├── FrmReport.cs               数据报表
│   └── MeterShow.cs               仪表展示
├── 通信层/
│   └── S7NetLib.cs                西门子 S7 通讯封装（含线程锁与失败重试）
├── 实体库/                        数据服务层
│   ├── plcDataServer.cs           PLC 数据块读写
│   ├── HistoryDataService.cs      历史数据服务
│   ├── SysInfoService.cs          系统与通讯参数读取
│   ├── sysAdminServer.cs          用户与角色
│   └── SQLiteService.cs           SQLite 基础访问
├── 数据层/                        实体模型（plcData / HistoryData / Sysinfo / sysAdmin）
├── 工具库/                        通用工具
│   ├── IniConfigHelper.cs         INI 读写
│   ├── SQLiteHelper.cs            数据库辅助
│   ├── CameraHelper.cs            摄像头
│   ├── StringSecurityHelper.cs    字符串加密
│   └── DataGridViewHelper.cs      表格控件辅助
├── xbd.s7netplus/                 S7 协议实现（Plc 类、报文拼装、CpuType 枚举）
├── xbd.DataConvertLib/            字节数组与数据类型互转
├── xbd.ControlLib/                自绘工业控件库
└── libs/                          本地引用 DLL
```

### 自绘控件库（xbd.ControlLib）

19 个工业图元，全部继承 `xbdControlBase`，支持设计器拖放：

`xbdAnalogMeter` 指针仪表 · `xbdDialPlate` 刻度盘 · `xbdGauge` 圆形表 · `xbdGaugeLinear` 线性表 · `xbdDashBoard` 仪表板 · `xbdThermometer` 温度计 · `xbdBattery` 电量 · `xbdProgress` 进度条 · `xbdFlowControl` 流动动画 · `xbdWave` 波形 · `xbdPump` 水泵 · `xbdValve` 阀门 · `xbdMotor` 电机 · `xbdLed` 指示灯 · `xbdSwitch` 开关 · `xbdToggle` 切换键 · `xbdState` 状态标识 · `xbdHeadPanel` 顶部面板

---

## 分层设计

| 层 | 目录 | 职责 |
|---|---|---|
| 表现层 | `界面层/` | 画面呈现、用户交互、报警弹窗 |
| 通讯层 | `通信层/` | S7 报文收发、连接管理、读写串行化 |
| 业务服务 | `实体库/` | 数据采集调度、历史落库、参数与用户管理 |
| 数据模型 | `数据层/` | 实体定义 |
| 基础设施 | `工具库/`、`xbd.*` | INI、SQLite、加解密、类型转换、自绘控件 |

主界面职责划分：定时器负责界面刷新与安防策略，后台线程负责 PLC 循环采集并通过 `Invoke` 回主线程更新控件，操作按钮与工艺图元最终都落到 `plcDataServer` 下发写指令。

---

## 环境要求

- Windows 7 SP1 / Windows 10 / Windows 11
- .NET Framework 4.7.2
- Visual Studio 2019 及以上（需勾选「.NET 桌面开发」工作负载）

---

## 快速开始

```bash
git clone git@github.com:q1994389732-lab/Booster-station.git
```

1. 用 Visual Studio 打开 `xbd.PressurizationSationPro.sln`
2. 等待 NuGet 包还原（AForge、MiniExcel 等）
3. 直接 F5 启动，首次运行会在程序目录生成 `DataBaes\PressurizationSationProDB` 数据库
4. 在参数设置界面填写 PLC 的 IP、机架号、插槽号后保存
5. 与 PLC 建立连接后，主界面开始刷新实时数据

> 未连接实际 PLC 时程序可正常启动，但工艺数据不会刷新，属预期行为。

---

## 配置说明

参数保存在程序目录的 INI 配置文件中，由 `IniConfigHelper` 读写：

| 节点 | 键 | 说明 |
|---|---|---|
| `通信参数` | `ip地址` | PLC 的 IP，默认 `192.168.10.100` |
| `通信参数` | `cpu类型` | 对应 `CpuType` 枚举（S7200 / S7300 / S71200 等） |
| `通信参数` | `机架号` | Rack，S7-300/400 常用 0 |
| `通信参数` | `插槽号` | Slot，S7-300 常用 2，S7-1200/1500 常用 1 |
| `系统参数` | `开机启动` | `1` 为开机自启 |
| `系统参数` | `息屏时间` | 无操作息屏秒数 |
| `系统参数` | `注销时间` | 超时自动注销秒数 |
| `系统参数` | `摄像头` | 摄像头设备序号 |

---

## 说明

- `DataBaes/`、`Log/`、`bin/`、`obj/`、`packages/` 均已排除在版本库外，属运行时产物
- 数据库文件为本地 SQLite，换机部署需重新初始化
- 本项目为学习与工程实践用途，未指定开源许可证
