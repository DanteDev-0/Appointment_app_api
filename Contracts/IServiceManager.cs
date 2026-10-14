

namespace Appointment_app_api.Contracts
{
    public interface IServiceManager
    {
        IAppointmentService AppointmentService { get; }
    }
}