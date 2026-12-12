using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace xbd.DataConvertLib
{

    /// <summary>
    /// DataFormat：字节顺序（大小端 / 字内字节交换）的枚举。<br/>
    /// 用 A、B、C、D 四个字母表示数据从高字节到低字节的排列，第一个字母是最高字节。<br/>
    /// 例如一个 32 位整数 0x12345678 在内存中的标准大端排列为 A=0x12、B=0x34、C=0x56、D=0x78。<br/>
    /// 通讯时如果设备与上位机的排列不一致，读出来的数值就会错位，需要按实际情况指定本枚举。
    /// </summary>
    [Description("字节顺序，大小端")]
    public enum DataFormat
    {
        /// <summary>
        /// 按照顺序排序
        /// </summary>
        [Description("按照顺序排序")]
        ABCD = 0,   // 0：大端顺序，高字节在前（A 最高、D 最低），S7/Modbus 的默认习惯
        /// <summary>
        /// 按照单字反转
        /// </summary>
        [Description("按照单字反转")] 
        BADC = 1,   // 1：每个 16 位字内高低字节互换，字与字的先后不变（AB 变 BA，CD 变 DC）
        /// <summary>
        /// 按照双字反转
        /// </summary>
        [Description("按照双字反转")] 
        CDAB = 2,   // 2：两个 16 位字的先后互换，字内字节顺序不变（ABCD 变 CDAB）
        /// <summary>
        /// 按照倒序排序
        /// </summary>
        [Description("按照倒序排序")] 
        DCBA = 3,   // 3：小端顺序，低字节在前（A 变最低、D 变最高），x86 内存的默认布局
    }

    /// <summary>
    /// DataType：常规（标量）数据类型的枚举。<br/>
    /// 用于在“按类型解释一段字节”的场景中做分发，例如 MigrationLib 的线性转换、写入前的范围校验。
    /// 名称与 C# 基本类型基本一一对应。
    /// </summary>
    [Description("常规数据类型")]
    public enum DataType
    {
        /// <summary>
        /// 布尔类型
        /// </summary>
        [Description("布尔类型")] 
        Bool,       // 0：BOOL，占 1 位，用 true/false 表示
        /// <summary>
        /// 字节类型
        /// </summary>
        [Description("字节类型")]
        Byte,       // 1：BYTE，8 位无符号，范围 0~255
        /// <summary>
        /// 有符号16位短整型
        /// </summary>
        [Description("有符号16位短整型")]
        Short,      // 2：INT，16 位有符号，范围 -32768~32767
        /// <summary>
        /// 无符号16位短整型
        /// </summary>
        /// 
        [Description("无符号16位短整型")]
        UShort,     // 3：WORD，16 位无符号，范围 0~65535
        /// <summary>
        /// 有符号32位短整型
        /// </summary>
        /// 
        [Description("有符号32位短整型")]
        Int,        // 4：DINT，32 位有符号，范围 ±21 亿
        /// <summary>
        /// 无符号32位短整型
        /// </summary>
        [Description("无符号32位短整型")]
        UInt,       // 5：UDINT，32 位无符号，范围 0~4294967295
        /// <summary>
        /// 32位单精度浮点数
        /// </summary>
        [Description("32位单精度浮点数")]
        Float,      // 6：REAL，32 位 IEEE 754 单精度浮点
        /// <summary>
        /// 64位双精度浮点数
        /// </summary>
        [Description("64位双精度浮点数")]
        Double,     // 7：LREAL，64 位 IEEE 754 双精度浮点
        /// <summary>
        /// 有符号64位长整型
        /// </summary>
        [Description("有符号64位长整型")]
        Long,       // 8：LINT，64 位有符号整数
        /// <summary>
        /// 无符号64位长整型
        /// </summary>
        [Description("无符号64位长整型")]
        ULong,      // 9：ULINT，64 位无符号整数
        /// <summary>
        /// 字符串类型
        /// </summary>
        [Description("字符串类型")]
        String,     // 10：STRING，定长字符数组
        /// <summary>
        /// 字节数组
        /// </summary>
        [Description("字节数组")]
        ByteArray,  // 11：BYTE 数组，按原始字节处理
        /// <summary>
        /// 16进制字符串
        /// </summary>
        [Description("16进制字符串")]
        HexString   // 12：十六进制文本形式，如 "0A FF 10"
    }

    /// <summary>
    /// ComplexDataType：复杂（结构化 / 数组）数据类型的枚举。<br/>
    /// 相比 DataType，多了有符号字节、宽字符（WString）、结构体以及各类数组，
    /// 用于描述 PLC 变量表中更复杂的数据结构，方便按类型递归解析内存映像。
    /// </summary>
    [Description("复杂数据类型")]
    public enum ComplexDataType
    {
        /// <summary>
        /// 布尔
        /// </summary>
        [Description("布尔")] 
        Bool,           // 0：BOOL，1 位
        /// <summary>
        /// 无符号字节
        /// </summary>
        [Description("无符号字节")] 
        Byte,           // 1：BYTE，8 位无符号
        /// <summary>
        /// 有符号字节
        /// </summary>
        [Description("有符号字节")] 
        SByte,          // 2：SINT，8 位有符号，范围 -128~127
        /// <summary>
        /// 有符号16位整型
        /// </summary>
        [Description("有符号16位整型")] 
        Short,          // 3：INT，16 位有符号
        /// <summary>
        /// 无符号16位整型
        /// </summary>
        [Description("无符号16位整型")] 
        UShort,         // 4：WORD，16 位无符号
        /// <summary>
        /// 有符号32位整型
        /// </summary>
        [Description("有符号32位整型")] 
        Int,            // 5：DINT，32 位有符号
        /// <summary>
        /// 无符号32位整型
        /// </summary>
        [Description("无符号32位整型")] 
        UInt,           // 6：UDINT，32 位无符号
        /// <summary>
        /// 32位浮点型
        /// </summary>
        [Description("32位浮点型")] 
        Float,          // 7：REAL，32 位单精度浮点
        /// <summary>
        /// 64位浮点型
        /// </summary>
        [Description("64位浮点型")] 
        Double,         // 8：LREAL，64 位双精度浮点
        /// <summary>
        /// 有符号64位整型
        /// </summary>
        [Description("有符号64位整型")] 
        Long,           // 9：LINT，64 位有符号
        /// <summary>
        /// 无符号64位整型
        /// </summary>
        [Description("无符号64位整型")] 
        ULong,          // 10：ULINT，64 位无符号
        /// <summary>
        /// 字符串
        /// </summary>
        [Description("字符串")] 
        String,         // 11：STRING，单字节字符（ANSI/GBK）
        /// <summary>
        /// 超文本字符串
        /// </summary>
        [Description("超文本字符串")] 
        WString,        // 12：WSTRING，宽字符（UTF-16，每字符 2 字节）
        /// <summary>
        /// 结构体
        /// </summary>
        [Description("结构体")] 
        Struct,         // 13：STRUCT，由多个成员按偏移组成
        /// <summary>
        /// 布尔数组
        /// </summary>
        [Description("布尔数组")] 
        BoolArray,      // 14：Array of BOOL，按位打包存放
        /// <summary>
        /// 无符号字节数组
        /// </summary>
        [Description("无符号字节数组")] 
        ByteArray,      // 15：Array of BYTE
        /// <summary>
        /// 有符号字节数组
        /// </summary>
        [Description("有符号字节数组")] 
        SByteArray,     // 16：Array of SINT
        /// <summary>
        /// 有符号16位整型数组
        /// </summary>
        [Description("有符号16位整型数组")] 
        ShortArray,     // 17：Array of INT
        /// <summary>
        /// 无符号16位整型数组
        /// </summary>
        [Description("无符号16位整型数组")] 
        UShortArray,    // 18：Array of WORD
        /// <summary>
        /// 有符号32位整型数组
        /// </summary>
        [Description("有符号32位整型数组")] 
        IntArray,       // 19：Array of DINT
        /// <summary>
        /// 无符号32位整型数组
        /// </summary>
        [Description("无符号32位整型数组")] 
        UIntArray,      // 20：Array of UDINT
        /// <summary>
        /// 32位浮点数数组
        /// </summary>
        [Description("32位浮点数数组")] 
        FloatArray,     // 21：Array of REAL
        /// <summary>
        /// 64位浮点数数组
        /// </summary>
        [Description("64位浮点数数组")] 
        DoubleArray,    // 22：Array of LREAL
        /// <summary>
        /// 64位有符号整型数组
        /// </summary>
        [Description("64位有符号整型数组")] 
        LongArray,      // 23：Array of LINT
        /// <summary>
        /// 64位无符号整型数组
        /// </summary>
        [Description("64位无符号整型数组")]
        ULongArray,     // 24：Array of ULINT
        /// <summary>
        /// 字符串数组
        /// </summary>
        [Description("字符串数组")] 
        StringArray,    // 25：Array of STRING
        /// <summary>
        /// 超文本字符串数组
        /// </summary>
        [Description("超文本字符串数组")] 
        WStringArray,   // 26：Array of WSTRING
    }

}
