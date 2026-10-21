

namespace Appointment_app_api.Contracts
{
    public interface IAnonymousNameService
    {
        string GenerateAnonymousName();
        string GenerateSecretCode();
    }
}