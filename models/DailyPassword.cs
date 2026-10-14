

namespace Appointment_app_api.models
{
    public class DailyPassword
    {
        public int Id { get; set; }
        public string PasswordText { get; set; } = string.Empty;
        public DateTime DateTime { get; set; }
        public bool IsActive { get; set; } = true;
    }
}