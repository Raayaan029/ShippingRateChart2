using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ShippingRatePortal.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BaseAppSettings.Utility.Enum;

namespace ShippingRatePortal.Data.DataSeeder
{
    public static class DatabaseSeeder
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationUserRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

            await context.Database.MigrateAsync();

            // Seed default roles
            await SeedDefaultRolesAsync(roleManager, context);

            // Seed default SuperAdmin user if no users exist
            await SeedDefaultSuperAdminAsync(userManager, configuration);

            // Call individual seeders
            //await RoleSeeder.SeedRolesAsync(roleManager);
            //await UserSeeder.SeedUsersAsync(userManager, roleManager);
            //await AccessListSeeder.SeedAccessListAsync(context);
            //await PermissionSeeder.SeedPermissionsAsync(context, roleManager);
        }

        private static async Task SeedDefaultRolesAsync(RoleManager<ApplicationUserRole> roleManager, AppDbContext dbContext)
        {
            var rolesList = new List<ApplicationUserRole>
            {
                new("SuperAdmin") { NormalizedName = "SUPERADMIN" },
                new("Vendor") { NormalizedName = "VENDOR" },
                new("GeneralUser") { NormalizedName = "GENERALUSER" }
            };

            foreach (var role in rolesList)
            {
                if (!await roleManager.RoleExistsAsync(role.Name))
                {
                    await roleManager.CreateAsync(role);
                }
            }

            // Optional cleanup and normalization
            dbContext.Roles.Where(x => x.Name == "Admin User").ExecuteDelete();
        }

        // Alternative version with configuration
        private static async Task SeedDefaultSuperAdminAsync(UserManager<ApplicationUser> userManager, IConfiguration configuration)
        {
            // Check if any users exist in the system
            var anyUserExists = await userManager.Users.AnyAsync();

            if (!anyUserExists)
            {
                // Get SuperAdmin configuration from appsettings (optional)
                var superAdminConfig = configuration.GetSection("DefaultSuperAdmin");
                var username = superAdminConfig["Username"] ?? "superadmin";
                var email = superAdminConfig["Email"] ?? "superadmin@shippingrateportal.com";
                var password = superAdminConfig["Password"] ?? "SuperAdmin@123";
                var phone = superAdminConfig["Phone"] ?? "+9779800000000";

                // Create default SuperAdmin user
                var superAdminUser = new ApplicationUser
                {
                    UserName = username,
                    Email = email,
                    EmailConfirmed = true,
                    UserType = EnumUserType.SuperAdmin,
                    PhoneNumber = phone,
                    PhoneNumberConfirmed = true
                };

                // Create the user with the password
                var result = await userManager.CreateAsync(superAdminUser, password);

                if (result.Succeeded)
                {
                    // Add SuperAdmin role to the user
                    await userManager.AddToRoleAsync(superAdminUser, "SuperAdmin");

                    Console.WriteLine("Default SuperAdmin user created successfully!");
                    Console.WriteLine($"Username: {username}");
                    Console.WriteLine($"Email: {email}");
                    Console.WriteLine("Please change the password after first login!");
                }
                else
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    Console.WriteLine($"Failed to create SuperAdmin user: {errors}");
                    throw new Exception($"Failed to create SuperAdmin user: {errors}");
                }
            }
            else
            {
                Console.WriteLine("Users already exist in the system. Skipping default SuperAdmin creation.");
            }
        }

        // Legacy method for backward compatibility
        public static void SeedDefaultData(AppDbContext dbContext)
        {
            var rolesList = new List<ApplicationUserRole>
            {
                new("SuperAdmin") { NormalizedName = "SUPERADMIN" },
                new("Vendor") { NormalizedName = "VENDOR" },
                new("GeneralUser") { NormalizedName = "GENERALUSER" }
            };

            foreach (var role in rolesList)
            {
                if (!dbContext.Roles.Any(x => x.Name == role.Name))
                {
                    dbContext.Roles.Add(role);
                    dbContext.SaveChanges();
                }
            }

            // Optional cleanup and normalization
            dbContext.Roles.Where(x => x.Name == "Admin User").ExecuteDelete();
        }
    }
}