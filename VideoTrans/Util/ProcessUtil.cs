using System.Diagnostics;

namespace VideoTrans.Util
{
    public static class ProcessUtil
    {
        public async static Task<Process?> ExecuteAsync(ProcessStartInfo processInfo)
        {
            Console.WriteLine($"{processInfo.FileName} {processInfo.Arguments}");
            var process = Process.Start(processInfo);
            if (process != null)
            {
                process.Exited += (send, args) => process.Kill();
                await process.WaitForExitAsync();
            }
            return process;
        }
    }
}
