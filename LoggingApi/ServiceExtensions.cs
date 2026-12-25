namespace LoggingApi.Services;

using Configurations.Logger;
using Configurations.Swagger;

public static class ServiceExtensions
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddLoggerConfiguration();

        services.AddControllers();
        
        services.AddEndpointsApiExplorer();
        
        services.AddSwaggerConfiguration();

        return services;    
    }
}