using SecurePasswordVault.Services;

namespace SecurePasswordVault
{
    /// <summary>
    /// The main class that it is responsible for running the application.
    /// </summary>
    public class PasswordManager
    {
        public void Run()
        {
            var menu = new MainMenu([
                "Please choose your action below:",
                "1) Create new password",
                "2) Retrieve a password",
                "3) Quit the program"
                ],
                "Welcome to the Secure Password Vault. Here you can manage your passwords safely.");

            bool pendingAction = true;
            var helpers = new Helpers();
            var passwordActions = new PasswordActions(helpers);

            menu.ShowWelcomeMessage();

            while(pendingAction)
            {
                menu.Display();

                switch(Console.ReadLine()?.Trim())
                {
                    case "1":
                        passwordActions.CreatePassword();
                        break;
                    case "2":
                        Console.WriteLine("Please enter the Website or the service name that is associated with the password you want to retrieve:");
                        string? input = Console.ReadLine()?.Trim();

                        break;
                    case "3":
                        Console.WriteLine("Exiting the program. Goodbye!");
                        pendingAction = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please select a valid option from the menu.(e.g., 2)");
                        break;
                }
            }    
        }
    }
}
