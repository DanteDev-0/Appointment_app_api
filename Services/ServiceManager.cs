

using Appointment_app_api.Contracts;

namespace Appointment_app_api.Services
{

    public class ServiceManager(IRepositoryManager repositoryManager) : IServiceManager
    {
        private readonly Lazy<IAppointmentService> _appointmentService = new Lazy<IAppointmentService>(() => new AppointmentService(repositoryManager));

        public IAppointmentService AppointmentService => _appointmentService.Value;
    }

}