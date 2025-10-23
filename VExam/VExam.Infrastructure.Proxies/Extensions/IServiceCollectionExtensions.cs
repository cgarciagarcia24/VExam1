using VExam.Infrastructure.Proxies.Contracts;
using VExam.Infrastructure.Proxies.Implementations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Polly;
using Polly.Extensions.Http;

namespace VExam.Infrastructure.Proxies.Extensions
{
    public static class IServiceCollectionExtensions
    {
        public static IServiceCollection AddProxies(this IServiceCollection services, IConfiguration configuration)
        {
            var retryPolicy = HttpPolicyExtensions
                .HandleTransientHttpError()
                .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));

            services.AddHttpClient("VuelingProxy", client =>
            {
                client.BaseAddress = new Uri(configuration["Proxies:VSkywalker"]!);
            })
            .AddPolicyHandler(retryPolicy);

            services.AddScoped<IVuelingProxy, VuelingProxy>();

            return services;
        }
    }
}
