using System;
using System.Collections.Generic;
using ShippingRatePortal.Data.Entities;
//using VehicleClaim.Data.Entities.Configurations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BaseAppSettings.Utility;
//using ECommerce.Data.Config;
using ShippingRatePortal.Data.Repository;
//using ECommerce.Data.Entities.AccessSettings;
using BaseAppSettings;
using System.Diagnostics.Metrics;
using System.Drawing.Drawing2D;
using System.Net;
using System.Numerics;
using System.Reflection.Metadata;

namespace ShippingRatePortal.Data.Entities;

public partial class AppDbContext : IdentityDbContext<ApplicationUser, ApplicationUserRole, string>
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ConfigurationSetting> ConfigurationSettings { get; set; }
    public virtual DbSet<AspNetUserOTP> AspNetUserOTPs { get; set; }
    public virtual DbSet<EmailLog> EmailLogs { get; set; }
    public virtual DbSet<Vendor> Vendors { get; set; }
    public DbSet<ShippingRate> ShippingRates { get; set; }
    public DbSet<CityMapping> CityMappings { get; set; }
    public DbSet<RawCityMapping> RawCityMappings { get; set; }
    public DbSet<RawShippingRate> RawShippingRates { get; set; }
    public DbSet<RawExcelImport> RawExcelImports { get; set; }



    //public virtual DbSet<AccessList> AccessLists { get; set; }
    //public virtual DbSet<UserPermissionList> UserPermissionLists { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("name=DefaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        modelBuilder.Entity<AspNetUserOTP>(entity =>
        {
            entity.ToTable("AspNetUserOTP");
        });

        modelBuilder.Entity<ApplicationUser>(e => e.HasKey(x => x.Id));
        modelBuilder.Entity<IdentityUserRole<string>>(e => e.HasKey(r => new { r.UserId, r.RoleId }));
        modelBuilder.Entity<IdentityUserLogin<string>>(e => e.HasKey(l => new { l.LoginProvider, l.ProviderKey, l.UserId }));
        modelBuilder.Entity<IdentityUserToken<string>>(e => e.HasKey(t => new { t.UserId, t.LoginProvider, t.Name }));

        ;


        modelBuilder.Entity<ConfigurationSetting>(entity =>
        {
            entity.ToTable("ConfigurationSetting");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Value).HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(100);
            entity.Property(e => e.CreatedBy).HasMaxLength(50);
            entity.Property(x => x.CanBeEdited).HasDefaultValueSql("((1))");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedDate).HasColumnType("datetime");
            entity.Property(e => e.ModifiedBy).HasMaxLength(50);
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
        });
        // Apply soft delete filter to Vendor entity
        modelBuilder.Entity<Vendor>().HasQueryFilter(v => !v.IsDeleted);
        modelBuilder.Entity<ShippingRate>().HasQueryFilter(v => !v.IsDeleted);
        modelBuilder.Entity<CityMapping>().HasQueryFilter(v => !v.IsDeleted);

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}