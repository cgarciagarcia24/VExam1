using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using VExam.Application.Contracts;
using VExam.Application.Services.Implementations;

namespace VExam.Application.Services.Extensions
{
    public static class IServiceCollectionExtensions
    {
        public static void AddApplicationLayer(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddServicesLayer();
            services.AddHealthChecksService(configuration);


        }

        public static void AddServicesLayer(this IServiceCollection services)
        {
            // Register services here
            services
                .AddScoped<IFlightService, FlightService>()
                .AddScoped<IPassengerService, PassengerService>()
                .AddScoped<IBaggageService, BaggageService>()
                .AddScoped<IVuelingService, VuelingService>();

            services 
                .AddHostedService<VuelingSeeder>();

        }

        public static void AddHealthChecksService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHealthChecks()
                .AddCheck("Api", () => HealthCheckResult.Healthy("API is running"))
                .AddSqlServer(
                    connectionString: configuration.GetConnectionString("VExamDb")!,
                    healthQuery: "SELECT 1;",
                    failureStatus: HealthStatus.Unhealthy,
                    timeout: TimeSpan.FromSeconds(5),
                    tags: new[] { "Database" })
                .AddRedis(
                    redisConnectionString: configuration.GetConnectionString("RedisConnection")!,
                    failureStatus: HealthStatus.Unhealthy,
                    timeout: TimeSpan.FromSeconds(3),
                    tags: new[] { "Inmemory Database" });
        }
    }
}
