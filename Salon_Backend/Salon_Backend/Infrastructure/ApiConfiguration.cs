using Microsoft.OpenApi;

namespace Salon_Backend.Infrastructure;

public static class ApiConfiguration
{
    public const string CorsPolicy = "FrontendLocalhost";

    public static IServiceCollection AddApiConfiguration(this IServiceCollection services)
    {
        services.AddCors(options => options.AddPolicy(CorsPolicy, policy => policy
            .SetIsOriginAllowed(origin => Uri.TryCreate(origin, UriKind.Absolute, out var uri) && uri.IsLoopback)
            .AllowAnyHeader()
            .AllowAnyMethod()));
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options => options.SwaggerDoc("v1", new OpenApiInfo { Title = "Salon Backend API", Version = "v1" }));
        return services;
    }

    public static WebApplication UseApiConfiguration(this WebApplication app)
    {
        app.UseSwagger();
        app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "Salon Backend API v1"));
        return app;
    }
}
