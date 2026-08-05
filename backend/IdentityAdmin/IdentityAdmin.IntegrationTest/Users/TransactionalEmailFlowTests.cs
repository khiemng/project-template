using System.Text.Json;
using FluentAssertions;
using IdentityAdmin.Domain.Outbox;
using IdentityAdmin.Domain.Users;
using IdentityAdmin.Features.Users.Commands.AddUser;
using IdentityAdmin.IntegrationTest.Common;
using IdentityAdmin.Infrastructure.Contexts;
using IdentityAdmin.Infrastructure.Services.Email;
using IdentityAdmin.Infrastructure.Services.Outbox;
using IdentityAdmin.SharedKernel.Constants;
using IdentityAdmin.SharedKernel.Contexts;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

namespace IdentityAdmin.IntegrationTest.Users
{
    public class TransactionalEmailFlowTests
    {
        private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

        [Fact]
        public async Task CreateUser_ShouldPersistUserAndQueueEmailInOutbox()
        {
            await using var harness = await IntegrationTestHarness.CreateAsync();
            using var scope = harness.Services.CreateScope();

            var handler = scope.ServiceProvider.GetRequiredService<AddUserHandler>();
            var result = await handler.Handle(new AddUserCommand
            {
                UserName = "integration@example.com",
                Email = "integration@example.com",
                FirstName = "Integration",
                LastName = "User",
                AuthenticationType = "Local",
                RoleIds = []
            }, CancellationToken.None);

            result.Success.Should().BeTrue();

            var db = scope.ServiceProvider.GetRequiredService<IdentityAdminDbContext>();
            var user = await db.ApplicationUsers.SingleAsync(item => item.Email == "integration@example.com");
            user.UserName.Should().Be("integration@example.com");

            var outboxMessage = await db.OutboxMessages.SingleAsync();
            outboxMessage.Status.Should().Be(OutboxMessageStatus.Pending);

            var payload = JsonSerializer.Deserialize<EmailOutboxMessage>(outboxMessage.Payload, SerializerOptions);
            payload.Should().NotBeNull();
            payload!.To.Should().Be("integration@example.com");
            payload.Subject.Should().Be(EmailTemplates.Subjects.SetPassword);
            payload.Body.Should().Contain("https://identity.example.com/Auth/ResetPassword");
        }

        [Fact]
        public async Task ProcessPendingEmail_ShouldSendMessageAndMarkOutboxProcessed()
        {
            await using var harness = await IntegrationTestHarness.CreateAsync();
            using var scope = harness.Services.CreateScope();

            var db = scope.ServiceProvider.GetRequiredService<IdentityAdminDbContext>();
            var outboxWriter = scope.ServiceProvider.GetRequiredService<IEmailOutboxService>();
            await outboxWriter.EnqueueAsync("process@example.com", "Subject", "Body");
            await db.SaveChangesAsync();

            var processor = scope.ServiceProvider.GetRequiredService<IOutboxProcessor>();
            var processedCount = await processor.ProcessPendingAsync();

            processedCount.Should().Be(1);

            var message = await db.OutboxMessages.SingleAsync();
            message.Status.Should().Be(OutboxMessageStatus.Processed);
            message.ProcessedOnUtc.Should().NotBeNull();

            harness.EmailService.SentMessages.Should().ContainSingle(sent =>
                sent.To == "process@example.com"
                && sent.Subject == "Subject"
                && sent.Body == "Body");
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
    }
}