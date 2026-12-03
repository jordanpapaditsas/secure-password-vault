namespace SecurePasswordVault.Models
{
    public class PasswordEntry
    {
        public PasswordEntry() 
        {
            this.WebsiteName = string.Empty;
            this.EncryptedPassword = string.Empty;
        }

        public string WebsiteName { get; set; } 
        public string EncryptedPassword { get; set; } 
    }
}
