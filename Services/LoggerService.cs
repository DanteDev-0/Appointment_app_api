using Appointment_app_api.Contracts;
using Serilog;

namespace Appointment_app_api.Services
{
    public class LoggerService : ILoggerService
    {
        public void LogInfo(string message) => Log.Information(message);
        public void LogWarning(string message) => Log.Warning(message);
        public void LogError(string message) => Log.Error(message);
        public void LogDebug(string message) => Log.Debug(message);
    }
}