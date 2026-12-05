namespace SecurePasswordVault.Models
{
    /// <summary>
    /// The password entry class that it is responsible for storing the website or the service name and the encrypted password to a file.
    /// </summary>
    public class PasswordEntry
    {
        /// <summary>
        /// Gets or sets the website or the service name for which the password is being stored.
        /// </summary>
        public string WebsiteName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the encrypted password for the website or the service name.
        /// </summary>
        public string EncryptedPassword { get; set; } = string.Empty;
    }
}
