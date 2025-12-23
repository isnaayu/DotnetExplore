using Application.Common.Setting;
using Application.Middlewares;
using Application.Security.Authetication;
using Application.Services;
using Infrastructure.Persistance;
using Infrastructure.Persistance.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Extensions
{
    public static class IServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext(configuration);
            services.AddRedisConfig(configuration);
            services.AddRepositories();
            services.AddTransient<SecurityHeaderMiddleware>();
            services.AddTransient<IChacedApiKeyValidation, ChacedApiKeyValidation>();
           
            return services;
        }

        public static void AddDbContext(this IServiceCollection services, IConfiguration configuration)
        {
            var dbSection = configuration.GetSection(nameof(DbSettings));
            services.Configure<DbSettings>(dbSection);
            var dbSettings = dbSection.Get<DbSettings>();
            if (dbSettings == null)
            {
                throw new ArgumentNullException(nameof(dbSettings), "Database settings are not configured.");
            }
            services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());
            var connUrl = dbSettings.DbConnectionUrl;
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(connUrl, sqlOption =>
                {
                    sqlOption.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
                });
            });

        }

        private static void AddRepositories(this IServiceCollection services)
        {
            services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
            services.AddScoped<IUsersRepository, UsersRepository>();
            services.AddScoped<IOrdersRepository, OrdersRepository>();
            services.AddScoped<ITicketRepository, TicketRepository>();
            //services.AddHostedService<BackgroundJob>();
            services.AddSingleton<IBackgroundJobHandler, BackgroundJobHandler>();
        }

        private static void AddRedisConfig(this IServiceCollection services, IConfiguration configuration) 
        {
            var cacheSection = configuration.GetSection(nameof(CacheSettings));
            services.Configure<CacheSettings>(cacheSection);
            var cacheSetting = cacheSection.Get<CacheSettings>();


            services.AddStackExchangeRedisCache(option => {
                option.Configuration = cacheSetting.CacheConnectionUrl;
                option.ConfigurationOptions = new StackExchange.Redis.ConfigurationOptions()
                {
                 AbortOnConnectFail = true,
                 EndPoints = {option.Configuration}

                };

            });
                   
        }

    }
}
