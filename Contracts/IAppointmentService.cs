
using Appointment_app_api.DataTransferObjects;
using Appointment_app_api.models;

namespace Appointment_app_api.Contracts
{
    public interface IAppointmentService
    {
        IEnumerable<Appointment> GetAllAppointments(bool trackChanges);
        IEnumerable<Appointment> GetAvailableAppointments(bool trackChanges);
        IEnumerable<Appointment> GetPendingAppointments(bool trackChanges);
        Appointment GetOneAppointmentById(int id, bool trackChanges);
        string BookAppointment(AppointmentBookDto appointmentBookDto);
        void ApproveAppointment(int id);
        void RejectAppointment(int id);
    }
}