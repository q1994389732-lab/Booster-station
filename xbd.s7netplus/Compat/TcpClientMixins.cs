using System.Net.Sockets;

namespace xbd.s7netplus
{

    /// <summary>
    /// TcpClientMixins
    /// <para>中文说明：.NET Standard 1.3 缺少 TcpClient.Close()/Connect(host, port) 的同步重载，</para>
    /// <para>这里用同步等待异步的方式补齐，使上层代码在各目标框架下写法一致。</para>
    /// </summary>
    public static class TcpClientMixins
    {
#if NETSTANDARD1_3

        /// <summary>
        /// 关闭连接
        /// </summary>
        /// <param name="tcpClient"></param>
        public static void Close(this TcpClient tcpClient)
        {
            tcpClient.Dispose();
        }

        /// <summary>
        /// 建立连接
        /// </summary>
        /// <param name="tcpClient"></param>
        /// <param name="host"></param>
        /// <param name="port"></param>
        public static void Connect(this TcpClient tcpClient, string host, int port)
        {
            tcpClient.ConnectAsync(host, port).GetAwaiter().GetResult();
        }
#endif
    }
}
