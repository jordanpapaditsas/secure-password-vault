using SecurePasswordVault.Models;

namespace SecurePasswordVault.Utils
{
    public class HelpersService
    {
        public static void ManualCreation(PasswordEntry passwordEntry, int minLength, int maxLength)
        {
            Console.WriteLine($"Please enter your desired password with a minimum length of {minLength} (e.g., 16):");
            while (true)
            {
                string? passwordInput = Console.ReadLine()?.Trim();
                if (!string.IsNullOrWhiteSpace(passwordInput) &&
                    passwordInput.Length >= minLength &&
                    passwordInput.Length <= maxLength)
                {
                    passwordEntry.EncryptedPassword = passwordInput;
                    Console.WriteLine($"The password \"{passwordEntry.EncryptedPassword}\" for {passwordEntry.WebsiteName} has been created successfully.");
                    break;
                }
                else
                {
                    Console.WriteLine($"Invalid input. Please enter a password with a minimum length of {minLength}.");
                }
            }
        }

        public static void AutomaticGeneration(PasswordEntry passwordEntry, int minLength, int maxLength)
        {
            Console.WriteLine($"Please enter the desired length for the password with a minimum length of {minLength} (e.g., 12):");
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

        private static string GeneratePassword(int length)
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
