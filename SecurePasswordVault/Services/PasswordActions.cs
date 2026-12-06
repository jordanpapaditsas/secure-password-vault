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

        public string RetrievePassword(string websiteName)
        {
            // Get the path to the passwords file using the helpers service.
            string path = _helpers.GetPasswordsFilePath();

            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                Console.WriteLine("Passwords file not found.");
                return string.Empty;
            }
            else
            {
                // With the help of File class, read all lines from the passwords.txt file
                // and search for the line that contains the website or service name provided by the user input.
                string[] lines = File.ReadAllLines(path);
                foreach(var line in lines)
                {
                    if (line.Contains(websiteName))
                    {
                        // If the line contains the website or the service name, split the line into parts,
                        // using the input provided as the delimiter, then retrieve the encrypted password from the second part of the split line.
                        var parts = line.Split(new[] { websiteName }, StringSplitOptions.None);
                        if (parts.Length == 2)
                        {
                            string encryptedPassword = parts[1].Trim();
                            return _helpers.Decrypt(encryptedPassword);
                        }
                    }
                }
                return string.Empty;
            }
        }
    }
}
