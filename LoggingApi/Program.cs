namespace LoggingApi;

using LoggingApi.Middlewares;
using Serilog;
using Services;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        
        builder.Services.AddServices();

        var app = builder.Build();
        
        ApplicationBuilder.UseMiddleware(app, app.Environment);
        
        app.Run();
    }
}