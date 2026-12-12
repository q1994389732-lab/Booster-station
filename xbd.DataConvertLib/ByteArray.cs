using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace xbd.DataConvertLib
{
    /// <summary>
    /// ByteArray：对 List&lt;byte&gt; 的轻量封装，用“集合”的方式拼接字节报文。<br/>
    /// 相比手写 byte[] 拼接，它支持连续 Add 任意类型（byte / byte[] / short / ushort / 另一个 ByteArray），
    /// 内部自动扩容，最终通过 array 属性一次性取出连续内存。
    /// 常用于把多个寄存器值组装成一条下行报文。
    /// </summary>
    /// <remarks>
    /// 注意：Add(short) 与 Add(ushort) 固定按“高字节在前”的大端顺序写入（PLC 习惯），
    /// 不受调用方环境影响。
    /// </remarks>
    [Description("非常好用的字节集合类")]
    public class ByteArray
    {

        #region 初始化

        // 内部实际存储容器，所有 Add 最终都落到这个 List 上
        private List<byte> list = new List<byte>();

        /// <summary>
        /// 索引器：按下标读取/改写内部缓冲区中的字节。
        /// </summary>
        /// <param name="index">字节下标，从 0 开始。</param>
        /// <returns>该下标处的字节。</returns>
        /// <exception cref="ArgumentOutOfRangeException">下标超出 0 ~ Length-1 时抛出。</exception>
        public byte this[int index]
        {
            get => list[index];
            set => list[index] = value;
        }

        /// <summary>
        /// 当前已缓存的字节数量。
        /// </summary>
        public int Length => list.Count;

        #endregion

        #region 获取字节数组

        /// <summary>
        /// 把内部缓冲区复制成一个新的 byte[]（每次访问都会重新分配，频繁调用会有开销）。
        /// </summary>
        public byte[] array
        {
            get { return list.ToArray(); }
        }
        #endregion

        #region 相关方法
        /// <summary>
        /// 清空缓冲区（内部直接换一个新的 List，而不是逐个 Remove）。
        /// </summary>
        [Description("清空字节数组")]
        public void Clear()
        {
            list = new List<byte>();
        }

        /// <summary>
        /// 追加 1 个字节。
        /// </summary>
        /// <param name="item">要追加的字节。</param>
        [Description("添加一个字节")]
        public void Add(byte item)
        {
            Add(new byte[] { item });
        }

        /// <summary>
        /// 追加一整段字节数组，内部使用 AddRange 批量拷贝。
        /// </summary>
        /// <param name="items">要追加的字节数组。</param>
        [Description("添加一个字节数组")]
        public void Add(byte[] items)
        {
           list.AddRange(items);
        }

        /// <summary>
        /// 依次追加 2 个字节，顺序与参数顺序一致。
        /// </summary>
        /// <param name="item1">第 1 个字节。</param>
        /// <param name="item2">第 2 个字节。</param>
        [Description("添加二个字节")]
        public void Add(byte item1, byte item2)
        {
            Add(new byte[] { item1, item2 });
        }

        /// <summary>
        /// 依次追加 3 个字节。
        /// </summary>
        /// <param name="item1">第 1 个字节。</param>
        /// <param name="item2">第 2 个字节。</param>
        /// <param name="item3">第 3 个字节。</param>
        [Description("添加三个字节")]
        public void Add(byte item1, byte item2, byte item3)
        {
            Add(new byte[] { item1, item2, item3 });
        }

        /// <summary>
        /// 依次追加 4 个字节。
        /// </summary>
        /// <param name="item1">第 1 个字节。</param>
        /// <param name="item2">第 2 个字节。</param>
        /// <param name="item3">第 3 个字节。</param>
        /// <param name="item4">第 4 个字节。</param>
        [Description("添加四个字节")]
        public void Add(byte item1, byte item2, byte item3, byte item4)
        {
            Add(new byte[] { item1, item2, item3, item4 });
        }

        /// <summary>
        /// 依次追加 5 个字节。
        /// </summary>
        /// <param name="item1">第 1 个字节。</param>
        /// <param name="item2">第 2 个字节。</param>
        /// <param name="item3">第 3 个字节。</param>
        /// <param name="item4">第 4 个字节。</param>
        /// <param name="item5">第 5 个字节。</param>
        [Description("添加五个字节")]
        public void Add(byte item1, byte item2, byte item3, byte item4, byte item5)
        {
            Add(new byte[] { item1, item2, item3, item4, item5 });
        }


        /// <summary>
        /// 把另一个 ByteArray 的内容整体追加到当前对象末尾。
        /// </summary>
        /// <param name="byteArray">源 ByteArray 对象。</param>
        [Description("添加一个ByteArray对象")]
        public void Add(ByteArray byteArray)
        {
            Add(byteArray.array);
        }

        /// <summary>
        /// 追加一个 ushort（2 字节），固定按大端写入：先写高字节 (value &gt;&gt; 8)，再写低字节。
        /// </summary>
        /// <param name="value">要追加的 ushort 数值。</param>
        /// <remarks>与 PLC（如 S7）的大端习惯一致；若目标设备是小端，需自行调整字节顺序。</remarks>
        [Description("添加一个ushort类型数值")]
        public void Add(ushort value)
        {
            // 大端：高字节在前
            list.Add((byte)(value >> 8));
            list.Add((byte)value);
        }

        /// <summary>
        /// 追加一个 short（2 字节），同样固定按大端写入：先写高字节，再写低字节。
        /// </summary>
        /// <param name="value">要追加的 short 数值（负数按补码处理）。</param>
        /// <remarks>右移会保留符号位，但截断成 byte 后得到的就是正确的补码字节。</remarks>
        [Description("添加一个short类型数值")]
        public void Add(short value)
        {
            // 大端：高字节在前；负数右移为算术移位，截断后仍是正确的补码字节
            list.Add((byte)(value >> 8));
            list.Add((byte)value);
        }

        #endregion

    }
}
