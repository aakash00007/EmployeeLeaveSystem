using EmployeeLeave.Domain.Entities;
using EmployeeLeave.Identity.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeLeave.Data.Data
{
    public class AppDbContext : IdentityDbContext<Employee, Role, int>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Leave> Leaves { get; set; }
        public DbSet<LeaveType> LeaveTypes { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Employee>().ToTable("Employees");
            builder.Entity<Role>().ToTable("Roles");
            builder.Entity<IdentityUserRole<int>>().ToTable("UserRoles");
            builder.Entity<IdentityUserClaim<int>>().ToTable("UserClaims");
            builder.Entity<IdentityUserLogin<int>>().ToTable("UserLogins");
            builder.Entity<IdentityUserToken<int>>().ToTable("UserTokens");
            builder.Entity<IdentityRoleClaim<int>>().ToTable("RoleClaims");

            builder.Entity<Leave>(e =>
            {
                e.ToTable("Leaves");
                e.Property(p => p.Reason).HasMaxLength(1000);
            });

            builder.Entity<LeaveType>(e =>
            {
                e.ToTable("LeaveTypes");
                e.Property(p => p.Name).HasMaxLength(100);
            });

            builder.Entity<RefreshToken>(e =>
            {
                e.ToTable("RefreshTokens");
                e.Property(p => p.Token).HasMaxLength(500);
            });

            builder.Entity<PasswordResetToken>(e =>
            {
                e.ToTable("PasswordResetTokens");
                e.Property(p => p.Token).HasMaxLength(500);
            });
        }
    }
}
