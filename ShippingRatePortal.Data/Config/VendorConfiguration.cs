using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShippingRatePortal.Data.Entities;
using System.Reflection.Emit;

namespace ShippingRatePortal.Data.Config
{
    public class OwnerConfiguration : IEntityTypeConfiguration<Vendor>
    {
        public void Configure(EntityTypeBuilder<Vendor> builder)
        {
            builder.HasMany(e => e.ShippingRates)
                .WithOne(er => er.Vendor)
                .HasForeignKey(er => er.VendorId)
                .OnDelete(DeleteBehavior.Restrict)
                 .IsRequired(false);
            

        }
    }
}