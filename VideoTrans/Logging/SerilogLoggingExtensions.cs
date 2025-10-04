using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;

namespace VideoTrans.Logging
{
    public static class SerilogLoggingExtensions
    {
        public static IServiceCollection AddSerilogLogging(
            this IServiceCollection services, IConfiguration configuration)
        {
            return services.AddLogging(loggingBuilder =>
            {

                // 绑定到全局Logger实例
                Log.Logger = new LoggerConfiguration()
                    .ReadFrom.Configuration(configuration)
                    //.MinimumLevel.Debug()
                    //.Enrich.FromLogContext()
                    //.WriteTo.Console()
                    .CreateLogger();

                // 清除默认 Providers
                loggingBuilder.ClearProviders();

                // 使用 Serilog 输出日志
                loggingBuilder.AddSerilog();
            });
        }
    }
}
