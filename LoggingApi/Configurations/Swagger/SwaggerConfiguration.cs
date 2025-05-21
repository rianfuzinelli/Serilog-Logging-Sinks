namespace LoggingApi.Configurations.Swagger;

using Microsoft.OpenApi.Models;

public static class SwaggerConfiguration
{
    public static void AddSwaggerConfiguration(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo()
            {
                Title = "Logging API",
                Description = "Serilog & Log",
                Contact = new OpenApiContact
                {
                    Name = "Rian Fuzinelli",
                    Url = new Uri("https://github.com/RianFuzinelli")
                }
            });
        });
    }
}