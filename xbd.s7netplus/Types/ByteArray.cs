using System.Collections.Generic;

namespace xbd.s7netplus.Types
{
    /// <summary>
    /// 报文拼装用的可增长字节缓冲区（内部封装 List&lt;byte&gt;）。
    /// <para>中文说明：提供索引读写、整体转数组、按大端序追加 16 位字等便捷操作，</para>
    /// <para>用于逐步拼接 S7 请求报文。</para>
    /// </summary>
    class ByteArray
    {
        List<byte> list = new List<byte>();

        /// <summary>按索引读写缓冲区中的单个字节（用于回填报文长度、参数个数等字段）。</summary>
        /// <param name="index">字节下标。</param>
        /// <returns>该位置的字节值。</returns>
        public byte this[int index]
        {
            get => list[index];
            set => list[index] = value;
        }

        /// <summary>把当前缓冲区内容复制成 byte[]（每次调用都会新建数组）。</summary>
        public byte[] Array
        {
            get { return list.ToArray(); }
        }

        /// <summary>当前缓冲区中的字节数。</summary>
        public int Length => list.Count;

        /// <summary>创建空缓冲区。</summary>
        public ByteArray()
        {
            list = new List<byte>();
        }

        /// <summary>创建带有初始容量的缓冲区（仅预分配，Length 仍为 0）。</summary>
        /// <param name="size">预估容量。</param>
        public ByteArray(int size)
        {
            list = new List<byte>(size);
        }
        
        /// <summary>清空缓冲区内容。</summary>
        public void Clear()
        {
            list = new List<byte>();
        }

        /// <summary>追加一个字节。</summary>
        /// <param name="item">要追加的字节。</param>
        public void Add(byte item)
        {
            list.Add(item);
        }

        /// <summary>按大端序（高字节在前）追加一个 16 位值。</summary>
        /// <param name="value">要追加的值。</param>
        public void AddWord(ushort value)
        {
            list.Add((byte) (value >> 8));
            list.Add((byte) value);
        }

        /// <summary>追加一个字节数组。</summary>
        /// <param name="items">要追加的字节序列。</param>
        public void Add(byte[] items)
        {
            list.AddRange(items);
        }

        /// <summary>追加一个字节序列。</summary>
        /// <param name="items">要追加的字节序列。</param>
        public void Add(IEnumerable<byte> items)
        {
            list.AddRange(items);
        }

        /// <summary>追加另一个 ByteArray 的全部内容。</summary>
        /// <param name="byteArray">源缓冲区。</param>
        public void Add(ByteArray byteArray)
        {
            list.AddRange(byteArray.Array);
        }
    }
}
