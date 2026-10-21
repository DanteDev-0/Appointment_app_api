
using Appointment_app_api.DataTransferObjects;
using Appointment_app_api.models;

namespace Appointment_app_api.Contracts
{
    public interface IAppointmentService
    {
        IEnumerable<AppointmentResultDto> GetAllAppointments(bool trackChanges);
        IEnumerable<AppointmentResultDto> GetAvailableAppointments(bool trackChanges);
        IEnumerable<AppointmentResultDto> GetPendingAppointments(bool trackChanges);
        AppointmentResultDto GetOneAppointmentById(int id, bool trackChanges);
        (string TicketCode, string SecretCode) BookAppointment(AppointmentBookDto appointmentBookDto);
        void ApproveAppointment(int id);
        void RejectAppointment(int id);
        void CancelAppointment(AppointmentCancelDto appointmentCancel);
    }
}