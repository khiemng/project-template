using IdentityAdmin.Domain.Outbox;
using IdentityAdmin.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using OpenIddict.EntityFrameworkCore.Models;

namespace IdentityAdmin.SharedKernel.Contexts
{
    public interface IIdentityAdminDbContext
    {
        // Access Control
        DbSet<ApplicationUser> ApplicationUsers { get; set; }
        DbSet<ApplicationRole> ApplicationRoles { get; set; }
        //DbSet<ApplicationUserRole> ApplicationUserRoles { get; set; }
        DbSet<RbacGroup> RbacGroups { get; set; }
        DbSet<RbacApplication> RbacApplication { get; set; }
        DbSet<RbacPermission> RbacPermission { get; set; }
        DbSet<RbacRolePermission> RbacRolePermissions { get; set; }
        DbSet<OutboxMessage> OutboxMessages { get; set; }


        // Manage Client Applications
        DbSet<OpenIddictEntityFrameworkCoreApplication> OpenIddictApplications { get; set; }
        DbSet<OpenIddictEntityFrameworkCoreAuthorization> OpenIddictAuthorizations { get; set; }
        DbSet<OpenIddictEntityFrameworkCoreScope> OpenIddictScopes { get; set; }
        DbSet<OpenIddictEntityFrameworkCoreToken> OpenIddictTokens { get; set; }

        // Save Changes
        int SaveChanges();
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        DbSet<TEntity> Set<TEntity>() where TEntity : class;

        // Transaction Management
        IDbContextTransaction? CurrentTransaction { get; }
        Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);
        Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
    }
}
