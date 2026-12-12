using System;
using System.Threading;
using System.Threading.Tasks;

namespace xbd.s7netplus.Internal
{
    /// <summary>
    /// 串行任务队列：把并发提交的异步操作排成先后顺序执行。
    /// <para>中文说明：S7 协议在同一连接上不支持请求并行（响应无法区分归属），</para>
    /// <para>因此每个 Plc 实例用一个 TaskQueue 保证“发一个请求、等一个响应”的严格配对。</para>
    /// </summary>
    internal class TaskQueue
    {
        // 完成标记：队列首尾的占位对象，仅用于表示“上一个任务已结束”
        private static readonly object Sentinel = new object();

        // 指向队列中最后一个任务；新任务会等待它完成后再执行
        private Task prev = Task.FromResult(Sentinel);

        /// <summary>
        /// 把异步操作加入队列：内部用 Interlocked.Exchange 原子地把自己变成队尾，
        /// 并等待前一个任务完成后再执行，从而保证严格串行；无论成功或失败都会释放后续任务。
        /// </summary>
        /// <typeparam name="T">操作返回值类型。</typeparam>
        /// <param name="action">要串行执行的异步操作。</param>
        /// <returns>操作本身的返回值。</returns>
        public async Task<T> Enqueue<T>(Func<Task<T>> action)
        {
            var tcs = new TaskCompletionSource<object>();
            await Interlocked.Exchange(ref prev, tcs.Task).ConfigureAwait(false);

            try
            {
                return await action.Invoke().ConfigureAwait(false);
            }
            finally
            {
                tcs.SetResult(Sentinel);
            }
        }
    }
}