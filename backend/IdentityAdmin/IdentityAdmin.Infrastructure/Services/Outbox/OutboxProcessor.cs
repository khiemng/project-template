using System.Text.Json;
using IdentityAdmin.Domain.Outbox;
using IdentityAdmin.Infrastructure.Services.Email;
using IdentityAdmin.SharedKernel.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace IdentityAdmin.Infrastructure.Services.Outbox
{
    public class OutboxProcessor : IOutboxProcessor
    {
        private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

        private readonly IIdentityAdminDbContext _dbContext;
        private readonly IEmailService _emailService;
        private readonly IOptions<OutboxProcessingOptions> _options;
        private readonly ILogger<OutboxProcessor> _logger;

        public OutboxProcessor(
            IIdentityAdminDbContext dbContext,
            IEmailService emailService,
            IOptions<OutboxProcessingOptions> options,
            ILogger<OutboxProcessor> logger)
        {
            _dbContext = dbContext;
            _emailService = emailService;
            _options = options;
            _logger = logger;
        }

        public async Task<int> ProcessPendingAsync(CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            var options = _options.Value;
            var lockId = Guid.NewGuid();
            var staleThreshold = now.AddMinutes(-options.LockTimeoutMinutes);

            var messages = await _dbContext.OutboxMessages
                .Where(x =>
                    (x.Status == OutboxMessageStatus.Pending && (x.NextAttemptOnUtc == null || x.NextAttemptOnUtc <= now))
                    || (x.Status == OutboxMessageStatus.Processing && x.LockedOnUtc != null && x.LockedOnUtc <= staleThreshold))
                .OrderBy(x => x.OccurredOnUtc)
                .Take(options.BatchSize)
                .ToListAsync(cancellationToken);

            if (messages.Count == 0)
            {
                return 0;
            }

            foreach (var message in messages)
            {
                if (message.Status == OutboxMessageStatus.Processing)
                {
                    message.ResetStaleProcessing(now);
                }

                message.MarkProcessing(lockId, now);
            }

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogWarning(ex, "Outbox claim conflict detected. Another worker likely claimed the same messages.");
                return 0;
            }

            foreach (var message in messages)
            {
                try
                {
                    await DispatchAsync(message, cancellationToken);
                    message.MarkProcessed(DateTime.UtcNow);

                    _logger.LogInformation(
                        "Processed outbox message. OutboxMessageId: {OutboxMessageId}, Type: {Type}",
                        message.Id,
                        message.Type);
                }
                catch (Exception ex)
                {
                    var delay = GetRetryDelay(message.RetryCount + 1);
                    var error = ex.Message.Length > 4000
                        ? ex.Message[..4000]
                        : ex.Message;

                    message.MarkFailed(error, DateTime.UtcNow.Add(delay), options.MaxRetryCount);

                    _logger.LogError(
                        ex,
                        "Failed to process outbox message. OutboxMessageId: {OutboxMessageId}, Type: {Type}, RetryCount: {RetryCount}",
                        message.Id,
                        message.Type,
                        message.RetryCount);
                }

                await _dbContext.SaveChangesAsync(cancellationToken);
            }

            return messages.Count;
        }

        private async Task DispatchAsync(OutboxMessage message, CancellationToken cancellationToken)
        {
            if (!string.Equals(message.Type, EmailOutboxMessage.MessageType, StringComparison.Ordinal))
            {
                throw new InvalidOperationException($"Unsupported outbox message type '{message.Type}'.");
            }

            var payload = JsonSerializer.Deserialize<EmailOutboxMessage>(message.Payload, SerializerOptions)
                ?? throw new InvalidOperationException($"Outbox message '{message.Id}' payload could not be deserialized.");

            cancellationToken.ThrowIfCancellationRequested();
            await _emailService.SendEmailAsync(payload.To, payload.Subject, payload.Body);
        }

        private static TimeSpan GetRetryDelay(int attempt)
        {
            var boundedAttempt = Math.Min(attempt, 5);
            return TimeSpan.FromSeconds(30 * Math.Pow(2, boundedAttempt - 1));
        }
    }
}