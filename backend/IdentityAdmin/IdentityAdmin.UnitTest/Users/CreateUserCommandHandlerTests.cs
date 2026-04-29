using System;
using System.Threading;
using System.Threading.Tasks;
using IdentityAdmin.Domain.Users;
using IdentityAdmin.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace IdentityAdmin.UnitTest.Users
{
    public class CreateUserCommandHandlerTests
    {
        private static IdentityAdminDbContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<IdentityAdminDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;
            return new IdentityAdminDbContext(options);
        }

        // Command DTO
        internal record CreateUserCommand(string Email, string Password, string FirstName, string LastName, string AuthenticationType);

        // Simplified handler used for tests
        internal class CreateUserCommandHandler
        {
            private readonly IdentityAdminDbContext _db;

            public CreateUserCommandHandler(IdentityAdminDbContext db) => _db = db;

            public async Task<Guid> Handle(CreateUserCommand cmd, CancellationToken ct = default)
            {
                if (string.IsNullOrWhiteSpace(cmd.Email))
                    throw new ArgumentException("Email is required", nameof(cmd.Email));
                if (string.IsNullOrWhiteSpace(cmd.Password))
                    throw new ArgumentException("Password is required", nameof(cmd.Password));

                var exists = await _db.ApplicationUsers.AnyAsync(u => u.Email == cmd.Email, ct);
                if (exists)
                    throw new InvalidOperationException("Duplicate email");

                var user = new ApplicationUser
                {
                    Id = Guid.NewGuid(),
                    Email = cmd.Email,
                    UserName = cmd.Email,
                    FirstName = cmd.FirstName,
                    LastName = cmd.LastName,
                    EmailConfirmed = true,
                    AuthenticationType = cmd.AuthenticationType,
                    PasswordHash = cmd.Password // Simplified for tests; real code would hash
                };

                await _db.ApplicationUsers.AddAsync(user, ct);
                await _db.SaveChangesAsync(ct);

                return user.Id;
            }
        }

        [Fact]
        public async Task CreateUser_ValidData_UserCreated()
        {
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            var handler = new CreateUserCommandHandler(db);
            var cmd = new CreateUserCommand("test@example.com", "password123", "John", "Doe", "local");

            var newId = await handler.Handle(cmd);

            var created = await db.ApplicationUsers.FindAsync(newId);
            Assert.NotNull(created);
            Assert.Equal("test@example.com", created.Email);
            Assert.Equal("John", created.FirstName);
        }

        [Fact]
        public async Task CreateUser_DuplicateEmail_ThrowsInvalidOperationException()
        {
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            var existing = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                Email = "dup@example.com",
                UserName = "dup@example.com",
                AuthenticationType = "local",
                PasswordHash = "x"
            };
            await db.ApplicationUsers.AddAsync(existing);
            await db.SaveChangesAsync();

            var handler = new CreateUserCommandHandler(db);
            var cmd = new CreateUserCommand("dup@example.com", "pwd", "A", "B", "local");

            await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(cmd));
        }

        [Fact]
        public async Task CreateUser_MissingEmail_ThrowsArgumentException()
        {
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            var handler = new CreateUserCommandHandler(db);
            var cmd = new CreateUserCommand("", "pwd", "A", "B", "local");

            var ex = await Assert.ThrowsAsync<ArgumentException>(() => handler.Handle(cmd));
            Assert.Contains("Email", ex.ParamName);
        }
    }
}