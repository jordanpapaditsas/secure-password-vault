using SecurePasswordVault.Models;

namespace SecurePasswordVault.Services
{
    public class ConsoleMenu
    {
        private readonly List<string> _menuOptions = new List<string>();
        private readonly string _welcomeMessage = string.Empty;

        public ConsoleMenu(List<string> menuOptions, string welcomeMessage)
        {
            _menuOptions = menuOptions;
            _welcomeMessage = welcomeMessage;
        }
        public void ShowWelcomeMessage()
        {
            Console.WriteLine(_welcomeMessage);
            Console.WriteLine();
        }

        public void Display()
        {
            foreach (var option in _menuOptions)
            {
                Console.WriteLine(option);
            }
            Console.Write("> ");
        }
    }
}
