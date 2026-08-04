namespace IdentityAdmin.Infrastructure.Services.Outbox
{
    public class OutboxProcessingOptions
    {
        public int BatchSize { get; set; } = 20;
        public int MaxRetryCount { get; set; } = 5;
        public int PollIntervalSeconds { get; set; } = 15;
        public int LockTimeoutMinutes { get; set; } = 5;
    }
}