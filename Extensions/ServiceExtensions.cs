using Appointment_app_api.Contracts;
using Appointment_app_api.Data;
using Appointment_app_api.Repositories;
using Appointment_app_api.Services;
using Microsoft.EntityFrameworkCore;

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
    }

}