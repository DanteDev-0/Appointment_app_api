using Appointment_app_api.Contracts;
using Appointment_app_api.models;

namespace Appointment_app_api.BackgroundServices;

public class AppointmentGeneratorService(IServiceScopeFactory scopeFactory) : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory = scopeFactory;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {

        while (!stoppingToken.IsCancellationRequested)
        {

            var now = DateTime.Now;
            var nextMidnight = now.Date.AddDays(1).AddMinutes(1);
            var timeToWait = nextMidnight - now;


            await Task.Delay(timeToWait, stoppingToken);


            using (var scope = _scopeFactory.CreateScope())
            {
                var repositoryManager = scope.ServiceProvider.GetRequiredService<IRepositoryManager>();
                GenerateDailySlots(repositoryManager);
            }
        }
    }

    private static void GenerateDailySlots(IRepositoryManager manager)
    {
        var todayDate = DateTime.Today;
        TimeOnly dayStarterTime = new(9, 00);
        TimeOnly dayEndTime = new(16, 30);

        while (dayStarterTime < dayEndTime)
        {
            var newAppointment = new Appointment
            {
                AppointmentDate = todayDate.Date,
                TimeSlot = dayStarterTime.ToString(),
                AppointmentStatus = AppointmentStatus.Available
            };

            manager.Appointment.CreateAppointment(newAppointment);

            dayStarterTime = dayStarterTime.AddMinutes(30);
            if (dayStarterTime == new TimeOnly(12, 00))
            {
                dayStarterTime = dayStarterTime.AddHours(1);
                continue;
            }
        }

        manager.Save();
    }
}