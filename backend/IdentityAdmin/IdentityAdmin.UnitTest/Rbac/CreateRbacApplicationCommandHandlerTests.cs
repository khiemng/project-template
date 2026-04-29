using System;
using System.Threading;
using System.Threading.Tasks;
using IdentityAdmin.Domain.Users;
using IdentityAdmin.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace IdentityAdmin.UnitTest.Rbac
{
    public class CreateRbacApplicationCommandHandlerTests
    {
        private static IdentityAdminDbContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<IdentityAdminDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;
            return new IdentityAdminDbContext(options);
        }

        // Lightweight external service used by handler to demonstrate mocking/exception propagation
        public interface IAuditService
        {
            Task RecordAsync(string message, CancellationToken cancellationToken = default);
        }

        // Command DTO
        internal record CreateRbacApplicationCommand(string Code, string Name, string? Description, Guid GroupId);

        // Handler under test (small business logic examples)
        internal class CreateRbacApplicationCommandHandler
        {
            private readonly IdentityAdminDbContext _db;
            private readonly IAuditService? _audit;

            public CreateRbacApplicationCommandHandler(IdentityAdminDbContext db, IAuditService? audit = null)
            {
                _db = db;
                _audit = audit;
            }

            public async Task<Guid> Handle(CreateRbacApplicationCommand cmd, CancellationToken ct = default)
            {
                if (string.IsNullOrWhiteSpace(cmd.Code))
                    throw new ArgumentException("Code is required", nameof(cmd.Code));
                if (string.IsNullOrWhiteSpace(cmd.Name))
                    throw new ArgumentException("Name is required", nameof(cmd.Name));

                // Business rule: Code must be unique within the group
                var exists = await _db.RbacApplication.AnyAsync(a =>
                    a.Code == cmd.Code && a.RbacGroupId == cmd.GroupId, ct);
                if (exists)
                    throw new InvalidOperationException("Duplicate application code in group");

                // In each place where a new RbacApplication is created, set the required RbacGroup property.
                // Example: In CreateRbacApplication_ValidData_ApplicationCreated and CreateRbacApplication_DuplicateCode_ThrowsInvalidOperationException

                var entity = new RbacApplication
                {
                    Id = Guid.NewGuid(),
                    Code = cmd.Code,
                    Name = cmd.Name,
                    Description = cmd.Description,
                    RbacGroupId = cmd.GroupId,
                    RbacGroup = await _db.RbacGroups.FindAsync(cmd.GroupId) ?? throw new InvalidOperationException("Group not found")
                };

                await _db.RbacApplication.AddAsync(entity, ct);
                await _db.SaveChangesAsync(ct);

                if (_audit != null)
                    await _audit.RecordAsync($"Created RbacApplication {entity.Id}", ct);

                return entity.Id;
            }
        }

        [Fact]
        public async Task CreateRbacApplication_ValidData_ApplicationCreated()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            var group = new RbacGroup { Id = Guid.NewGuid(), Name = "Group1", Code = "G1" };
            await db.RbacGroups.AddAsync(group);
            await db.SaveChangesAsync();

            var handler = new CreateRbacApplicationCommandHandler(db);

            var cmd = new CreateRbacApplicationCommand("APP_CODE", "App Name", "Desc", group.Id);

            // Act
            var newId = await handler.Handle(cmd);

            // Assert
            var created = await db.RbacApplication.FindAsync(newId);
            Assert.NotNull(created);
            Assert.Equal("APP_CODE", created.Code);
            Assert.Equal("App Name", created.Name);
            Assert.Equal(group.Id, created.RbacGroupId);
        }

        [Fact]
        public async Task CreateRbacApplication_DuplicateCode_ThrowsInvalidOperationException()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            var group = new RbacGroup { Id = Guid.NewGuid(), Name = "Group1", Code = "G1" };
            await db.RbacGroups.AddAsync(group);

            var existing = new RbacApplication
            {
                Id = Guid.NewGuid(),
                Code = "DUP",
                Name = "Existing",
                RbacGroupId = group.Id,
                RbacGroup = group
            };
            await db.RbacApplication.AddAsync(existing);
            await db.SaveChangesAsync();

            var handler = new CreateRbacApplicationCommandHandler(db);
            var cmd = new CreateRbacApplicationCommand("DUP", "New", null, group.Id);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(cmd));
        }

        [Fact]
        public async Task CreateRbacApplication_MissingName_ThrowsArgumentException()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            var handler = new CreateRbacApplicationCommandHandler(db);
            var cmd = new CreateRbacApplicationCommand("CODE", "", "Desc", Guid.NewGuid());

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ArgumentException>(() => handler.Handle(cmd));
            Assert.Contains("Name", ex.ParamName);
        }

        [Fact]
        public async Task CreateRbacApplication_AuditThrows_ExceptionPropagates()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            await using var db = CreateContext(dbName);

            var group = new RbacGroup { Id = Guid.NewGuid(), Name = "Group1", Code = "G1" };
            await db.RbacGroups.AddAsync(group);
            await db.SaveChangesAsync();

            var auditMock = new Mock<IAuditService>();
            auditMock
                .Setup(a => a.RecordAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Audit failed"));

            var handler = new CreateRbacApplicationCommandHandler(db, auditMock.Object);
            var cmd = new CreateRbacApplicationCommand("NEW", "Name", null, group.Id);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(cmd));

            // Ensure the entity was still persisted before the audit failure (shows order of operations)
            var persisted = await db.RbacApplication.FirstOrDefaultAsync(a => a.Code == "NEW");
            Assert.NotNull(persisted);
        }
    }
}