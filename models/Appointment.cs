

namespace Appointment_app_api.models
{
    public class Appointment
    {
        public int Id { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string TimeSlot { get; set; } = string.Empty;
        public AppointmentStatus AppointmentStatus { get; set; } = AppointmentStatus.Available;
        public string? AnonymousName { get; set; }
        public string? SecretCode { get; set; }
    }
}