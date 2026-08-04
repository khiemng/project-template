namespace IdentityAdmin.Infrastructure.Services.Outbox
{
    public interface IEmailOutboxService
    {
        Task EnqueueAsync(string to, string subject, string body, CancellationToken cancellationToken = default);
    }
}