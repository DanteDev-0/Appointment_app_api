
namespace Appointment_app_api.Contracts
{
    public interface IRepositoryManager
    {
        IAppointmentRepository Appointment { get; }
        void Save();
    }
}