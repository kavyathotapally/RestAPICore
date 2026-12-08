
using Common.Authentication;
using Common.DB.MySQL;
using Common.Logging;
using Common.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Providers.Extensions;
using RedisCache.Redis;
using Serilog;


namespace Common.Extensions;

public static class CommonServiceExtensions
{
    public static IServiceCollection AddCommonServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Serilog
        Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(configuration)
            .Enrich.FromLogContext()
            .Enrich.With(new TraceIdEnricher())
            .CreateLogger();

        // Authentication
        services.AddAuthentication("Token")
            .AddScheme<AuthenticationSchemeOptions, AccessTokenHandler>(
                "Token", options => { });

        services.AddAuthorization();

        // Controllers

        services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
        options.JsonSerializerOptions.DefaultIgnoreCondition =
            System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
    });

        // Swagger
        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(options =>
        {
            options.AddSecurityDefinition("Token", new OpenApiSecurityScheme
            {
                Name = "access-token",
                Type = SecuritySchemeType.ApiKey,
                In = ParameterLocation.Header,
                Description = "Paste your generated access token"
            });

            options.AddSecurityRequirement(document =>
                new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecuritySchemeReference("Token", document),
                        new List<string>()
                    }
                });
        });

        // Options
        services.Configure<AccessTokenOptions>(configuration.GetSection("AccessToken"));
        services.AddSingleton(sp => sp.GetRequiredService<IOptions<AccessTokenOptions>>().Value);

        // Services
        services.AddScoped<CacheService>();
        services.AddScoped<GDSDBRepository>();
        services.AddSingleton<RedisFactory>();

        services.AddProviderServices(configuration);

        return services;
    }

    public static WebApplication UseCommonMiddleware(this WebApplication app)
    {
        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        return app;
    }
}
