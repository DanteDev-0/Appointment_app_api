using Appointment_app_api.Contracts;

namespace Appointment_app_api.Services
{
    public class AnonymousNameService : IAnonymousNameService
    {
        public string GenerateAnonymousName()
        {
            string letters = "ABCDEFGHJKLMNPRSTUVYZ";
            Random random = new();

            int firstNumber = random.Next(letters.Length);
            int secondNumber = random.Next(letters.Length);
            int randomNumber = random.Next(10, 100);

            string firstLetter = letters[firstNumber].ToString();
            string secondLetter = letters[secondNumber].ToString();

            return $"{firstLetter}{secondLetter}-{randomNumber}";

        }

        public string GenerateSecretCode()
        {
            return new Random().Next(1000, 10000).ToString();
        }
    }
}