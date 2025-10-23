using InvoiceEF.Crud.Infrastructure.Base.Contracts;
using InvoiceEF.Crud.Infrastructure.Base.Implementations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using VExam.Domain.Entities;
using VExam.Domain.RepositoryContracts;
using VExam.Infrastructure.Bases.Implementations;
using VExam.Infrastructure.Context.Implementations;
using VExam.Infrastructure.Datamodels;
using VExam.Infrastructure.Datamodels.Mappers;
using VExam.Infrastructure.Repositories.Implementations;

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
                .AddScoped<IFlightRepository, FlightRepository>()
                .AddScoped<IPassengerRepository, PassengerRepository>()
                .AddScoped<IBaggageRepository, BaggageRepository>()

                .AddScoped<IMapper<FlightEntity, Flight>, FlightMapper>()
                .AddScoped<IMapper<PassengerEntity, Passenger>, PassengerMapper>()
                .AddScoped<IMapper<BaggageEntity, Baggage>, BaggageMapper>()


                .AddScoped<IUnitOfWork, UnitOfWork>()

                .AddDbContext<AppDbContext>(options =>
                    options.UseSqlServer(
                        configuration.GetConnectionString("VExamDb"),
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
