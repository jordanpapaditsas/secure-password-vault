using SecurePasswordVault.Utils;

namespace SecurePasswordVault.Services
{
    public class PasswordManager
    {   
        public void Run() 
        {
            var menu = new ConsoleMenu([
                "Please choose your action below:",
                "1) Create new password",
                "2) Retrieve a password",
                "3) Quit the program"],
                "Welcome to the Secure Password Vault. Here you can manage your passwords safely.");

            var helpersService = new HelpersService();
            var vaultService = new PasswordActionsService(helpersService);
            bool pendingAction = true;

            menu.ShowWelcomeMessage();

            while (pendingAction) {
                menu.Display();

                switch (Console.ReadLine()?.Trim())
                {
                    case "1":
                        vaultService.CreatePassword();
                        break;
                    case "2":
                        var websiteName = Console.ReadLine()?.Trim();
                        if (!string.IsNullOrWhiteSpace(websiteName))
                        {
                            string retrievedPassword = vaultService.RetrievePassword(websiteName);
                            if (!string.IsNullOrWhiteSpace(retrievedPassword))
                            {
                                Console.WriteLine($"Retrieved password for {websiteName}: {retrievedPassword}");
                            }
                            else
                            {
                                Console.WriteLine($"No password found for {websiteName}.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Website or service name cannot be empty. Please try again.");
                        }
                        break;
                    case "3":
                        pendingAction = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please select a valid option from the menu.");
                        break;
                }
            }

        }
    }
}