using Appointment_app_api.models;

namespace Appointment_app_api.DataTransferObjects
{
    public record AppointmentResultDto(int Id, DateTime AppointmentDate, string TimeSlot, AppointmentStatus AppointmentStatus, string? AnonymousName);
}