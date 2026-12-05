namespace SecurePasswordVault.Services
{
    /// <summary>
    /// The main menu class that it is repsonsible for displaying the menu and show the welcome message of the application.
    /// </summary>
    public class MainMenu
    {
        private readonly List<string> _menuOptions = new List<string>();
        private readonly string _welcomeMessage = string.Empty;

        // Constructor for the MainMenu class that accepts a list of menu options and a welcome message to be displayed to the user.
        public MainMenu(List<string> menuOptions, string welcomeMessage)
        {
            _menuOptions = menuOptions;
            _welcomeMessage = welcomeMessage;
        }

        public void ShowWelcomeMessage()
        {
            Console.WriteLine(_welcomeMessage);
            Console.WriteLine();
        }

        // Method that loops through the menu options of the application and displays them to the console for user interaction.
        public void Display()
        {
            foreach (var option in _menuOptions)
            {
                Console.WriteLine(option);
            }
        }
    }
}
