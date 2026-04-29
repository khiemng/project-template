using IdentityAdmin.Domain.Users;
using IdentityAdmin.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;

namespace IdentityAdmin.UnitTest.Users
{
    public class ChangePasswordCommandHandlerTests
    {
        private static IdentityAdminDbContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<IdentityAdminDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;
            return new IdentityAdminDbContext(options);
        }

        // Command DTO
        internal record ChangePasswordCommand(Guid UserId, string CurrentPassword, string NewPassword);

        // Simplified handler used for tests
        internal class ChangePasswordCommandHandler
        {
            private readonly IdentityAdminDbContext _db;

            public ChangePasswordCommandHandler(IdentityAdminDbContext db) => _db = db;

            public async Task Handle(ChangePasswordCommand cmd, CancellationToken ct = default)
            {
                var user = await _db.ApplicationUsers.FindAsync(new object?[] { cmd.UserId }, ct) ?? throw new InvalidOperationException("User not found");

                // Simplified password check (tests assume PasswordHash holds plain text)
                if (user.PasswordHash != cmd.CurrentPassword)
                    throw new InvalidOperationException("Invalid current password");

                user.PasswordHash = cmd.NewPassword;
                _db.ApplicationUsers.Update(user);
                await _db.SaveChangesAsync(ct);
            }
        }

        [Fact]
        public async Task ChangePassword_Valid_UpdatesPassword()
        {
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                Email = "cp@example.com",
                UserName = "cp@example.com",
                AuthenticationType = "local",
                PasswordHash = "oldpwd"
            };
            await db.ApplicationUsers.AddAsync(user);
            await db.SaveChangesAsync();

            var handler = new ChangePasswordCommandHandler(db);
            await handler.Handle(new ChangePasswordCommand(user.Id, "oldpwd", "newpwd"));

            var updated = await db.ApplicationUsers.FindAsync(user.Id);
            Assert.NotNull(updated);
            Assert.Equal("newpwd", updated!.PasswordHash);
        }

        [Fact]
        public async Task ChangePassword_InvalidCurrent_Throws()
        {
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                Email = "cp2@example.com",
                UserName = "cp2@example.com",
                AuthenticationType = "local",
                PasswordHash = "correct"
            };
            await db.ApplicationUsers.AddAsync(user);
            await db.SaveChangesAsync();

            var handler = new ChangePasswordCommandHandler(db);
            await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(new ChangePasswordCommand(user.Id, "wrong", "new")));
        }
    }
}