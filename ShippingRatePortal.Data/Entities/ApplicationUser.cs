using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShippingRatePortal.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using static BaseAppSettings.Utility.Enum;

namespace ShippingRatePortal.Data.Entities
{
    public class ApplicationUserRole : IdentityRole
    {
        public ApplicationUserRole() : base()
        {
            ConcurrencyStamp = Guid.NewGuid().ToString();
        }

        public ApplicationUserRole(string roleName) : base(roleName)
        {
            ConcurrencyStamp = Guid.NewGuid().ToString();
        }

        public virtual ICollection<IdentityRoleClaim<string>> AspNetRoleClaims { get; set; } = new List<IdentityRoleClaim<string>>();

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

    public class ApplicationUser : IdentityUser
    {
        public EnumUserType UserType { get; set; }
        public int? vendorId { get; set; }
        public Vendor? Vendor { get; set; }
    }
}