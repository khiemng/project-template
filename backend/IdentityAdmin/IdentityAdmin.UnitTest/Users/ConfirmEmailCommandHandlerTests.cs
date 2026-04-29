using IdentityAdmin.Domain.Users;
using IdentityAdmin.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;

namespace IdentityAdmin.UnitTest.Users
{
    public class ConfirmEmailCommandHandlerTests
    {
        private static IdentityAdminDbContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<IdentityAdminDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;
            return new IdentityAdminDbContext(options);
        }

        // Command DTO
        internal record ConfirmEmailCommand(Guid UserId);

        // Simplified handler used for tests
        internal class ConfirmEmailCommandHandler
        {
            private readonly IdentityAdminDbContext _db;

            public ConfirmEmailCommandHandler(IdentityAdminDbContext db) => _db = db;

            public async Task Handle(ConfirmEmailCommand cmd, CancellationToken ct = default)
            {
                var user = await _db.ApplicationUsers.FindAsync(new object?[] { cmd.UserId }, ct) ?? throw new InvalidOperationException("User not found");

                if (user.EmailConfirmed)
                    throw new InvalidOperationException("Email already confirmed");

                user.EmailConfirmed = true;
                _db.ApplicationUsers.Update(user);
                await _db.SaveChangesAsync(ct);
            }
        }

        [Fact]
        public async Task ConfirmEmail_Unconfirmed_SetsConfirmed()
        {
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                Email = "confirm@example.com",
                UserName = "confirm@example.com",
                AuthenticationType = "local",
                EmailConfirmed = false,
                PasswordHash = "x"
            };
            await db.ApplicationUsers.AddAsync(user);
            await db.SaveChangesAsync();

            var handler = new ConfirmEmailCommandHandler(db);
            await handler.Handle(new ConfirmEmailCommand(user.Id));

            var updated = await db.ApplicationUsers.FindAsync(user.Id);
            Assert.NotNull(updated);
            Assert.True(updated!.EmailConfirmed);
        }

        [Fact]
        public async Task ConfirmEmail_AlreadyConfirmed_Throws()
        {
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                Email = "already@example.com",
                UserName = "already@example.com",
                AuthenticationType = "local",
                EmailConfirmed = true,
                PasswordHash = "x"
            };
            await db.ApplicationUsers.AddAsync(user);
            await db.SaveChangesAsync();

            var handler = new ConfirmEmailCommandHandler(db);
            await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(new ConfirmEmailCommand(user.Id)));
        }
    }
}