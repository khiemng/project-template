using System;
using System.Threading;
using System.Threading.Tasks;
using IdentityAdmin.Domain.Users;
using IdentityAdmin.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace IdentityAdmin.UnitTest.Users
{
    public class UpdateUserCommandHandlerTests
    {
        private static IdentityAdminDbContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<IdentityAdminDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;
            return new IdentityAdminDbContext(options);
        }

        // Command DTO
        internal record UpdateUserCommand(Guid Id, string? FirstName, string? LastName);

        // Simplified handler used for tests
        internal class UpdateUserCommandHandler
        {
            private readonly IdentityAdminDbContext _db;

            public UpdateUserCommandHandler(IdentityAdminDbContext db) => _db = db;

            public async Task Handle(UpdateUserCommand cmd, CancellationToken ct = default)
            {
                var user = await _db.ApplicationUsers.FindAsync(new object?[] { cmd.Id }, ct) ?? throw new InvalidOperationException("User not found");

                if (cmd.FirstName != null) user.FirstName = cmd.FirstName;
                if (cmd.LastName != null) user.LastName = cmd.LastName;

                _db.ApplicationUsers.Update(user);
                await _db.SaveChangesAsync(ct);
            }
        }

        [Fact]
        public async Task UpdateUser_ValidData_UpdatesFields()
        {
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                Email = "u1@example.com",
                UserName = "u1@example.com",
                AuthenticationType = "local",
                FirstName = "Old",
                LastName = "Name",
                PasswordHash = "x"
            };
            await db.ApplicationUsers.AddAsync(user);
            await db.SaveChangesAsync();

            var handler = new UpdateUserCommandHandler(db);
            var cmd = new UpdateUserCommand(user.Id, "NewFirst", "NewLast");

            await handler.Handle(cmd);

            var updated = await db.ApplicationUsers.FindAsync(user.Id);
            Assert.NotNull(updated);
            Assert.Equal("NewFirst", updated.FirstName);
            Assert.Equal("NewLast", updated.LastName);
        }

        [Fact]
        public async Task UpdateUser_NonExistent_ThrowsInvalidOperationException()
        {
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            var handler = new UpdateUserCommandHandler(db);
            var cmd = new UpdateUserCommand(Guid.NewGuid(), "X", "Y");

            await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(cmd));
        }
    }
}