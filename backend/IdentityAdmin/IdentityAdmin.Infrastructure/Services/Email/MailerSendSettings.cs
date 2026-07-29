namespace IdentityAdmin.Infrastructure.Services.Email
{
    public class MailerSendSettings
    {
        public bool Enabled { get; set; } = true;
        public required string ApiKey { get; set; }
        public required string FromEmail { get; set; }
        public required string FromName { get; set; }
    }
}
