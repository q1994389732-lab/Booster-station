using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace xbd.DataConvertLib
{
    /// <summary>
    /// ByteArrayLib：字节数组的核心工具类，负责“字节数组 ↔ 各种数值 / 字符串”的底层转换。<br/>
    /// 主要职责：<br/>
    /// 1）截取：按起始下标和长度取出子数组；<br/>
    /// 2）字节序归一：Get2/4/8BytesFromByteArray 按 DataFormat 把 PLC 字节顺序重排成 x86 小端；<br/>
    /// 3）打包：把 short/int/float/double 等数值（及其数组）转换成字节数组；<br/>
    /// 4）文本互转：十六进制字符串、ASCII、西门子字符串、欧姆龙 CIP 字符串；<br/>
    /// 5）拼接与改写：合并多个数组、原地修改数组中的某个值。<br/>
    /// 上层 ShortLib、IntLib、FloatLib 等都建立在本类之上。
    /// </summary>
    /// <remarks>
    /// 通用约定：参数 start 一律表示“起始字节下标”（从 0 开始），不是位下标；
    /// 下标或长度越界时统一抛 ArgumentException，不返回 null 或默认值（GetEvenByteArray 除外，它返回空数组）。
    /// </remarks>
    [Description("字节数组类型数据转换类")]
    public class ByteArrayLib
    {
        /// <summary>
        /// 根据起始下标和长度，从字节数组中截取一段并复制成新数组。
        /// </summary>
        /// <param name="data">源字节数组。</param>
        /// <param name="start">起始字节下标，从 0 开始，不能为负。</param>
        /// <param name="length">要截取的字节数，必须大于 0。</param>
        /// <returns>长度为 length 的新数组，与源数组不共享内存。</returns>
        /// <exception cref="ArgumentException">start 为负、length 非正、或 start+length 超出源数组长度时抛出。</exception>
        [Description("根据起始地址和长度自定义截取字节数组")]
        public static byte[] GetByteArrayFromByteArray(byte[] data, int start, int length)
        {
            if (start < 0) throw new ArgumentException("开始索引不能为负数");

            if (length <= 0) throw new ArgumentException("长度必须为正数");

            if (data.Length < (start + length)) throw new ArgumentException("字节数组长度不够或开始索引太大");

            byte[] result = new byte[length];

            Array.Copy(data, start, result, 0, length);

            return result;
        }


        /// <summary>
        /// 从 start 位置一直截取到数组末尾（长度由数组长度自动推算）。
        /// </summary>
        /// <param name="data">源字节数组。</param>
        /// <param name="start">起始字节下标，从 0 开始。</param>
        /// <returns>从 start 到末尾的新数组；start 等于长度时返回空数组。</returns>
        /// <exception cref="ArgumentException">start 超出数组长度时抛出。</exception>
        [Description("根据起始地址自定义截取字节数组")]
        public static byte[] GetByteArrayFromByteArray(byte[] data, int start)
        {
            return GetByteArrayFromByteArray(data, start, data.Length - start);
        }



        /// <summary>
        /// 从字节数组中截取 2 个字节，并按指定字节序返回，供 BitConverter.ToInt16/UInt16 直接使用。<br/>
        /// 关键点：返回的是“小端顺序”，因为 x86 的 BitConverter 只按小端解析。
        /// </summary>
        /// <param name="value">源字节数组。</param>
        /// <param name="start">起始字节下标，从该位置取 2 个字节。</param>
        /// <param name="dataFormat">源数据的字节顺序，默认为 ABCD（大端）。</param>
        /// <returns>
        /// 2 字节数组：ABCD/CDAB 时返回反转后的顺序（DCBA/BADC 视角），
        /// BADC/DCBA 时原样返回。2 字节下 ABCD 与 CDAB、BADC 与 DCBA 效果相同。
        /// </returns>
        /// <exception cref="ArgumentException">剩余字节不足 2 个时抛出。</exception>
        [Description("从字节数组中截取2个字节,并按指定字节序返回")]
        public static byte[] Get2BytesFromByteArray(byte[] value, int start, DataFormat dataFormat = DataFormat.ABCD)
        {
            byte[] res = GetByteArrayFromByteArray(value, start, 2);

            // 2 字节没有“字”的概念，因此只区分“要不要整体反转”：
            // ABCD（大端）与 CDAB 需要反转成小端；BADC（本身就是小端候选）与 DCBA 保持原样
            switch (dataFormat)
            {
                case DataFormat.ABCD:
                case DataFormat.CDAB:
                    return res.Reverse().ToArray();
                case DataFormat.BADC:
                case DataFormat.DCBA:
                    return res;
            }
            return res;
        }


        /// <summary>
        /// 从字节数组中截取 4 个字节，并按指定字节序重排成小端，供 BitConverter.ToInt32/UInt32/Single 使用。
        /// </summary>
        /// <param name="value">源字节数组。</param>
        /// <param name="start">起始字节下标，从该位置取 4 个字节。</param>
        /// <param name="dataFormat">源数据的字节顺序，默认为 ABCD（大端）。</param>
        /// <returns>4 字节数组，已按 x86 需要的小端顺序排列。</returns>
        /// <exception cref="ArgumentException">剩余字节不足 4 个时抛出。</exception>
        /// <remarks>
        /// 各格式的重排规则（源 4 字节依次记为 A B C D）：<br/>
        /// ABCD：整体反转 → D C B A（大端转小端）；<br/>
        /// CDAB：每 2 字节内部交换 → B A D C（两个 16 位字先后互换后的小端）；<br/>
        /// BADC：两个 16 位字互换位置 → C D A B；<br/>
        /// DCBA：本身就是小端，原样返回。
        /// </remarks>
        [Description("从字节数组中截取4个字节,并按指定字节序返回")]
        public static byte[] Get4BytesFromByteArray(byte[] value, int start, DataFormat dataFormat = DataFormat.ABCD)
        {
            byte[] resTemp = GetByteArrayFromByteArray(value, start, 4);

            byte[] res = new byte[4];

            switch (dataFormat)
            {
                // 大端（高字节在前）：整体反转成小端
                case DataFormat.ABCD:
                    res[0] = resTemp[3];
                    res[1] = resTemp[2];
                    res[2] = resTemp[1];
                    res[3] = resTemp[0];
                    break;
                // 双字反转：每 2 字节一组，组内互换，组的先后不变
                case DataFormat.CDAB:
                    res[0] = resTemp[1];
                    res[1] = resTemp[0];
                    res[2] = resTemp[3];
                    res[3] = resTemp[2];
                    break;
                // 单字反转：两个 16 位字互换位置，字内字节顺序不变
                case DataFormat.BADC:
                    res[0] = resTemp[2];
                    res[1] = resTemp[3];
                    res[2] = resTemp[0];
                    res[3] = resTemp[1];
                    break;
                // 小端：无需重排
                case DataFormat.DCBA:
                    res = resTemp;
                    break;
            }
            return res;

        }

        /// <summary>
        /// 从字节数组中截取 8 个字节，并按指定字节序重排成小端，供 BitConverter.ToInt64/UInt64/Double 使用。
        /// </summary>
        /// <param name="value">源字节数组。</param>
        /// <param name="start">起始字节下标，从该位置取 8 个字节。</param>
        /// <param name="dataFormat">源数据的字节顺序，默认为 ABCD（大端）。</param>
        /// <returns>8 字节数组，已按 x86 需要的小端顺序排列。</returns>
        /// <exception cref="ArgumentException">剩余字节不足 8 个时抛出。</exception>
        /// <remarks>
        /// ABCD：8 字节整体反转（原高字节落到末尾）；<br/>
        /// CDAB：每 2 字节一组内部交换，共 4 组；<br/>
        /// BADC：以 2 字节为单位的块顺序反转，块内不变；<br/>
        /// DCBA：原样返回。
        /// </remarks>
        [Description("从字节数组中截取8个字节,并按指定字节序返回")]
        public static byte[] Get8BytesFromByteArray(byte[] value, int start, DataFormat dataFormat = DataFormat.ABCD)
        {
            byte[] res = new byte[8];

            byte[] resTemp = GetByteArrayFromByteArray(value, start, 8);

            if (resTemp == null) return null;

            switch (dataFormat)
            {
                // 大端：整体反转，最高字节移到最后
                case DataFormat.ABCD:
                    res[0] = resTemp[7];
                    res[1] = resTemp[6];
                    res[2] = resTemp[5];
                    res[3] = resTemp[4];
                    res[4] = resTemp[3];
                    res[5] = resTemp[2];
                    res[6] = resTemp[1];
                    res[7] = resTemp[0];
                    break;
                // 双字反转：每 2 字节一组内部交换
                case DataFormat.CDAB:
                    res[0] = resTemp[1];
                    res[1] = resTemp[0];
                    res[2] = resTemp[3];
                    res[3] = resTemp[2];
                    res[4] = resTemp[5];
                    res[5] = resTemp[4];
                    res[6] = resTemp[7];
                    res[7] = resTemp[6];
                    break;
                // 单字反转：以 2 字节为块，块顺序倒过来
                case DataFormat.BADC:
                    res[0] = resTemp[6];
                    res[1] = resTemp[7];
                    res[2] = resTemp[4];
                    res[3] = resTemp[5];
                    res[4] = resTemp[2];
                    res[5] = resTemp[3];
                    res[6] = resTemp[0];
                    res[7] = resTemp[1];
                    break;
                // 小端：无需重排
                case DataFormat.DCBA:
                    res = resTemp;
                    break;
            }
            return res;
        }

        /// <summary>
        /// 逐字节比较两个字节数组内容是否完全一致（不是比较引用）。
        /// </summary>
        /// <param name="value1">字节数组1。</param>
        /// <param name="value2">字节数组2。</param>
        /// <returns>长度相同且每个字节都相等返回 true；任一为 null 或长度不同返回 false。</returns>
        [Description("比较两个字节数组是否完全相同")]
        public static bool GetByteArrayEquals(byte[] value1, byte[] value2)
        {
            // 先排除 null 和长度不一致，避免下面的循环越界
            if (value1 == null || value2 == null) return false;
            if (value1.Length != value2.Length) return false;
            for (int i = 0; i < value1.Length; i++)
            {
                if (value1[i] != value2[i])
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 把单个字节包装成长度为 1 的字节数组。
        /// </summary>
        /// <param name="value">单个字节。</param>
        /// <returns>只含该字节的新数组。</returns>
        [Description("将单个字节转换成字节数组")]
        public static byte[] GetByteArrayFromByte(byte value)
        {
            return new byte[] { value };
        }

        /// <summary>
        /// 将 short 数值转换成 2 字节数组，并按指定字节序输出。
        /// </summary>
        /// <param name="value">Short 类型数值。</param>
        /// <param name="dataFormat">目标字节顺序，默认 ABCD（大端输出）。</param>
        /// <returns>2 字节数组。</returns>
        /// <remarks>
        /// BitConverter.GetBytes 得到的是本机小端布局，因此 ABCD/CDAB 需要把两字节对调后再输出；
        /// BADC/DCBA 直接使用小端结果。2 字节下 ABCD 与 CDAB、BADC 与 DCBA 等价。
        /// </remarks>
        [Description("将Short类型数值转换成字节数组")]
        public static byte[] GetByteArrayFromShort(short value, DataFormat dataFormat = DataFormat.ABCD)
        {
            // x86 上得到的是小端字节（低字节在前）
            byte[] resTemp = BitConverter.GetBytes(value);

            byte[] res = new byte[2];

            switch (dataFormat)
            {
                // ABCD（大端）/CDAB：高低字节对调
                case DataFormat.ABCD:
                case DataFormat.CDAB:
                    res[0] = resTemp[1];
                    res[1] = resTemp[0];
                    break;
                // BADC/DCBA：保持小端原样
                case DataFormat.BADC:
                case DataFormat.DCBA:
                    res = resTemp;
                    break;
                default:
                    break;
            }
            return res;
        }

        /// <summary>
        /// 将 ushort 数值转换成 2 字节数组，并按指定字节序输出。
        /// </summary>
        /// <param name="value">UShort 类型数值。</param>
        /// <param name="dataFormat">目标字节顺序，默认 ABCD（大端输出）。</param>
        /// <returns>2 字节数组。</returns>
        /// <remarks>无符号与有符号的字节布局完全相同，只是数值范围不同（0~65535）。</remarks>
        [Description("将UShort类型数值转换成字节数组")]
        public static byte[] GetByteArrayFromUShort(ushort value, DataFormat dataFormat = DataFormat.ABCD)
        {
            byte[] resTemp = BitConverter.GetBytes(value);

            byte[] res = new byte[2];

            switch (dataFormat)
            {
                // 大端输出：交换高低字节
                case DataFormat.ABCD:
                case DataFormat.CDAB:
                    res[0] = resTemp[1];
                    res[1] = resTemp[0];
                    break;
                // 小端输出：直接使用
                case DataFormat.BADC:
                case DataFormat.DCBA:
                    res = resTemp;
                    break;
                default:
                    break;
            }
            return res;
        }

        /// <summary>
        /// 将 int 数值转换成 4 字节数组，并按指定字节序输出。
        /// </summary>
        /// <param name="value">Int 类型数值。</param>
        /// <param name="dataFormat">目标字节顺序，默认 ABCD（大端输出，写 PLC 常用）。</param>
        /// <returns>4 字节数组。</returns>
        /// <remarks>
        /// 这是 Get4BytesFromByteArray 的逆运算：<br/>
        /// ABCD：整体反转为大端；CDAB：每 2 字节组内交换；BADC：两块 16 位互换；DCBA：小端原样。
        /// </remarks>
        [Description("将Int类型数值转换成字节数组")]
        public static byte[] GetByteArrayFromInt(int value, DataFormat dataFormat = DataFormat.ABCD)
        {
            // 本机小端字节（低字节在 resTemp[0]）
            byte[] resTemp = BitConverter.GetBytes(value);

            byte[] res = new byte[4];

            switch (dataFormat)
            {
                // 大端：整体反转
                case DataFormat.ABCD:
                    res[0] = resTemp[3];
                    res[1] = resTemp[2];
                    res[2] = resTemp[1];
                    res[3] = resTemp[0];
                    break;
                // 双字反转：每 2 字节组内交换
                case DataFormat.CDAB:
                    res[0] = resTemp[1];
                    res[1] = resTemp[0];
                    res[2] = resTemp[3];
                    res[3] = resTemp[2];
                    break;
                // 单字反转：两个 16 位字互换
                case DataFormat.BADC:
                    res[0] = resTemp[2];
                    res[1] = resTemp[3];
                    res[2] = resTemp[0];
                    res[3] = resTemp[1];
                    break;
                // 小端：原样
                case DataFormat.DCBA:
                    res = resTemp;
                    break;
            }
            return res;
        }
        /// <summary>
        /// 将 uint 数值转换成 4 字节数组，并按指定字节序输出。
        /// </summary>
        /// <param name="value">UInt 类型数值。</param>
        /// <param name="dataFormat">目标字节顺序，默认 ABCD（大端输出）。</param>
        /// <returns>4 字节数组。</returns>
        /// <remarks>字节排列规则与 GetByteArrayFromInt 完全一致，区别仅在于数值按无符号解释。</remarks>
        [Description("将UInt类型数值转换成字节数组")]
        public static byte[] GetByteArrayFromUInt(uint value, DataFormat dataFormat = DataFormat.ABCD)
        {
            byte[] resTemp = BitConverter.GetBytes(value);

            byte[] res = new byte[4];

            switch (dataFormat)
            {
                case DataFormat.ABCD:
                    res[0] = resTemp[3];
                    res[1] = resTemp[2];
                    res[2] = resTemp[1];
                    res[3] = resTemp[0];
                    break;
                case DataFormat.CDAB:
                    res[0] = resTemp[1];
                    res[1] = resTemp[0];
                    res[2] = resTemp[3];
                    res[3] = resTemp[2];
                    break;
                case DataFormat.BADC:
                    res[0] = resTemp[2];
                    res[1] = resTemp[3];
                    res[2] = resTemp[0];
                    res[3] = resTemp[1];
                    break;
                case DataFormat.DCBA:
                    res = resTemp;
                    break;
            }
            return res;
        }

        /// <summary>
        /// 将 float 数值转换成 4 字节数组，并按指定字节序输出（IEEE 754 位模式，不是十进制文本）。
        /// </summary>
        /// <param name="value">Float 类型数值。</param>
        /// <param name="dataFormat">目标字节顺序，默认 ABCD（大端输出，写 S7 的 REAL 常用）。</param>
        /// <returns>4 字节数组。</returns>
        [Description("将Float数值转换成字节数组")]
        public static byte[] GetByteArrayFromFloat(float value, DataFormat dataFormat = DataFormat.ABCD)
        {
            // BitConverter.GetBytes(float) 输出的是 IEEE 754 位模式的小端字节
            byte[] resTemp = BitConverter.GetBytes(value);

            byte[] res = new byte[4];

            switch (dataFormat)
            {
                // 大端输出：整体反转，让最高字节在前
                case DataFormat.ABCD:
                    res[0] = resTemp[3];
                    res[1] = resTemp[2];
                    res[2] = resTemp[1];
                    res[3] = resTemp[0];
                    break;
                case DataFormat.CDAB:
                    res[0] = resTemp[1];
                    res[1] = resTemp[0];
                    res[2] = resTemp[3];
                    res[3] = resTemp[2];
                    break;
                case DataFormat.BADC:
                    res[0] = resTemp[2];
                    res[1] = resTemp[3];
                    res[2] = resTemp[0];
                    res[3] = resTemp[1];
                    break;
                case DataFormat.DCBA:
                    res = resTemp;
                    break;
            }
            return res;
        }
        /// <summary>
        /// 将 double 数值转换成 8 字节数组，并按指定字节序输出（IEEE 754 位模式）。
        /// </summary>
        /// <param name="value">Double 类型数值。</param>
        /// <param name="dataFormat">目标字节顺序，默认 ABCD（大端输出）。</param>
        /// <returns>8 字节数组。</returns>
        [Description("将Double类型数值转换成字节数组")]
        public static byte[] GetByteArrayFromDouble(double value, DataFormat dataFormat = DataFormat.ABCD)
        {
            byte[] resTemp = BitConverter.GetBytes(value);

            byte[] res = new byte[8];

            switch (dataFormat)
            {
                // 大端输出：8 字节整体反转
                case DataFormat.ABCD:
                    res[0] = resTemp[7];
                    res[1] = resTemp[6];
                    res[2] = resTemp[5];
                    res[3] = resTemp[4];
                    res[4] = resTemp[3];
                    res[5] = resTemp[2];
                    res[6] = resTemp[1];
                    res[7] = resTemp[0];
                    break;
                case DataFormat.CDAB:
                    res[0] = resTemp[1];
                    res[1] = resTemp[0];
                    res[2] = resTemp[3];
                    res[3] = resTemp[2];
                    res[4] = resTemp[5];
                    res[5] = resTemp[4];
                    res[6] = resTemp[7];
                    res[7] = resTemp[6];
                    break;
                case DataFormat.BADC:
                    res[0] = resTemp[6];
                    res[1] = resTemp[7];
                    res[2] = resTemp[4];
                    res[3] = resTemp[5];
                    res[4] = resTemp[2];
                    res[5] = resTemp[3];
                    res[6] = resTemp[0];
                    res[7] = resTemp[1];
                    break;
                case DataFormat.DCBA:
                    res = resTemp;
                    break;
            }
            return res;
        }

        /// <summary>
        /// 将 long 数值转换成 8 字节数组，并按指定字节序输出。
        /// </summary>
        /// <param name="value">Long 类型数值。</param>
        /// <param name="dataFormat">目标字节顺序，默认 ABCD（大端输出）。</param>
        /// <returns>8 字节数组。</returns>
        /// <remarks>与 Get8BytesFromByteArray 互为逆运算。</remarks>
        [Description("将Long类型数值转换成字节数组")]
        public static byte[] GetByteArrayFromLong(long value, DataFormat dataFormat = DataFormat.ABCD)
        {
            byte[] resTemp = BitConverter.GetBytes(value);

            byte[] res = new byte[8];

            switch (dataFormat)
            {
                // 大端：整体反转
                case DataFormat.ABCD:
                    res[0] = resTemp[7];
                    res[1] = resTemp[6];
                    res[2] = resTemp[5];
                    res[3] = resTemp[4];
                    res[4] = resTemp[3];
                    res[5] = resTemp[2];
                    res[6] = resTemp[1];
                    res[7] = resTemp[0];
                    break;
                // 双字反转：每 2 字节组内交换
                case DataFormat.CDAB:
                    res[0] = resTemp[1];
                    res[1] = resTemp[0];
                    res[2] = resTemp[3];
                    res[3] = resTemp[2];
                    res[4] = resTemp[5];
                    res[5] = resTemp[4];
                    res[6] = resTemp[7];
                    res[7] = resTemp[6];
                    break;
                // 单字反转：2 字节块顺序倒置
                case DataFormat.BADC:
                    res[0] = resTemp[6];
                    res[1] = resTemp[7];
                    res[2] = resTemp[4];
                    res[3] = resTemp[5];
                    res[4] = resTemp[2];
                    res[5] = resTemp[3];
                    res[6] = resTemp[0];
                    res[7] = resTemp[1];
                    break;
                // 小端：原样
                case DataFormat.DCBA:
                    res = resTemp;
                    break;
            }
            return res;
        }

        /// <summary>
        /// 将 ulong 数值转换成 8 字节数组，并按指定字节序输出。
        /// </summary>
        /// <param name="value">ULong 类型数值。</param>
        /// <param name="dataFormat">目标字节顺序，默认 ABCD（大端输出）。</param>
        /// <returns>8 字节数组。</returns>
        [Description("将ULong类型数值转换成字节数组")]
        public static byte[] GetByteArrayFromULong(ulong value, DataFormat dataFormat = DataFormat.ABCD)
        {
            byte[] resTemp = BitConverter.GetBytes(value);

            byte[] res = new byte[8];

            switch (dataFormat)
            {
                case DataFormat.ABCD:
                    res[0] = resTemp[7];
                    res[1] = resTemp[6];
                    res[2] = resTemp[5];
                    res[3] = resTemp[4];
                    res[4] = resTemp[3];
                    res[5] = resTemp[2];
                    res[6] = resTemp[1];
                    res[7] = resTemp[0];
                    break;
                case DataFormat.CDAB:
                    res[0] = resTemp[1];
                    res[1] = resTemp[0];
                    res[2] = resTemp[3];
                    res[3] = resTemp[2];
                    res[4] = resTemp[5];
                    res[5] = resTemp[4];
                    res[6] = resTemp[7];
                    res[7] = resTemp[6];
                    break;
                case DataFormat.BADC:
                    res[0] = resTemp[6];
                    res[1] = resTemp[7];
                    res[2] = resTemp[4];
                    res[3] = resTemp[5];
                    res[4] = resTemp[2];
                    res[5] = resTemp[3];
                    res[6] = resTemp[0];
                    res[7] = resTemp[1];
                    break;
                case DataFormat.DCBA:
                    res = resTemp;
                    break;
            }
            return res;
        }

        /// <summary>
        /// 把 short 数组逐个转换成 2 字节并首尾拼接到一个字节数组中（总长度 = 元素数 × 2）。
        /// </summary>
        /// <param name="value">Short 数组。</param>
        /// <param name="dataFormat">每个元素的字节顺序，默认 ABCD。</param>
        /// <returns>拼接后的字节数组。</returns>
        [Description("将Short数组转换成字节数组")]
        public static byte[] GetByteArrayFromShortArray(short[] value, DataFormat dataFormat = DataFormat.ABCD)
        {
            // 借助 ByteArray 做不定长拼接，避免手动计算偏移
            ByteArray array = new ByteArray();

            foreach (var item in value)
            {
                array.Add(GetByteArrayFromShort(item, dataFormat));
            }
            return array.array;
        }

        /// <summary>
        /// 把 ushort 数组逐个转换成 2 字节并首尾拼接（总长度 = 元素数 × 2）。
        /// </summary>
        /// <param name="value">UShort 数组。</param>
        /// <param name="dataFormat">每个元素的字节顺序，默认 ABCD。</param>
        /// <returns>拼接后的字节数组。</returns>
        [Description("将UShort数组转换成字节数组")]
        public static byte[] GetByteArrayFromUShortArray(ushort[] value, DataFormat dataFormat = DataFormat.ABCD)
        {
            ByteArray array = new ByteArray();

            foreach (var item in value)
            {
                array.Add(GetByteArrayFromUShort(item, dataFormat));
            }
            return array.array;
        }

        /// <summary>
        /// 把 int 数组逐个转换成 4 字节并首尾拼接（总长度 = 元素数 × 4）。
        /// </summary>
        /// <param name="value">Int 类型数组。</param>
        /// <param name="dataFormat">每个元素的字节顺序，默认 ABCD。</param>
        /// <returns>拼接后的字节数组。</returns>
        [Description("将Int类型数组转换成字节数组")]
        public static byte[] GetByteArrayFromIntArray(int[] value, DataFormat dataFormat = DataFormat.ABCD)
        {
            ByteArray array = new ByteArray();

            foreach (var item in value)
            {
                array.Add(GetByteArrayFromInt(item, dataFormat));
            }
            return array.array;
        }
        /// <summary>
        /// 把 uint 数组逐个转换成 4 字节并首尾拼接（总长度 = 元素数 × 4）。
        /// </summary>
        /// <param name="value">UInt 类型数组。</param>
        /// <param name="dataFormat">每个元素的字节顺序，默认 ABCD。</param>
        /// <returns>拼接后的字节数组。</returns>
        [Description("将UInt类型数组转换成字节数组")]
        public static byte[] GetByteArrayFromUIntArray(uint[] value, DataFormat dataFormat = DataFormat.ABCD)
        {
            ByteArray array = new ByteArray();

            foreach (var item in value)
            {
                array.Add(GetByteArrayFromUInt(item, dataFormat));
            }
            return array.array;
        }

        /// <summary>
        /// 把 float 数组逐个转换成 4 字节并首尾拼接（总长度 = 元素数 × 4）。
        /// </summary>
        /// <param name="value">Float 类型数组。</param>
        /// <param name="dataFormat">每个元素的字节顺序，默认 ABCD。</param>
        /// <returns>拼接后的字节数组。</returns>
        [Description("将Float类型数组转成字节数组")]
        public static byte[] GetByteArrayFromFloatArray(float[] value, DataFormat dataFormat = DataFormat.ABCD)
        {
            ByteArray array = new ByteArray();

            foreach (var item in value)
            {
                array.Add(GetByteArrayFromFloat(item, dataFormat));
            }
            return array.array;
        }

        /// <summary>
        /// 把 double 数组逐个转换成 8 字节并首尾拼接（总长度 = 元素数 × 8）。
        /// </summary>
        /// <param name="value">Double 类型数组。</param>
        /// <param name="dataFormat">每个元素的字节顺序，默认 ABCD。</param>
        /// <returns>拼接后的字节数组。</returns>
        [Description("将Double类型数组转成字节数组")]
        public static byte[] GetByteArrayFromDoubleArray(double[] value, DataFormat dataFormat = DataFormat.ABCD)
        {
            ByteArray array = new ByteArray();

            foreach (var item in value)
            {
                array.Add(GetByteArrayFromDouble(item, dataFormat));
            }
            return array.array;
        }

        /// <summary>
        /// 把 long 数组逐个转换成 8 字节并首尾拼接（总长度 = 元素数 × 8）。
        /// </summary>
        /// <param name="value">Long 类型数组。</param>
        /// <param name="dataFormat">每个元素的字节顺序，默认 ABCD。</param>
        /// <returns>拼接后的字节数组。</returns>
        [Description("将Long类型数组转换成字节数组")]
        public static byte[] GetByteArrayFromLongArray(long[] value, DataFormat dataFormat = DataFormat.ABCD)
        {
            ByteArray array = new ByteArray();

            foreach (var item in value)
            {
                array.Add(GetByteArrayFromDouble(item, dataFormat));
            }
            return array.array;
        }

        /// <summary>
        /// 把 ulong 数组逐个转换成 8 字节并首尾拼接（总长度 = 元素数 × 8）。
        /// </summary>
        /// <param name="value">ULong 类型数组。</param>
        /// <param name="dataFormat">每个元素的字节顺序，默认 ABCD。</param>
        /// <returns>拼接后的字节数组。</returns>
        [Description("将ULong类型数组转换成字节数组")]
        public static byte[] GetByteArrayFromULongArray(ulong[] value, DataFormat dataFormat = DataFormat.ABCD)
        {
            ByteArray array = new ByteArray();

            foreach (var item in value)
            {
                array.Add(GetByteArrayFromULong(item, dataFormat));
            }
            return array.array;
        }

        /// <summary>
        /// 用指定的编码格式把字符串编码成字节数组。
        /// </summary>
        /// <param name="value">字符串。</param>
        /// <param name="encoding">编码格式，如 Encoding.ASCII、Encoding.GetEncoding("GBK")、Encoding.UTF8。</param>
        /// <returns>编码后的字节数组；中文字符在 GBK 下占 2 字节，在 UTF-8 下占 3 字节。</returns>
        [Description("将指定编码格式的字符串转换成字节数组")]
        public static byte[] GetByteArrayFromString(string value, Encoding encoding)
        {
            return encoding.GetBytes(value);
        }

        /// <summary>
        /// 把 "0A FF 10" 形式的十六进制字符串按分隔符拆成字节数组。
        /// </summary>
        /// <param name="value">16 进制字符串，每项 1~2 位十六进制数字。</param>
        /// <param name="spilt">分隔符，默认一个空格（参数名拼写为 spilt）。</param>
        /// <returns>字节数组；不含分隔符时把整个字符串当作一个字节解析。</returns>
        /// <exception cref="ArgumentNullException">某项不是合法十六进制数（如 "GG"）或超出 0xFF 时抛出。</exception>
        [Description("将16进制字符串按照空格分隔成字节数组")]
        public static byte[] GetByteArrayFromHexString(string value, string spilt = " ")
        {
            value = value.Trim();//去除空格

            List<byte> result = new List<byte>();

            try
            {
                if (value.Contains(spilt))
                {
                    string[] str = value.Split(new string[] { spilt }, StringSplitOptions.RemoveEmptyEntries);

                    foreach (var item in str)
                    {
                        // 按 16 进制解析，第二个参数 16 表示进制
                        result.Add(Convert.ToByte(item.Trim(), 16));
                    }
                }
                else
                {
                    result.Add(Convert.ToByte(value.Trim(), 16));
                }
                return result.ToArray();
            }
            catch (Exception ex)
            {
                // 解析失败统一包装，保留原始错误描述
                throw new ArgumentNullException("数据转换失败："+ex.Message);
            }
        }

        /// <summary>
        /// 把不带分隔符的十六进制字符串转成字节数组，固定每 2 个字符解析成 1 个字节。
        /// </summary>
        /// <param name="value">16 进制字符串，如 "0AFF10"，长度必须为偶数。</param>
        /// <returns>字节数组，长度为字符串长度的一半。</returns>
        /// <exception cref="ArgumentNullException">字符串长度为奇数，或含有非十六进制字符时抛出。</exception>
        [Description("将16进制字符串不用分隔符转换成字节数组（每2个字符为1个字节）")]
        public static byte[] GetByteArrayFromHexStringWithoutSpilt(string value)
        {
            // 每 2 个字符代表 1 个字节，奇数长度无法整除
            if (value.Length % 2 != 0) throw new ArgumentNullException("检查字符串长度是否为偶数"); 
            
            List<byte> result = new List<byte>();
            try
            {
                // 每次取 2 个字符
                for (int i = 0; i < value.Length; i += 2)
                {
                    string temp = value.Substring(i, 2);

                    result.Add(Convert.ToByte(temp, 16));
                }
                return result.ToArray();
            }
            catch (Exception ex)
            {
                throw new ArgumentNullException("数据转换失败：" + ex.Message);
            }
        }

        /// <summary>
        /// 把 1 个 byte 转成其十六进制文本的 ASCII 字节（2 个字节），例如 0x0A → '0' 'A'。
        /// </summary>
        /// <param name="value">byte 数据。</param>
        /// <returns>ASCII 字节数组，长度为 2。</returns>
        [Description("将byte数据转换成一个Asii格式字节数组")]
        public static byte[] GetAsciiByteArrayFromValue(byte value)
        {
            // X2：两位大写十六进制，再按 ASCII 编码成字节
            return Encoding.ASCII.GetBytes(value.ToString("X2"));
        }

        /// <summary>
        /// 把 1 个 short 转成其十六进制文本的 ASCII 字节（4 个字节），例如 0x1234 → '1''2''3''4'。
        /// </summary>
        /// <param name="value">short 数据。</param>
        /// <returns>ASCII 字节数组，长度为 4。</returns>
        /// <remarks>使用补码的十六进制表示，负数会显示成 4 位十六进制（如 -1 → "FFFF"）。</remarks>
        [Description("将short数据转换成一个Ascii格式字节数组")]
        public static byte[] GetAsciiByteArrayFromValue(short value)
        {
            return Encoding.ASCII.GetBytes(value.ToString("X4"));
        }

        /// <summary>
        /// 把 1 个 ushort 转成其十六进制文本的 ASCII 字节（4 个字节）。
        /// </summary>
        /// <param name="value">ushort 数据。</param>
        /// <returns>ASCII 字节数组，长度为 4。</returns>
        [Description("将ushort数据转换成一个Ascii格式字节数组")]
        public static byte[] GetAsciiByteArrayFromValue(ushort value)
        {
            return Encoding.ASCII.GetBytes(value.ToString("X4"));
        }

        /// <summary>
        /// 把字符串按 ASCII 编码成字节数组（每个字符 1 字节，非 ASCII 字符会变成 '?'）。
        /// </summary>
        /// <param name="value">string 数据。</param>
        /// <returns>ASCII 字节数组。</returns>
        [Description("将string数据转换成一个Ascii格式字节数组")]
        public static byte[] GetAsciiByteArrayFromValue(string value)
        {
            return Encoding.ASCII.GetBytes(value);
        }

        /// <summary>
        /// 把 bool 数组按位打包成字节数组，每 8 个 bool 占 1 个字节，value[0] 对应第一个字节的 bit0。
        /// </summary>
        /// <param name="data">布尔数组，长度不必是 8 的倍数。</param>
        /// <returns>字节数组，长度为 ceil(data.Length / 8)；不足 8 位的部分高位补 0。</returns>
        /// <exception cref="ArgumentNullException">数组为 null 或长度为 0 时抛出。</exception>
        [Description("将布尔数组转换成字节数组")]
        public static byte[] GetByteArrayFromBoolArray(bool[] data)
        {

            if (data == null || data.Length == 0)  throw new ArgumentNullException("检查数组长度是否正确"); ;

            // 向上取整：不足 1 字节也要占 1 个字节
            byte[] result = new byte[data.Length % 8 != 0 ? data.Length / 8 + 1 : data.Length / 8];

            //遍历每个字节
            for (int i = 0; i < result.Length; i++)
            {
                // 最后一个字节可能不满 8 位，total 表示当前字节实际要填的位数
                int total = data.Length < 8 * (i + 1) ? data.Length - 8 * i : 8;

                //遍历当前字节的每个位赋值
                for (int j = 0; j < total; j++)
                {
                    result[i] = ByteLib.SetbitValue(result[i], j, data[8 * i + j]);
                }
            }
            return result;
        }

        /// <summary>
        /// 把字符串编码成西门子 S7String 的字节格式：最大长度 + 实际长度 + 字符内容。
        /// </summary>
        /// <param name="value">西门子字符串内容（按 GBK 编码）。</param>
        /// <returns>字节数组：result[0] = 总长度（内容长度+2），result[1] = 实际字符字节数，之后是 GBK 字节。</returns>
        /// <remarks>与 StringLib.GetSiemensStringFromByteArray 互为逆运算。</remarks>
        [Description("将西门子字符串转换成字节数组")]
        public static byte[] GetByteArrayFromSiemensString(string value)
        {
            // S7String 的内容按 GBK 编码存放
            byte[] data = GetByteArrayFromString(value, Encoding.GetEncoding("GBK"));
            byte[] result = new byte[data.Length + 2];
            // 第 1 字节：整个结构的最大长度（这里取实际占用长度）
            result[0] = (byte)(data.Length + 2);
            // 第 2 字节：实际字符占用的字节数
            result[1] = (byte)data.Length;
            Array.Copy(data, 0, result, 2, data.Length);
            return result;
        }

        /// <summary>
        /// 把字符串转换成欧姆龙 CIP 字符串格式：2 字节长度头 + 内容，内容长度补齐为偶数。
        /// </summary>
        /// <param name="data">字符串内容（按 ASCII 编码）。</param>
        /// <returns>字节数组：前 2 字节为内容长度（小端），其后为补齐到偶数长度的 ASCII 内容。</returns>
        [Description("将欧姆龙CIP字符串转换成字节数组")]
        public static byte[] GetByteArrayFromOmronCIPString(string data)
        {
            byte[] b = GetByteArrayFromString(data, Encoding.ASCII);

            // CIP 字符串要求内容按 2 字节对齐，奇数长度补 1 个 0
            byte[] res = GetEvenByteArray(b);

            byte[] array = new byte[res.Length + 2];
            // 长度头取“内容实际字节数”（不含这 2 字节头），按小端写入
            array[0] = BitConverter.GetBytes(array.Length - 2)[0];
            array[1] = BitConverter.GetBytes(array.Length - 2)[1];
            Array.Copy(res, 0, array, 2, res.Length);
            return array;
        }

        /// <summary>
        /// 把字节数组的长度补齐为偶数：奇数长度时末尾补 1 个 0x00，偶数长度原样返回。
        /// </summary>
        /// <param name="data">原始字节数据。</param>
        /// <returns>偶数长度的字节数组；data 为 null 时返回空数组（不抛异常）。</returns>
        [Description("扩展为偶数长度字节数组")]
        public static byte[] GetEvenByteArray(byte[] data)
        {
            if (data == null) return new byte[0];

            if (data.Length % 2 !=0)
                return GetFixedLengthByteArray(data, data.Length + 1);
            else
                return data;
        }

        /// <summary>
        /// 把字节数组扩展或截断到指定长度：不足补 0x00，超出则丢弃末尾多余部分。
        /// </summary>
        /// <param name="data">原始字节数据。</param>
        /// <param name="length">目标长度。</param>
        /// <returns>长度为 length 的新数组；data 为 null 时返回全 0 数组；长度相同时直接返回原引用。</returns>
        [Description("扩展或压缩字节数组到指定数量")]
        public static byte[] GetFixedLengthByteArray(byte[] data, int length)
        {
            if (data == null) return new byte[length];

            if (data.Length == length) return data;

            byte[] buffer = new byte[length];

            // 只拷贝两边都存在的部分：短则剩余保持 0，长则多余部分被丢弃
            Array.Copy(data, buffer, Math.Min(data.Length, buffer.Length));

            return buffer;
        }


        /// <summary>
        /// 把字节数组先转成十六进制文本，再按 ASCII 编码成字节数组（即“十六进制文本的字节表示”）。
        /// </summary>
        /// <param name="value">字节数组。</param>
        /// <param name="segment">十六进制字节之间的分隔符，默认空字符串（紧凑格式）。</param>
        /// <returns>ASCII 字节数组，长度为十六进制文本的字符数。</returns>
        [Description("将字节数组转换成Ascii字节数组")]
        public static byte[] GetAsciiBytesFromByteArray(byte[] value, string segment = "")
        {
            return Encoding.ASCII.GetBytes(StringLib.GetHexStringFromByteArray(value, segment));
        }


        /// <summary>
        /// 把“十六进制文本的 ASCII 字节数组”还原成原始字节数组（GetAsciiBytesFromByteArray 的逆运算）。
        /// </summary>
        /// <param name="value">ASCII 字节数组，内容应为十六进制文本。</param>
        /// <returns>还原后的字节数组。</returns>
        /// <exception cref="ArgumentNullException">文本长度为奇数或含非法字符时抛出。</exception>
        [Description("将Ascii字节数组转换成字节数组")]
        public static byte[] GetBytesArrayFromAsciiByteArray(byte[] value)
        {
            return GetByteArrayFromHexStringWithoutSpilt(Encoding.ASCII.GetString(value));
        }



        /// <summary>
        /// 把两个字节数组按顺序拼接成一个新数组（bytes1 在前，bytes2 在后）。
        /// </summary>
        /// <param name="bytes1">字节数组1。</param>
        /// <param name="bytes2">字节数组2。</param>
        /// <returns>拼接后的新数组；两者都为 null 时返回 null，其中一个为 null 时返回另一个。</returns>
        [Description("将2个字节数组进行合并")]
        public static byte[] GetByteArrayFromTwoByteArray(byte[] bytes1, byte[] bytes2)
        {
            // 全部为空才返回 null，任一非空都尽量返回有效数据
            if (bytes1 == null && bytes2 == null) return null;
            if (bytes1 == null) return bytes2;
            if (bytes2 == null) return bytes1;

            byte[] buffer = new byte[bytes1.Length + bytes2.Length];
            bytes1.CopyTo(buffer, 0);
            bytes2.CopyTo(buffer, bytes1.Length);
            return buffer;
        }

        /// <summary>
        /// 把三个字节数组按 bytes1、bytes2、bytes3 的顺序拼接（内部两次调用两数组合并）。
        /// </summary>
        /// <param name="bytes1">字节数组1。</param>
        /// <param name="bytes2">字节数组2。</param>
        /// <param name="bytes3">字节数组3。</param>
        /// <returns>拼接后的新数组；null 的处理规则同两数组合并。</returns>
        [Description("将3个字节数组进行合并")]
        public static byte[] GetByteArrayFromThreeByteArray(byte[] bytes1, byte[] bytes2, byte[] bytes3)
        {
            return GetByteArrayFromTwoByteArray(GetByteArrayFromTwoByteArray(bytes1, bytes2), bytes3);
        }

        /// <summary>
        /// 按 value 的运行时类型，把数据写入字节数组的指定位置（原地修改 sourceArray）。<br/>
        /// 支持 bool、byte、short/ushort/int/uint/float/long/ulong，以及对应的数组和 byte[]（十六进制文本）。
        /// </summary>
        /// <param name="sourceArray">目标字节数组，会被就地修改，长度必须容纳写入的数据。</param>
        /// <param name="value">要写入的数据（装箱后的对象），类型决定写入字节数。</param>
        /// <param name="start">写入的起始字节下标。</param>
        /// <param name="offset">位偏移，仅 bool 类型使用（表示写第几位）；其它类型忽略该参数。</param>
        /// <returns>返回被修改的 sourceArray 本身（不是新数组），便于链式调用。</returns>
        /// <exception cref="ArgumentException">写入越界时由 Array.Copy 抛出。</exception>
        /// <remarks>
        /// 数组类型的 value 会被 ToString() 后按空格分隔解析，例如 int[] 传入 "1 2 3"；
        /// 未识别的类型不会写入任何内容，也不会报错。
        /// </remarks>
        [Description("将字节数组中的某个数据修改")]
        public static byte[] SetByteArray(byte[] sourceArray, object value, int start, int offset)
        {
            // 取 CLR 类型名（如 Int16、Int32、Single），下面统一转小写匹配
            string name = value.GetType().Name;
            byte[] b = null;
            switch (name.ToLower())
            {
                case "boolean":
                    // 布尔只改 1 位，不覆盖整个字节
                    Array.Copy(GetByteArrayFromByte(ByteLib.SetbitValue(sourceArray[start], offset, Convert.ToBoolean(value))), 0, sourceArray, start, 1);
                    break;
                case "byte":
                    Array.Copy(GetByteArrayFromByte(Convert.ToByte(value)), 0, sourceArray, start, 1);
                    break;
                case "int16":
                    Array.Copy(GetByteArrayFromShort(Convert.ToInt16(value)), 0, sourceArray, start, 2);
                    break;
                case "uint16":
                    Array.Copy(GetByteArrayFromUShort(Convert.ToUInt16(value)), 0, sourceArray, start, 2);
                    break;
                case "int32":
                    Array.Copy(GetByteArrayFromInt(Convert.ToInt32(value)), 0, sourceArray, start, 4);
                    break;
                case "uint32":
                    Array.Copy(GetByteArrayFromUInt(Convert.ToUInt32(value)), 0, sourceArray, start, 4);
                    break;
                case "single":
                    Array.Copy(GetByteArrayFromFloat(Convert.ToSingle(value)), 0, sourceArray, start, 4);
                    break;
                case "double":
                    Array.Copy(GetByteArrayFromDouble(Convert.ToDouble(value)), 0, sourceArray, start, 8);
                    break;
                case "int64":
                    Array.Copy(GetByteArrayFromLong(Convert.ToInt64(value)), 0, sourceArray, start, 8);
                    break;
                case "uint64":
                    Array.Copy(GetByteArrayFromULong(Convert.ToUInt64(value)), 0, sourceArray, start, 8);
                    break;
                case "byte[]":
                    // byte[] 按十六进制文本解析，如 "0A FF 10"
                    b = GetByteArrayFromHexString(value.ToString());
                    Array.Copy(b, 0, sourceArray, start, b.Length);
                    break;
                case "int16[]":
                    b = GetByteArrayFromShortArray(ShortLib.GetShortArrayFromString(value.ToString()));
                    Array.Copy(b, 0, sourceArray, start, b.Length);
                    break;
                case "uint16[]":
                    b = GetByteArrayFromUShortArray(UShortLib.GetUShortArrayFromString(value.ToString()));
                    Array.Copy(b, 0, sourceArray, start, b.Length);
                    break;
                case "int32[]":
                    b = GetByteArrayFromIntArray(IntLib.GetIntArrayFromString(value.ToString()));
                    Array.Copy(b, 0, sourceArray, start, b.Length);
                    break;
                case "uint32[]":
                    b = GetByteArrayFromUIntArray(UIntLib.GetUIntArrayFromString(value.ToString()));
                    Array.Copy(b, 0, sourceArray, start, b.Length);
                    break;
                case "single[]":
                    b = GetByteArrayFromFloatArray(FloatLib.GetFloatArrayFromString(value.ToString()));
                    Array.Copy(b, 0, sourceArray, start, b.Length);
                    break;
                case "double[]":
                    b = GetByteArrayFromDoubleArray(DoubleLib.GetDoubleArrayFromString(value.ToString()));
                    Array.Copy(b, 0, sourceArray, start, b.Length);
                    break;
                case "int64[]":
                    b = GetByteArrayFromLongArray(LongLib.GetLongArrayFromString(value.ToString()));
                    Array.Copy(b, 0, sourceArray, start, b.Length);
                    break;
                case "uint64[]":
                    b = GetByteArrayFromULongArray(ULongLib.GetULongArrayFromString(value.ToString()));
                    Array.Copy(b, 0, sourceArray, start, b.Length);
                    break;
                default:
                    // 不支持的类型：静默忽略，保持 sourceArray 不变
                    break;
            }

            return sourceArray;

        }
    }
}
