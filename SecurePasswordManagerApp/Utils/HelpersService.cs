using SecurePasswordVault.Models;
using System.Text;

namespace SecurePasswordVault.Utils
{
    public class HelpersService
    {
        public void ManualCreation(PasswordEntry passwordEntry, int minLength, int maxLength)
        {
            Console.WriteLine($"Please enter your desired password with a minimum length of {minLength} (e.g., 16):");
            while (true)
            {
                string? passwordInput = Console.ReadLine()?.Trim();
                if (!string.IsNullOrWhiteSpace(passwordInput) &&
                    passwordInput.Length >= minLength &&
                    passwordInput.Length <= maxLength)
                {
                    var manualPassword = passwordInput;

                    Console.WriteLine($"The password \"{manualPassword}\" for {passwordEntry.WebsiteName} has been created successfully.");

                    passwordEntry.EncryptedPassword = Encrypt(manualPassword);
                    SavePasswordEntry(passwordEntry);
                    break;
                }
                else
                {
                    Console.WriteLine($"Invalid input. Please enter a password with a minimum length of {minLength}.");
                }
            }
        }

        public void AutomaticGeneration(PasswordEntry passwordEntry, int minLength, int maxLength)
        {
            Console.WriteLine($"Please enter the desired length for the password with a minimum length of {minLength} (e.g., 12):");
            while (true)
            {
                string? lengthInput = Console.ReadLine()?.Trim();

                if (int.TryParse(lengthInput, out int passwordLength) &&
                    passwordLength >= minLength &&
                    passwordLength <= maxLength)
                {
                    var generatedPassword = GeneratePassword(passwordLength);

                    Console.WriteLine($"The password \"{generatedPassword}\" for {passwordEntry.WebsiteName} has been created successfully.");

                    passwordEntry.EncryptedPassword = Encrypt(generatedPassword);
                    SavePasswordEntry(passwordEntry);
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

        public string Encrypt(string password)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(password);
            return Convert.ToBase64String(bytes);
        }

        public string Decrypt(string password)
        {
            byte[] bytes = Convert.FromBase64String(password);
            return Encoding.UTF8.GetString(bytes);
        }

        private static void SavePasswordEntry(PasswordEntry entry)
        {
            string folderPath = @"C:\passwords";
            string filePath = Path.Combine(folderPath, "passwords.txt");

            Directory.CreateDirectory(folderPath);

            string passwordBlock =
                $"{entry.WebsiteName}" + " " + $"{ entry.EncryptedPassword}{ Environment.NewLine}";

            File.AppendAllText(filePath, passwordBlock);
        }

        public string GetPasswordsFilePath()
        {
            string folderPath = @"C:\passwords";
            string filePath = Path.Combine(folderPath, "passwords.txt");
            return filePath;
        }
    }
}
