using System.Text.Json;
using FluentAssertions;
using IdentityAdmin.Domain.Outbox;
using IdentityAdmin.Infrastructure.Contexts;
using IdentityAdmin.Infrastructure.Services.Outbox;
using Microsoft.EntityFrameworkCore;

namespace IdentityAdmin.UnitTest.Infrastructure
{
    public class EmailOutboxServiceTests
    {
        private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

        [Fact]
        public async Task EnqueueAsync_ShouldAddPendingOutboxMessage()
        {
            await using var dbContext = CreateContext();
            var service = new EmailOutboxService(dbContext);

            await service.EnqueueAsync("user@example.com", "Welcome", "<p>Hello</p>");
            await dbContext.SaveChangesAsync();

            var message = await dbContext.OutboxMessages.SingleAsync();
            var payload = JsonSerializer.Deserialize<EmailOutboxMessage>(message.Payload, SerializerOptions);

            message.Status.Should().Be(OutboxMessageStatus.Pending);
            message.Type.Should().Be(EmailOutboxMessage.MessageType);
            payload.Should().NotBeNull();
            payload!.To.Should().Be("user@example.com");
            payload.Subject.Should().Be("Welcome");
        }

        private static IdentityAdminDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<IdentityAdminDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new IdentityAdminDbContext(options);
        }
    }
}