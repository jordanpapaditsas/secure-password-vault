using SecurePasswordVault.Models;

namespace SecurePasswordVault.Services
{
    /// <summary>
    /// The main service class that it is repsonsible for executing the password management actions.
    /// </summary>
    public class PasswordActions
    {
        // Inject helpers class instance that will be used for password creation.
        private readonly Helpers _helpers;
        public PasswordActions(Helpers helpers)
        {
            _helpers = helpers;
        }

        public void CreatePassword()
        {
            int minLength = 12;
            int maxLength = 48;
            var passwordEntry = new PasswordEntry();

            while (true)
            {
                Console.WriteLine("Please enter a website or a service name(e.g, Google, Facebook, Instagram)");
                string? input = Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    passwordEntry.WebsiteName = input;
                    break;
                }
                else
                {
                    Console.WriteLine("Website or service name cannot be empty. Please try again.");
                }
            }

            // Prompts the user to type "manual" or "auto" for executing action accordingly.
            Console.WriteLine("Would you like to create a password manually or automatically? (Enter \"manual\" or \"auto\")");

            while(true)
            {
                string? input = Console.ReadLine()?.Trim().ToLower();
                if (input == "manual")
                {
                    _helpers.CreatePasswordManually(passwordEntry, minLength, maxLength);
                    break;
                }
                else if (input == "auto")
                {
                    _helpers.CreatePasswordAutomatically(passwordEntry, minLength, maxLength);
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter \"manual\" or \"auto\".");
                }
            }
        }
    }
}
