using Appointment_app_api.BackgroundServices;
using Appointment_app_api.Contracts;
using Appointment_app_api.Data;
using Appointment_app_api.Repositories;
using Appointment_app_api.Services;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace Appointment_app_api.Extensions
{
    public static class ServiceExtensions
    {
        public static void ConfigureSqlContext(this IServiceCollection services,
        IConfiguration configuration) => services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        public static void ConfigureRepositoryManager(this IServiceCollection services) =>
            services.AddScoped<IRepositoryManager, RepositoryManager>();

        public static void ConfigureServiceManager(this IServiceCollection services) =>
            services.AddScoped<IServiceManager, ServiceManager>();

        public static void ConfigureAnonymousNameService(this IServiceCollection services) =>
            services.AddScoped<IAnonymousNameService, AnonymousNameService>();

        public static void ConfigureBackGroundService(this IServiceCollection services) =>
            services.AddHostedService<AppointmentGeneratorService>();

        public static void ConfigureLoggerService(this IServiceCollection services) =>
            services.AddSingleton<ILoggerService, LoggerService>();

        public static void ConfigureMapper(this IServiceCollection services) =>
            services.AddAutoMapper(config =>
            {
                config.AddMaps(typeof(Program));
            });

        public static void ConfigureLogger(this ConfigureHostBuilder host)
        {
            host.UseSerilog((context, configuration) =>
            {
                configuration
                    .WriteTo.Console()
                    .WriteTo.File(
                                path: "Logs/logs-.txt",
                                rollingInterval: RollingInterval.Day,
                                fileSizeLimitBytes: 10 * 1024 * 1024,
                                rollOnFileSizeLimit: true,
                                retainedFileCountLimit: 30
                                );
            });
        }
    }


}