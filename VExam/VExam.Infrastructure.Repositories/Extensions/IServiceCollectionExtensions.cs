using InvoiceEF.Crud.Infrastructure.Base.Contracts;
using InvoiceEF.Crud.Infrastructure.Base.Implementations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace VExam.Infrastructure.Repositories.Extensions
{
    public static class IServiceCollectionExtensions
    {
        public static void AddInfrastructureLayer(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddRepositoriesLayer(configuration);
            services.AddRedisCacheService(configuration);
        }

        public static void AddRepositoriesLayer(this IServiceCollection services, IConfiguration configuration)
        {
            // Register services here
            services
                .AddScoped<IClientRepository, ClientRepository>()
                .AddScoped<ICompanyRepository, CompanyRepository>()
                .AddScoped<IInvoiceRepository, InvoiceRepository>()
                .AddScoped<IInvoiceLineRepository, InvoiceLineRepository>()
                .AddScoped<IForbesRepository, ForbesRepository>()

                .AddScoped<IMapper<ClientEntity, Client>, ClientMapper>()
                .AddScoped<IMapper<CompanyEntity, Company>, CompanyMapper>()
                .AddScoped<IMapper<InvoiceEntity, Invoice>, InvoiceMapper>()
                .AddScoped<IMapper<InvoiceLineEntity, InvoiceLine>, InvoiceLineMapper>()
                .AddScoped<IMapper<ForbesPersonEntity, ForbesPerson>, ForbesMapper>()

                .AddScoped<IUnitOfWork, UnitOfWork>()

                .AddDbContext<AppDbContext>(options =>
                    options.UseSqlServer(
                        configuration.GetConnectionString("InvoiceDocker2"),
                        sqlOptions =>
                        {
                            sqlOptions.EnableRetryOnFailure();
                            sqlOptions.CommandTimeout(30);
                        }
                    )
                );
        }

        private static void AddRedisCacheService(this IServiceCollection services, IConfiguration configuration)
        {
            var redisConnectionString = configuration.GetConnectionString("RedisConnection");

            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisConnectionString;
                options.InstanceName = "InvoiceForbes";
            });

            services.AddSingleton<IConnectionMultiplexer>(sp =>
                ConnectionMultiplexer.Connect(redisConnectionString!));
            
            services.AddScoped<ICacheService, RedisCacheService>();
        }
    }
}
