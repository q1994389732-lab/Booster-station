namespace xbd.s7netplus
{
    /// <summary>
    /// 西门子 PLC 地址字符串的解析结果封装，例如 "DB1.DBX0.0"、"DB20.DBD200"、"MB20"、"T45"、"C3"。
    /// <para>中文说明：把地址字符串拆成 区域类型(DataType) + 区域编号(dbNumber) + 起始字节(startByte) +</para>
    /// <para>位号(bitNumber) + 变量类型(VarType)，供 Read(string)/Write(string,object) 直接使用。</para>
    /// </summary>
    internal class PLCAddress
    {
        private DataType dataType;
        private int dbNumber;
        private int startByte;
        private int bitNumber;
        private VarType varType;

        /// <summary>内存区类型：DataBlock(DB) / Input(I,E) / Output(Q,A) / Memory(M) / Timer(T) / Counter(C,Z)。</summary>
        public DataType DataType
        {
            get => dataType;
            set => dataType = value;
        }

        /// <summary>区域编号：DB 块号（DB1 则为 1）；非 DB 区域一般为 0。</summary>
        public int DbNumber
        {
            get => dbNumber;
            set => dbNumber = value;
        }

        /// <summary>起始字节偏移（按字节计），例如 DB1.DBW200 为 200。</summary>
        public int StartByte
        {
            get => startByte;
            set => startByte = value;
        }

        /// <summary>位号（0-7）；非位地址时为 -1。</summary>
        public int BitNumber
        {
            get => bitNumber;
            set => bitNumber = value;
        }

        /// <summary>变量类型：Bit / Byte / Word / DWord / Timer / Counter 等，决定读取字节数与解码方式。</summary>
        public VarType VarType
        {
            get => varType;
            set => varType = value;
        }

        /// <summary>解析地址字符串并填充各字段。</summary>
        /// <param name="address">形如 "DB1.DBX0.0"、"MB20"、"T45" 的地址字符串。</param>
        /// <exception cref="InvalidAddressException">地址格式非法时抛出。</exception>
        public PLCAddress(string address)
        {
            Parse(address, out dataType, out dbNumber, out varType, out startByte, out bitNumber);
        }

        /// <summary>
        /// 解析西门子地址字符串。支持的形式：
        /// <para>DB 区：DBn.DBBx(字节) / DBn.DBWx(字) / DBn.DBDx(双字) / DBn.DBXx.y(位)，n 为 DB 号，x 为字节偏移，y 为位号 0-7；</para>
        /// <para>输入区：IB/IW/ID 或 EB/EW/ED，以及位地址 I0.1、E0.1；</para>
        /// <para>输出区：QB/QW/QD、AB/AW/AD、OB/OW/OD，以及位地址 Q0.1、A0.1；</para>
        /// <para>标志位：MB/MW/MD 以及 M0.1；定时器 T45；计数器 C3 / Z3。</para>
        /// </summary>
        /// <param name="input">地址字符串。</param>
        /// <param name="dataType">输出：内存区类型。</param>
        /// <param name="dbNumber">输出：DB 号（非 DB 区为 0）。</param>
        /// <param name="varType">输出：变量类型。</param>
        /// <param name="address">输出：起始字节偏移。</param>
        /// <param name="bitNumber">输出：位号 0-7，非位地址时为 -1。</param>
        /// <exception cref="InvalidAddressException">前缀无法识别、缺少小数点或位号大于 7 时抛出。</exception>
        public static void Parse(string input, out DataType dataType, out int dbNumber, out VarType varType, out int address, out int bitNumber)
        {
            bitNumber = -1;
            dbNumber = 0;

            // 先按前两个字符判断是否为带宽度标识的地址（DBB/DBW/DBD/DBX、IB/IW/ID ...）
            switch (input.Substring(0, 2))
            {
                // DB 块地址：DB<号>.<宽度标识><字节>[(.位)]，例如 DB1.DBW200
                case "DB":
                    string[] strings = input.Split(new char[] { '.' });
                    if (strings.Length < 2)
                        throw new InvalidAddressException("To few periods for DB address");

                    dataType = DataType.DataBlock;
                    dbNumber = int.Parse(strings[0].Substring(2));
                    address = int.Parse(strings[1].Substring(3));

                    string dbType = strings[1].Substring(0, 3);
                    switch (dbType)
                    {
                        case "DBB":
                            varType = VarType.Byte;
                            return;
                        case "DBW":
                            varType = VarType.Word;
                            return;
                        case "DBD":
                            varType = VarType.DWord;
                            return;
                        case "DBX":
                            bitNumber = int.Parse(strings[2]);
                            if (bitNumber > 7)
                                throw new InvalidAddressException("Bit can only be 0-7");
                            varType = VarType.Bit;
                            return;
                        default:
                            throw new InvalidAddressException();
                    }
                case "IB":
                case "EB":
                    // Input byte
                    dataType = DataType.Input;
                    dbNumber = 0;
                    address = int.Parse(input.Substring(2));
                    varType = VarType.Byte;
                    return;
                case "IW":
                case "EW":
                    // Input word
                    dataType = DataType.Input;
                    dbNumber = 0;
                    address = int.Parse(input.Substring(2));
                    varType = VarType.Word;
                    return;
                case "ID":
                case "ED":
                    // Input double-word
                    dataType = DataType.Input;
                    dbNumber = 0;
                    address = int.Parse(input.Substring(2));
                    varType = VarType.DWord;
                    return;
                case "QB":
                case "AB":
                case "OB":
                    // Output byte
                    dataType = DataType.Output;
                    dbNumber = 0;
                    address = int.Parse(input.Substring(2));
                    varType = VarType.Byte;
                    return;
                case "QW":
                case "AW":
                case "OW":
                    // Output word
                    dataType = DataType.Output;
                    dbNumber = 0;
                    address = int.Parse(input.Substring(2));
                    varType = VarType.Word;
                    return;
                case "QD":
                case "AD":
                case "OD":
                    // Output double-word
                    dataType = DataType.Output;
                    dbNumber = 0;
                    address = int.Parse(input.Substring(2));
                    varType = VarType.DWord;
                    return;
                case "MB":
                    // Memory byte
                    dataType = DataType.Memory;
                    dbNumber = 0;
                    address = int.Parse(input.Substring(2));
                    varType = VarType.Byte;
                    return;
                case "MW":
                    // Memory word
                    dataType = DataType.Memory;
                    dbNumber = 0;
                    address = int.Parse(input.Substring(2));
                    varType = VarType.Word;
                    return;
                case "MD":
                    // Memory double-word
                    dataType = DataType.Memory;
                    dbNumber = 0;
                    address = int.Parse(input.Substring(2));
                    varType = VarType.DWord;
                    return;
                default:
                    // 只给了一个字母前缀的位地址（I0.1 / Q0.1 / M0.1）或定时器/计数器（T45 / C3）
                    switch (input.Substring(0, 1))
                    {
                        case "E":
                        case "I":
                            // Input
                            dataType = DataType.Input;
                            varType = VarType.Bit;
                            break;
                        case "Q":
                        case "A":
                        case "O":
                            // Output
                            dataType = DataType.Output;
                            varType = VarType.Bit;
                            break;
                        case "M":
                            // Memory
                            dataType = DataType.Memory;
                            varType = VarType.Bit;
                            break;
                        case "T":
                            // Timer
                            dataType = DataType.Timer;
                            dbNumber = 0;
                            address = int.Parse(input.Substring(1));
                            varType = VarType.Timer;
                            return;
                        case "Z":
                        case "C":
                            // Counter
                            dataType = DataType.Counter;
                            dbNumber = 0;
                            address = int.Parse(input.Substring(1));
                            varType = VarType.Counter;
                            return;
                        default:
                            throw new InvalidAddressException(string.Format("{0} is not a valid address", input.Substring(0, 1)));
                    }

                    string txt2 = input.Substring(1);
                    if (txt2.IndexOf(".") == -1)
                        throw new InvalidAddressException("To few periods for DB address");

                    address = int.Parse(txt2.Substring(0, txt2.IndexOf(".")));
                    bitNumber = int.Parse(txt2.Substring(txt2.IndexOf(".") + 1));
                    if (bitNumber > 7)
                        throw new InvalidAddressException("Bit can only be 0-7");
                    return;
            }
        }
    }
}
