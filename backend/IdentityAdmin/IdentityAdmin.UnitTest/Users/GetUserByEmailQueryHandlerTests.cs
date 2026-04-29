using IdentityAdmin.Domain.Users;
using IdentityAdmin.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;

namespace IdentityAdmin.UnitTest.Users
{
    public class GetUserByEmailQueryHandlerTests
    {
        private static IdentityAdminDbContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<IdentityAdminDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;
            return new IdentityAdminDbContext(options);
        }

        // Query DTO
        internal record GetUserByEmailQuery(string Email);

        // Simplified handler used for tests
        internal class GetUserByEmailQueryHandler
        {
            private readonly IdentityAdminDbContext _db;

            public GetUserByEmailQueryHandler(IdentityAdminDbContext db) => _db = db;

            public async Task<ApplicationUser?> Handle(GetUserByEmailQuery q, CancellationToken ct = default)
            {
                return await _db.ApplicationUsers.FirstOrDefaultAsync(u => u.Email == q.Email, ct);
            }
        }

        [Fact]
        public async Task GetUserByEmail_Existing_ReturnsUser()
        {
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                Email = "email@example.com",
                UserName = "email@example.com",
                AuthenticationType = "local",
                PasswordHash = "x"
            };
            await db.ApplicationUsers.AddAsync(user);
            await db.SaveChangesAsync();

            var handler = new GetUserByEmailQueryHandler(db);
            var res = await handler.Handle(new GetUserByEmailQuery("email@example.com"));

            Assert.NotNull(res);
            Assert.Equal(user.Id, res.Id);
        }

        [Fact]
        public async Task GetUserByEmail_NotFound_ReturnsNull()
        {
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            var handler = new GetUserByEmailQueryHandler(db);
            var res = await handler.Handle(new GetUserByEmailQuery("missing@example.com"));

            Assert.Null(res);
        }
    }
}