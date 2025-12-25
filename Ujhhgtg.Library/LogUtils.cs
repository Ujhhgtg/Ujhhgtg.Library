using Serilog;
using Serilog.Events;

namespace Ujhhgtg.Library;

public static class LogUtils
{
    public static void SetupBasicLogger(PathObject logFilePath, LogEventLevel logEventLevel = LogEventLevel.Information, RollingInterval rollingInterval = RollingInterval.Day)
    {
        Log.Logger = new LoggerConfiguration()
                    .MinimumLevel.Is(logEventLevel)
                    .WriteTo.Console()
                    .WriteTo.File(logFilePath, rollingInterval: rollingInterval)
                    .CreateLogger();
    }
}
