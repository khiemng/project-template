using IdentityAdmin.Infrastructure.Contexts;
using IdentityAdmin.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace IdentityAdmin.UnitTest.Rbac
{
    public class GetRbacApplicationQueryHandlerTests
    {
        private static IdentityAdminDbContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<IdentityAdminDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;
            return new IdentityAdminDbContext(options);
        }

        // Query DTO
        internal record GetRbacApplicationByIdQuery(Guid Id);

        // Handler under test
        internal class GetRbacApplicationByIdQueryHandler
        {
            private readonly IdentityAdminDbContext _db;

            public GetRbacApplicationByIdQueryHandler(IdentityAdminDbContext db) => _db = db;

            public async Task<RbacApplication?> Handle(GetRbacApplicationByIdQuery q)
            {
                return await _db.RbacApplication
                    .Include(a => a.RbacPermissions)
                    .FirstOrDefaultAsync(a => a.Id == q.Id);
            }
        }

        [Fact]
        public async Task GetRbacApplicationById_ExistingId_ReturnsApplication()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            var app = new RbacApplication
            {
                Id = Guid.NewGuid(),
                Code = "C1",
                Name = "Name1",
                RbacGroupId = Guid.NewGuid(),
                RbacGroup = new RbacGroup
                {
                    Id = Guid.NewGuid(),
                    Name = "Group1",
                    Code = "G1" // Fix: Set required 'Code' property
                },
                RbacPermissions = new List<RbacPermission>() // Optionally initialize to avoid null
            };
            await db.RbacApplication.AddAsync(app);
            await db.SaveChangesAsync();

            var handler = new GetRbacApplicationByIdQueryHandler(db);
            var query = new GetRbacApplicationByIdQuery(app.Id);

            // Act
            var result = await handler.Handle(query);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("C1", result.Code);
            Assert.Equal("Name1", result.Name);
        }

        [Fact]
        public async Task GetRbacApplicationById_NotFound_ReturnsNull()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            var handler = new GetRbacApplicationByIdQueryHandler(db);
            var query = new GetRbacApplicationByIdQuery(Guid.NewGuid());

            // Act
            var result = await handler.Handle(query);

            // Assert
            Assert.Null(result);
        }
    }
}