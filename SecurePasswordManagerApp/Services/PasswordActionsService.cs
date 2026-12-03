using SecurePasswordVault.Models;

namespace SecurePasswordVault.Services
{
    public class PasswordActionsService
    {
        public void CreatePassword()
        {
            const int minLength = 12;
            const int maxLength = 48;
            var passwordEntry = new PasswordEntry();

            while (true)
            {
                Console.WriteLine("Please enter a Website or a service name(e.g., Google, Facebook)");
                var nameInput = Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(nameInput))
                {
                    passwordEntry.WebsiteName = nameInput;
                    break;
                }
                else
                {
                    Console.WriteLine("Website or service name cannot be empty. Please try again.");
                }
            }

            Console.WriteLine($"Please enter the desired length for the password with a minimum length of {minLength} (e.g., 16):");
            while (true)
            {
                string? lengthInput = Console.ReadLine()?.Trim();

                if (int.TryParse(lengthInput, out int passwordLength) &&
                    passwordLength >= minLength &&
                    passwordLength <= maxLength)
                {
                    passwordEntry.EncryptedPassword = GeneratePassword(passwordLength);
                    Console.WriteLine($"The password \"{passwordEntry.EncryptedPassword}\" for {passwordEntry.WebsiteName} has been created successfully.");
                    break;
                }
                else
                {
                    Console.WriteLine($"Invalid input. Please enter a whole number with a minimum length of {minLength}.");

                }
            }
        }

        public string RetrievePassword(string websiteName)
        {
            //TODO Implementation of the method to retrieve. (Based on websiteName) 
            return "RetrievedPasswordFor" + websiteName;
        }

       private string GeneratePassword(int length)
        {
            const string validChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890!@#$%^&*()";
            var password = "";
            var random = new Random();
            for (int i = 0; i < length; i++)
            {
                int index = random.Next(validChars.Length);
                password += validChars[index];
            }

            return password;
        }
    }
}
