using System;
using System.Threading;
using System.Threading.Tasks;
using IdentityAdmin.Domain.Users;
using IdentityAdmin.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace IdentityAdmin.UnitTest.Users
{
    public class DeleteUserCommandHandlerTests
    {
        private static IdentityAdminDbContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<IdentityAdminDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;
            return new IdentityAdminDbContext(options);
        }

        // Command DTO
        internal record DeleteUserCommand(Guid Id);

        // Simplified handler used for tests
        internal class DeleteUserCommandHandler
        {
            private readonly IdentityAdminDbContext _db;

            public DeleteUserCommandHandler(IdentityAdminDbContext db) => _db = db;

            public async Task Handle(DeleteUserCommand cmd, CancellationToken ct = default)
            {
                var user = await _db.ApplicationUsers.FindAsync(new object?[] { cmd.Id }, ct) ?? throw new InvalidOperationException("User not found");
                _db.ApplicationUsers.Remove(user);
                await _db.SaveChangesAsync(ct);
            }
        }

        [Fact]
        public async Task DeleteUser_Existing_RemovesUser()
        {
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                Email = "del@example.com",
                UserName = "del@example.com",
                AuthenticationType = "local",
                PasswordHash = "x"
            };
            await db.ApplicationUsers.AddAsync(user);
            await db.SaveChangesAsync();

            var handler = new DeleteUserCommandHandler(db);
            var cmd = new DeleteUserCommand(user.Id);

            await handler.Handle(cmd);

            var deleted = await db.ApplicationUsers.FindAsync(user.Id);
            Assert.Null(deleted);
        }

        [Fact]
        public async Task DeleteUser_NotFound_ThrowsInvalidOperationException()
        {
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            var handler = new DeleteUserCommandHandler(db);
            var cmd = new DeleteUserCommand(Guid.NewGuid());

            await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(cmd));
        }
    }
}