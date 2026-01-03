using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShippingRatePortal.Data.Entities;

namespace VehicleClaim.Data.Config
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            // Configure the one-to-one relationship between ApplicationUser and Vendor
            builder.HasOne(u => u.Vendor)
                   .WithOne(o => o.ApplicationUser) // now Owner has a navigation property back
                   .HasForeignKey<ApplicationUser>(u => u.vendorId) // FK is in ApplicationUser table
                   .OnDelete(DeleteBehavior.SetNull) // optional: keep user if Vendor deleted
                   .IsRequired(false); // vendorId can be null
        }
    }
}