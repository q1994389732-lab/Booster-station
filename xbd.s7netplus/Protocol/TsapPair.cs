using System;

namespace xbd.s7netplus.Protocol
{
    /// <summary>
    /// Implements a pair of TSAP addresses used to connect to a PLC.
    /// <para>中文说明：一对 TSAP —— Local 为本机侧，Remote 为 PLC 侧，二者都会写进 COTP 连接请求报文。</para>
    /// </summary>
    public class TsapPair
    {
        /// <summary>
        /// The local <see cref="Tsap" />.
        /// <para>中文：本地 TSAP，多数设备使用 (0x01, 0x00)。</para>
        /// </summary>
        public Tsap Local { get; set; }

        /// <summary>
        /// The remote <see cref="Tsap" />
        /// <para>中文：远端（PLC 侧）TSAP，由机架号与槽号推导。</para>
        /// </summary>
        public Tsap Remote { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="TsapPair" /> class using the specified local and
        /// remote TSAP.
        /// </summary>
        /// <param name="local">The local TSAP.</param>
        /// <param name="remote">The remote TSAP.</param>
        public TsapPair(Tsap local, Tsap remote)
        {
            Local = local;
            Remote = remote;
        }

        /// <summary>
        /// Builds a <see cref="TsapPair" /> that can be used to connect to a PLC using the default connection
        /// <para>中文说明：按 CPU 型号与机架/槽号生成默认 TSAP 对。S7-300/400 常用 rack=0、slot=2，</para>
        /// <para>S7-1200/1500 常用 rack=0、slot=1（若通过外部 CP 网卡需相应调整）。</para>
        /// addresses.
        /// </summary>
        /// <remarks>
        /// The remote TSAP is constructed using <code>new Tsap(0x03, (byte) ((rack &lt;&lt; 5) | slot))</code>.
        /// </remarks>
        /// <param name="cpuType">The CPU type of the PLC.</param>
        /// <param name="rack">The rack of the PLC's network card.</param>
        /// <param name="slot">The slot of the PLC's network card.</param>
        /// <returns>A TSAP pair that matches the given parameters.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The <paramref name="cpuType"/> is invalid.
        ///
        /// -or-
        ///
        /// The <paramref name="rack"/> parameter is less than 0.
        ///
        /// -or-
        ///
        /// The <paramref name="rack"/> parameter is greater than 15.
        ///
        /// -or-
        ///
        /// The <paramref name="slot"/> parameter is less than 0.
        ///
        /// -or-
        ///
        /// The <paramref name="slot"/> parameter is greater than 15.</exception>
        public static TsapPair GetDefaultTsapPair(CpuType cpuType, int rack, int slot)
        {
            if (rack < 0) throw InvalidRackOrSlot(rack, nameof(rack), "minimum", 0);
            if (rack > 0x0F) throw InvalidRackOrSlot(rack, nameof(rack), "maximum", 0x0F);

            if (slot < 0) throw InvalidRackOrSlot(slot, nameof(slot), "minimum", 0);
            if (slot > 0x0F) throw InvalidRackOrSlot(slot, nameof(slot), "maximum", 0x0F);

            // 不同型号的默认 TSAP 不同：S7-200 用 0x1000/0x1001，S7-1200/1500/300/400 用 0x0100 + 由 rack/slot 推导的远端 TSAP
            switch (cpuType)
            {
                case CpuType.S7200:
                    return new TsapPair(new Tsap(0x10, 0x00), new Tsap(0x10, 0x01));
                case CpuType.Logo0BA8:
                    // The actual values are probably on a per-project basis
                    return new TsapPair(new Tsap(0x01, 0x00), new Tsap(0x01, 0x02));
                case CpuType.S7200Smart:
                case CpuType.S71200:
                case CpuType.S71500:
                case CpuType.S7300:
                case CpuType.S7400:
                    // Testing with S7 1500 shows only the remote TSAP needs to match. This might differ for other
                    // PLC types.
                    return new TsapPair(new Tsap(0x01, 0x00), new Tsap(0x03, (byte) ((rack << 5) | slot)));
                default:
                    throw new ArgumentOutOfRangeException(nameof(cpuType), "Invalid CPU Type specified");
            }
        }

        /// <summary>构造“机架号/槽号越界”的参数异常，消息中同时给出十进制与十六进制值。</summary>
        /// <param name="value">实际传入的值。</param>
        /// <param name="name">参数名。</param>
        /// <param name="extrema">边界描述（minimum/maximum）。</param>
        /// <param name="extremaValue">允许的边界值。</param>
        /// <returns>可用于抛出的异常实例。</returns>
        private static ArgumentOutOfRangeException InvalidRackOrSlot(int value, string name, string extrema,
            int extremaValue)
        {
            return new ArgumentOutOfRangeException(name,
                $"Invalid {name} value specified (decimal: {value}, hexadecimal: {value:X}), {extrema} value " +
                $"is {extremaValue} (decimal) or {extremaValue:X} (hexadecimal).");
        }
    }
}