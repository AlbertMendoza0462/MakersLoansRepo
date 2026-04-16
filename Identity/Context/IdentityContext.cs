using Application.Interfaces;
using Domain.Constants.EntityStatusCodes;
using Identity.Common;
using Identity.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;

namespace Identity.Context
{
    public class IdentityContext : IdentityDbContext<ApplicationUser>
    {
        public readonly IDateTimeService _dateTime;
        private readonly ICurrentUserService _currentUser;
        public IdentityContext(DbContextOptions<IdentityContext> options, IDateTimeService dateTime, ICurrentUserService currentUser) : base(options)
        {
            _dateTime = dateTime;
            _currentUser = currentUser;
        }

        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var user = _currentUser.Id;

            foreach (var entry in ChangeTracker.Entries<IAuditableBaseEntity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedAt = _dateTime.NowUtc;
                        entry.Entity.CreatedBy = user;
                        entry.Entity.Status = LoanPetitionStatusCodes.Active;
                        break;
                    case EntityState.Modified:
                        entry.Entity.LastModifiedAt = _dateTime.NowUtc;
                        entry.Entity.LastModifiedBy = user;
                        break;
                }
            }
            return base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<RolePermission>()
            .HasKey(rp => new { rp.RoleId, rp.PermissionId });

            builder.Entity<RolePermission>()
                .HasOne(rp => rp.Role)
                .WithMany()
                .HasForeignKey(rp => rp.RoleId);

            builder.Entity<RolePermission>()
                .HasOne(rp => rp.Permission)
                .WithMany(p => p.RolePermissions)
                .HasForeignKey(rp => rp.PermissionId);
        }
    }
}
