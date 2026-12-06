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
                    passwordEntry.EncryptedPassword = Encrypt(password);
                    SavePasswordEntry(passwordEntry);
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

                // Guard against invalid input(e.g., given string characters instead of numbers for password length).
                if (int.TryParse(input, out int passwordLength) &&
                    passwordLength >= minLength &&
                    passwordLength <= maxLength)
                {
                    string password = GenerateRandomPassword(passwordLength);

                    Console.WriteLine($"The password \"{password}\" for {passwordEntry.WebsiteName} has been generated successfully.");
                    passwordEntry.EncryptedPassword = Encrypt(password);
                    SavePasswordEntry(passwordEntry);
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

        // Method for encrypting a password using a simple substitution cipher.
        public string Encrypt(string password)
        {
            // Convert the password string to an array of characters.
            char[] characters = password.ToCharArray();

            // Loop through each character in the array 
            // and shift the current character one position forward to encrypt it.
            for (int i = 0; i < characters.Length; i++)
            {
                characters[i] = (char)(characters[i] + 1);
            }

            // Create a new password string and return it based on the character array encryption.
            return new string(characters);
        }

        // Method for decrypting a password using a simple substitution cipher.
        public string Decrypt(string password)
        {
            // Convert the password string to an array of characters.
            char[] characters = password.ToCharArray();

            // Loop through each character in the array 
            // and shift the current character one position backward to decrypt it.
            for (int i = 0; i < characters.Length; i++)
            {
                characters[i] = (char)(characters[i] - 1);
            }

            // Create a new password string and return it based on the character array decryption.
            return new string(characters);
        }

        private static void SavePasswordEntry(PasswordEntry entry)
        {
            string folderPath = @"C:\passwords";
            string filePath = Path.Combine(folderPath, "passwords.txt");

            Directory.CreateDirectory(folderPath);

            string passwordEntry = $"{entry.WebsiteName}" + " " + $"{entry.EncryptedPassword}{Environment.NewLine}";

            File.AppendAllText(filePath, passwordEntry);
        }
    }
}
