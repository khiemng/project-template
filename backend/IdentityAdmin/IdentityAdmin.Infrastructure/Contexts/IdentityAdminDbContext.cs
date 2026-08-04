using IdentityAdmin.Domain.Outbox;
using IdentityAdmin.Domain.Users;
using IdentityAdmin.SharedKernel.Contexts;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using OpenIddict.EntityFrameworkCore.Models;
using System.Reflection.Emit;

namespace IdentityAdmin.Infrastructure.Contexts
{
    public class IdentityAdminDbContext : 
        IdentityDbContext<ApplicationUser, ApplicationRole, Guid>,
        IIdentityAdminDbContext,
        IDataProtectionKeyContext
    {
        private IDbContextTransaction? _currentTransaction;
        public IDbContextTransaction? CurrentTransaction => _currentTransaction;

        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<ApplicationRole> ApplicationRoles { get; set; }
        //public DbSet<ApplicationUserRole> ApplicationUserRoles { get; set; }
        public DbSet<RbacGroup> RbacGroups { get; set; }
        public DbSet<RbacApplication> RbacApplication { get; set; }
        public DbSet<RbacPermission> RbacPermission { get; set; }
        public DbSet<RbacRolePermission> RbacRolePermissions { get; set; }
        public DbSet<OutboxMessage> OutboxMessages { get; set; }
        public DbSet<DataProtectionKey> DataProtectionKeys { get; set; }
        public DbSet<OpenIddictEntityFrameworkCoreApplication> OpenIddictApplications { get; set; }
        public DbSet<OpenIddictEntityFrameworkCoreAuthorization> OpenIddictAuthorizations { get; set; }
        public DbSet<OpenIddictEntityFrameworkCoreScope> OpenIddictScopes { get; set; }
        public DbSet<OpenIddictEntityFrameworkCoreToken> OpenIddictTokens { get; set; }

        public IdentityAdminDbContext(DbContextOptions<IdentityAdminDbContext> options)
            : base(options) { }

        

        public async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_currentTransaction != null)
                return _currentTransaction;
            _currentTransaction = await Database.BeginTransactionAsync(cancellationToken);
            return _currentTransaction;
        }

        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_currentTransaction == null)
                return;
            await _currentTransaction.CommitAsync(cancellationToken);
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }

        public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_currentTransaction == null)
                return;
            await _currentTransaction.RollbackAsync(cancellationToken);
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            //// Ignore base type to avoid key configuration error
            //builder.Ignore<IdentityUserRole<Guid>>();

            //builder.Entity<ApplicationUserRole>(userRole =>
            //{
            //    userRole.HasKey(ur => new { ur.UserId, ur.RoleId });

            //    userRole.HasOne(ur => ur.User)
            //        .WithMany(u => u.ApplicationUserRoles)
            //        .HasForeignKey(ur => ur.UserId)
            //        .IsRequired();

            //    userRole.HasOne(ur => ur.Role)
            //        .WithMany(r => r.ApplicationUserRoles)
            //        .HasForeignKey(ur => ur.RoleId)
            //        .IsRequired();

            //    userRole.ToTable("AspNetUserRoles");
            //});



            builder.Entity<RbacRolePermission>(rp =>
            {
                rp.HasKey(x => new { x.ApplicationRoleId, x.RbacPermissionId });

                rp.HasOne(x => x.ApplicationRole)
                    .WithMany(r => r.RbacRolePermissions)
                    .HasForeignKey(x => x.ApplicationRoleId)
                    .IsRequired();

                rp.HasOne(x => x.RbacPermission)
                    .WithMany(p => p.RolePermissions)
                    .HasForeignKey(x => x.RbacPermissionId)
                    .IsRequired();
            });

            builder.Entity<RbacPermission>()
                .HasOne(p => p.RbacApplication)
                .WithMany(a => a.RbacPermissions)
                .HasForeignKey(p => p.RbacApplicationId)
                .IsRequired();

            builder.Entity<RbacApplication>()
                .HasOne(a => a.RbacGroup)
                .WithMany(g => g.RbacApplications)
                .HasForeignKey(a => a.RbacGroupId)
                .IsRequired();

            builder.Entity<OutboxMessage>(outbox =>
            {
                outbox.ToTable("OutboxMessages");
                outbox.HasKey(x => x.Id);
                outbox.Property(x => x.Type)
                    .HasMaxLength(256)
                    .IsRequired();
                outbox.Property(x => x.Payload)
                    .HasColumnType("nvarchar(max)")
                    .IsRequired();
                outbox.Property(x => x.Status)
                    .HasConversion<int>()
                    .IsRequired();
                outbox.Property(x => x.OccurredOnUtc)
                    .IsRequired();
                outbox.Property(x => x.LastError)
                    .HasMaxLength(4000);
                outbox.Property(x => x.RowVersion)
                    .IsRowVersion();

                outbox.HasIndex(x => new { x.Status, x.NextAttemptOnUtc, x.OccurredOnUtc });
                outbox.HasIndex(x => new { x.Status, x.LockedOnUtc });
            });
        }
    }
}
