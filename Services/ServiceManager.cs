using Appointment_app_api.Contracts;
using AutoMapper;

namespace Appointment_app_api.Services;

public class ServiceManager(IRepositoryManager repositoryManager, IAnonymousNameService nameService, IMapper mapper) : IServiceManager
{
    private readonly Lazy<IAppointmentService> _appointmentService = new Lazy<IAppointmentService>(() => new AppointmentService(repositoryManager, nameService, mapper));

    public IAppointmentService AppointmentService => _appointmentService.Value;
}
