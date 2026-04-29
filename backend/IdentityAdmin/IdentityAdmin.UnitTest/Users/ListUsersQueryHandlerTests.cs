using IdentityAdmin.Domain.Users;
using IdentityAdmin.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;

namespace IdentityAdmin.UnitTest.Users
{
    public class ListUsersQueryHandlerTests
    {
        private static IdentityAdminDbContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<IdentityAdminDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;
            return new IdentityAdminDbContext(options);
        }

        // Query DTO
        internal record ListUsersQuery(string? Search, int Page, int PageSize);

        // Simplified handler used for tests
        internal class ListUsersQueryHandler
        {
            private readonly IdentityAdminDbContext _db;

            public ListUsersQueryHandler(IdentityAdminDbContext db) => _db = db;

            public async Task<ApplicationUser[]> Handle(ListUsersQuery q, CancellationToken ct = default)
            {
                var query = _db.ApplicationUsers.AsQueryable();
                if (!string.IsNullOrWhiteSpace(q.Search))
                {
                    var s = q.Search.ToLowerInvariant();
                    query = query.Where(u => (u.Email ?? "").ToLower().Contains(s) || (u.UserName ?? "").ToLower().Contains(s));
                }

                return await query
                    .OrderBy(u => u.Email)
                    .Skip(q.Page * q.PageSize)
                    .Take(q.PageSize)
                    .ToArrayAsync(ct);
            }
        }

        [Fact]
        public async Task ListUsers_NoSearch_ReturnsPaged()
        {
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            for (int i = 0; i < 10; i++)
            {
                await db.ApplicationUsers.AddAsync(new ApplicationUser
                {
                    Id = Guid.NewGuid(),
                    Email = $"user{i}@example.com",
                    UserName = $"user{i}@example.com",
                    AuthenticationType = "local",
                    PasswordHash = "x"
                });
            }
            await db.SaveChangesAsync();

            var handler = new ListUsersQueryHandler(db);
            var page0 = await handler.Handle(new ListUsersQuery(null, 0, 5));
            var page1 = await handler.Handle(new ListUsersQuery(null, 1, 5));

            Assert.Equal(5, page0.Length);
            Assert.Equal(5, page1.Length);
            Assert.NotEqual(page0.First().Email, page1.First().Email);
        }

        [Fact]
        public async Task ListUsers_WithSearch_FiltersResults()
        {
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            await db.ApplicationUsers.AddAsync(new ApplicationUser { Id = Guid.NewGuid(), Email = "alice@example.com", UserName = "alice", AuthenticationType = "local", PasswordHash = "x" });
            await db.ApplicationUsers.AddAsync(new ApplicationUser { Id = Guid.NewGuid(), Email = "bob@example.com", UserName = "bob", AuthenticationType = "local", PasswordHash = "x" });
            await db.SaveChangesAsync();

            var handler = new ListUsersQueryHandler(db);
            var res = await handler.Handle(new ListUsersQuery("alice", 0, 10));

            Assert.Single(res);
            Assert.Equal("alice@example.com", res[0].Email);
        }
    }
}