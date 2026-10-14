
using Appointment_app_api.models;

namespace Appointment_app_api.Contracts
{
    public interface IAppointmentRepository
    {
        IQueryable<Appointment> GetAllAppointments(bool trackChanges);
        IQueryable<Appointment> GetAvailableAppointments(bool trackChanges);
        Appointment? GetAppointmentById(int id, bool trackChanges);
        void CreateAppointment(Appointment appointment);
        void Update(Appointment appointment);
        void DeleteAppointment(Appointment appointment);
        bool CheckExistAnonymousName(string anonymousName);
    }
}