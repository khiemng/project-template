namespace IdentityAdmin.Infrastructure.Services.Outbox
{
    public sealed record EmailOutboxMessage(string To, string Subject, string Body)
    {
        public static string MessageType => typeof(EmailOutboxMessage).FullName!;
    }
}