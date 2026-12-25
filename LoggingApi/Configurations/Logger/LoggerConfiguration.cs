namespace LoggingApi.Configurations.Logger;

using Serilog;

public static class LoggerConfiguration
{
    public static void AddLoggerConfiguration(this IServiceCollection services)
    {
        Log.Logger = new Serilog.LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.Console()
            .WriteTo.File("log.txt",
                rollingInterval: RollingInterval.Day)
            .WriteTo.Seq("http://localhost:5341")
            .CreateLogger();

        services.AddSerilog();
    }
}