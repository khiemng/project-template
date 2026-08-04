using System.Text.Json;
using IdentityAdmin.Domain.Outbox;
using IdentityAdmin.SharedKernel.Contexts;

namespace IdentityAdmin.Infrastructure.Services.Outbox
{
    public class EmailOutboxService : IEmailOutboxService
    {
        private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

        private readonly IIdentityAdminDbContext _dbContext;

        public EmailOutboxService(IIdentityAdminDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task EnqueueAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(to);
            ArgumentException.ThrowIfNullOrWhiteSpace(subject);
            ArgumentException.ThrowIfNullOrWhiteSpace(body);

            var payload = JsonSerializer.Serialize(
                new EmailOutboxMessage(to, subject, body),
                SerializerOptions);

            _dbContext.OutboxMessages.Add(new OutboxMessage
            {
                Type = EmailOutboxMessage.MessageType,
                Payload = payload,
                OccurredOnUtc = DateTime.UtcNow,
            });

            return Task.CompletedTask;
        }
    }
}