namespace IdentityAdmin.Domain.Outbox
{
    public class OutboxMessage : BaseEntity
    {
        public required string Type { get; set; }
        public required string Payload { get; set; }
        public OutboxMessageStatus Status { get; private set; } = OutboxMessageStatus.Pending;
        public DateTime OccurredOnUtc { get; set; } = DateTime.UtcNow;
        public DateTime? ProcessedOnUtc { get; private set; }
        public DateTime? LockedOnUtc { get; private set; }
        public DateTime? NextAttemptOnUtc { get; private set; }
        public int RetryCount { get; private set; }
        public string? LastError { get; private set; }
        public Guid? LockId { get; private set; }
        public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

        public void MarkProcessing(Guid lockId, DateTime lockedOnUtc)
        {
            Status = OutboxMessageStatus.Processing;
            LockId = lockId;
            LockedOnUtc = lockedOnUtc;
            LastError = null;
        }

        public void MarkProcessed(DateTime processedOnUtc)
        {
            Status = OutboxMessageStatus.Processed;
            ProcessedOnUtc = processedOnUtc;
            LockedOnUtc = null;
            NextAttemptOnUtc = null;
            LockId = null;
            LastError = null;
        }

        public void MarkFailed(string error, DateTime nextAttemptOnUtc, int maxRetryCount)
        {
            RetryCount++;
            LastError = error;
            LockId = null;
            LockedOnUtc = null;

            if (RetryCount >= maxRetryCount)
            {
                Status = OutboxMessageStatus.Failed;
                NextAttemptOnUtc = null;
                return;
            }

            Status = OutboxMessageStatus.Pending;
            NextAttemptOnUtc = nextAttemptOnUtc;
        }

        public void ResetStaleProcessing(DateTime nextAttemptOnUtc)
        {
            if (Status != OutboxMessageStatus.Processing)
            {
                return;
            }

            Status = OutboxMessageStatus.Pending;
            LockId = null;
            LockedOnUtc = null;
            NextAttemptOnUtc = nextAttemptOnUtc;
        }
    }
}