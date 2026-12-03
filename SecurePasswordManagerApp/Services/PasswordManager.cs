using SecurePasswordVault.Utils;

namespace SecurePasswordVault.Services
{
    public class PasswordManager
    {   
        public void Run() 
        {
            var menu = new ConsoleMenu(
                ["Please choose your action below:", "1) Create new password", "2) Retrieve a password", "3) Quit the program"], 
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
                        //TODO Create password (manually && automatic generation)
                        vaultService.CreatePassword();

                        break;
                    case "2":
                        //TODO Retrieve password method 
                        // = vaultService.RetrievePassword();
                        break;
                    case "3":
                        pendingAction = false;
                        break;

                    default:
                        //TODO Invalid choice from user input. ** Display user friendly error message and prompt loop for input again.
                        break;
                }
            }

        }
    }
}