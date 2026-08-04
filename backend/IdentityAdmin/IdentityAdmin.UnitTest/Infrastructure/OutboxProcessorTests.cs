using System.Text.Json;
using FluentAssertions;
using IdentityAdmin.Domain.Outbox;
using IdentityAdmin.Infrastructure.Contexts;
using IdentityAdmin.Infrastructure.Services.Email;
using IdentityAdmin.Infrastructure.Services.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace IdentityAdmin.UnitTest.Infrastructure
{
    public class OutboxProcessorTests
    {
        [Fact]
        public async Task ProcessPendingAsync_ShouldSendEmailAndMarkMessageProcessed()
        {
            await using var dbContext = CreateContext();
            dbContext.OutboxMessages.Add(CreateEmailOutboxMessage());
            await dbContext.SaveChangesAsync();

            var emailService = new RecordingEmailService();
            var processor = CreateProcessor(dbContext, emailService);

            var processedCount = await processor.ProcessPendingAsync();

            var message = await dbContext.OutboxMessages.SingleAsync();
            processedCount.Should().Be(1);
            emailService.SentMessages.Should().ContainSingle();
            message.Status.Should().Be(OutboxMessageStatus.Processed);
            message.ProcessedOnUtc.Should().NotBeNull();
            message.LockId.Should().BeNull();
        }

        [Fact]
        public async Task ProcessPendingAsync_WhenEmailSendFails_ShouldScheduleRetry()
        {
            await using var dbContext = CreateContext();
            dbContext.OutboxMessages.Add(CreateEmailOutboxMessage());
            await dbContext.SaveChangesAsync();

            var emailService = new ThrowingEmailService();
            var processor = CreateProcessor(dbContext, emailService);

            var processedCount = await processor.ProcessPendingAsync();

            var message = await dbContext.OutboxMessages.SingleAsync();
            processedCount.Should().Be(1);
            message.Status.Should().Be(OutboxMessageStatus.Pending);
            message.RetryCount.Should().Be(1);
            message.NextAttemptOnUtc.Should().NotBeNull();
            message.LastError.Should().NotBeNullOrWhiteSpace();
            message.LockId.Should().BeNull();
        }

        private static OutboxProcessor CreateProcessor(IdentityAdminDbContext dbContext, IEmailService emailService)
        {
            return new OutboxProcessor(
                dbContext,
                emailService,
                Options.Create(new OutboxProcessingOptions
                {
                    BatchSize = 10,
                    MaxRetryCount = 3,
                    PollIntervalSeconds = 1,
                    LockTimeoutMinutes = 1,
                }),
                NullLogger<OutboxProcessor>.Instance);
        }

        private static IdentityAdminDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<IdentityAdminDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new IdentityAdminDbContext(options);
        }

        private static OutboxMessage CreateEmailOutboxMessage()
        {
            return new OutboxMessage
            {
                Type = EmailOutboxMessage.MessageType,
                Payload = JsonSerializer.Serialize(new EmailOutboxMessage("user@example.com", "Subject", "Body")),
                OccurredOnUtc = DateTime.UtcNow,
            };
        }

        private sealed class RecordingEmailService : IEmailService
        {
            public List<(string To, string Subject, string Body)> SentMessages { get; } = new();

            public Task SendEmailAsync(string to, string subject, string body)
            {
                SentMessages.Add((to, subject, body));
                return Task.CompletedTask;
            }
        }

        private sealed class ThrowingEmailService : IEmailService
        {
            public Task SendEmailAsync(string to, string subject, string body)
            {
                throw new HttpRequestException("Transient failure.");
            }
        }
    }
}