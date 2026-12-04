using SecurePasswordVault.Models;
using SecurePasswordVault.Utils;

namespace SecurePasswordVault.Services
{
    public class PasswordActionsService
    {
        private readonly HelpersService _helpersService;

        public PasswordActionsService(HelpersService helpersService)
        {
            _helpersService = helpersService;
        }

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

            Console.WriteLine("Would you like to create a password manually or automatically? (Enter 'manual' or 'auto')");
            while (true)
            {
                var choice = Console.ReadLine()?.Trim().ToLower();
                if (choice == "manual")
                {
                    _helpersService.ManualCreation(passwordEntry, minLength, maxLength);
                    break;
                }
                else if (choice == "auto")
                {
                    _helpersService.AutomaticGeneration(passwordEntry, minLength, maxLength);
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please enter 'manual' or 'auto'.");
                }
            }
        }

       
        public string RetrievePassword(string websiteName)
        {
            string path = _helpersService.GetPasswordsFilePath();

            if (path == null || !File.Exists(path))
            {
                Console.WriteLine("Passwords file not found.");
                return string.Empty;
            }
            else
            {
                string[] lines = File.ReadAllLines(path);
                foreach (var line in lines)
                {
                    if (line.Contains(websiteName))
                    {
                        var parts = line.Split(new[] { websiteName }, StringSplitOptions.None);
                        if (parts.Length == 2)
                        {
                            string encryptedPassword = parts[1].Trim();
                            return _helpersService.Decrypt(encryptedPassword);
                        }
                    }
                }
                return string.Empty;
            }
        }
    }
}
