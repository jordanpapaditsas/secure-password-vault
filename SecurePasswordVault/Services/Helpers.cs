using SecurePasswordVault.Models;

namespace SecurePasswordVault.Services
{
    /// <summary>
    /// The Helpers class that it is responsible for providing all the neccessary methods for the password actions.
    /// </summary>
    public class Helpers
    {
        // Method for creating manually a password based on the given password input.
        public void CreatePasswordManually(PasswordEntry passwordEntry, int minLength, int maxLength)
        {
            Console.WriteLine($"Please enter your desired password with a minimum length of {minLength} (e.g., 12)");

            while(true)
            {
                string? input = Console.ReadLine()?.Trim();
                if (!string.IsNullOrWhiteSpace(input) &&
                    input.Length >= minLength &&
                    input.Length <= maxLength)
                {
                    string password = input;

                    Console.WriteLine($"The password \"{password}\" for {passwordEntry.WebsiteName} has been created successfully.");

                    break;
                }
                else
                {
                    Console.WriteLine($"Invalid input. Please enter a password with a minimum length of {minLength}.");
                }
            }
        }

        // Method for creating a password automatically based on the given desired length input.
        public void CreatePasswordAutomatically(PasswordEntry passwordEntry, int minLength, int maxLength)
        {
            Console.WriteLine($"Please enter your desired length for the password with a minimum length of {minLength} (e.g., 12)");

            while(true)
            {
                string? input = Console.ReadLine()?.Trim();

                if (int.TryParse(input, out int passwordLength) &&
                    passwordLength >= minLength &&
                    passwordLength <= maxLength)
                {
                    string password = GenerateRandomPassword(passwordLength);

                    Console.WriteLine($"The password \"{password}\" for {passwordEntry.WebsiteName} has been generated successfully.");

                    break;
                }
            }
        }

        // Method for generating a random password with the use of the Random class
        private static string GenerateRandomPassword(int length)
        {
            string validCharacters = "abcdefgijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890!@#$%^&*()";
            string password = string.Empty;
            var random = new Random();

            for (int i = 0; i < length; i++)
            {
                // Stores the index from the validCharacters string with the use of the Next method that Random class provides,
                // then populate password with the the selected validCharacter based on the index.
                int index = random.Next(validCharacters.Length);
                password += validCharacters[index];
            }

            return password;
        }
    }
}
