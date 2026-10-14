
using Appointment_app_api.models;
using Microsoft.EntityFrameworkCore;

namespace Appointment_app_api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<DailyPassword> DailyPasswords { get; set; }
    }
}