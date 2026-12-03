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
                    HelpersService.ManualCreation(passwordEntry, minLength, maxLength);
                    break;
                }
                else if (choice == "auto")
                {
                    HelpersService.AutomaticGeneration(passwordEntry, minLength, maxLength);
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
            //TODO Implementation of the method to retrieve. (Based on websiteName) 
            return "RetrievedPasswordFor" + websiteName;
        }

       
    }
}
