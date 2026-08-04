namespace IdentityAdmin.Infrastructure.Services.Outbox
{
    public interface IOutboxProcessor
    {
        Task<int> ProcessPendingAsync(CancellationToken cancellationToken = default);
    }
}