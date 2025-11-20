using EmployeeLeave.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeLeave.Data.Data
{
    public static class DBInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider, IConfiguration configuration)
        {
            using var scope = serviceProvider.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<Role>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Employee>>();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            // Ensure DB is created (migrations should do this, but safe)
            await context.Database.EnsureCreatedAsync();

            // Roles
            var roles = new[] { "Admin", "HR", "RM", "Employee" };
            foreach (var r in roles)
            {
                if (!await roleManager.RoleExistsAsync(r))
                {
                    await roleManager.CreateAsync(new Role { Name = r });
                }
            }

            // Seed leave types if not exist
            if (!context.LeaveTypes.Any())
            {
                context.LeaveTypes.AddRange(new LeaveType { Name = "Casual" }, new LeaveType { Name = "Earned" });
                await context.SaveChangesAsync();
            }

            // Seed admin user from configuration
            var adminEmail = configuration["Seed:AdminEmail"];
            var adminPassword = configuration["Seed:AdminPassword"];

            if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
            {
                // skip if not configured
                return;
            }

            var admin = await userManager.FindByEmailAsync(adminEmail);
            if (admin == null)
            {
                var adminUser = new Employee
                {
                    UserName = "Admin",
                    Email = adminEmail,
                    FullName = "Admin",
                    EmailConfirmed = true,
                    RoleName = "Admin"
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
                else
                {
                    throw new Exception("Failed to create seed admin user: " + string.Join("; ", result.Errors.Select(e => e.Description)));
                }
            }
        }
    }
}
