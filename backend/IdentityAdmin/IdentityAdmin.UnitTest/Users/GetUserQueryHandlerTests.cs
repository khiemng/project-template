using IdentityAdmin.Domain.Users;
using IdentityAdmin.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;

namespace IdentityAdmin.UnitTest.Users
{
    public class GetUserQueryHandlerTests
    {
        private static IdentityAdminDbContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<IdentityAdminDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;
            return new IdentityAdminDbContext(options);
        }

        // Query DTO
        internal record GetUserByIdQuery(Guid Id);

        // Simplified handler used for tests
        internal class GetUserByIdQueryHandler
        {
            private readonly IdentityAdminDbContext _db;

            public GetUserByIdQueryHandler(IdentityAdminDbContext db) => _db = db;

            public async Task<ApplicationUser?> Handle(GetUserByIdQuery q, CancellationToken ct = default)
            {
                return await _db.ApplicationUsers.FindAsync(new object?[] { q.Id }, ct);
            }
        }

        [Fact]
        public async Task GetUserById_Existing_ReturnsUser()
        {
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                Email = "find@example.com",
                UserName = "find@example.com",
                AuthenticationType = "local",
                PasswordHash = "x"
            };
            await db.ApplicationUsers.AddAsync(user);
            await db.SaveChangesAsync();

            var handler = new GetUserByIdQueryHandler(db);
            var res = await handler.Handle(new GetUserByIdQuery(user.Id));

            Assert.NotNull(res);
            Assert.Equal("find@example.com", res.Email);
        }

        [Fact]
        public async Task GetUserById_NotFound_ReturnsNull()
        {
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            var handler = new GetUserByIdQueryHandler(db);
            var res = await handler.Handle(new GetUserByIdQuery(Guid.NewGuid()));

            Assert.Null(res);
        }
    }
}