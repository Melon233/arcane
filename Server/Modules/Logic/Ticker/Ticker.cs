using System.Diagnostics;
using System.Threading;

namespace Xuan.Server.Ticker
{
    public class Ticker
    {
        // 设定固定更新频率，例如每秒 50 次 (0.02s)
        private const double FixedDeltaTime = 0.02;
        private bool _isRunning = true;

        public void Run()
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            double accumulator = 0.0;
            double currentTime = stopwatch.Elapsed.TotalSeconds;

            while (_isRunning)
            {
                double newTime = stopwatch.Elapsed.TotalSeconds;
                double frameTime = newTime - currentTime; // 这一帧消耗的时间
                currentTime = newTime;

                // 防止“死亡螺旋”：如果某帧卡顿太久，限制累加上限
                if (frameTime > 0.25) frameTime = 0.25;

                accumulator += frameTime;

                // --- FixedUpdate 部分 ---
                // 只要累加器时间足够，就执行一次或多次固定更新
                while (accumulator >= FixedDeltaTime)
                {
                    accumulator -= FixedDeltaTime;
                }



                // 适当休眠防止 CPU 空转占用过高
                Thread.Sleep(1);
            }
        }
    }
}