using BaseAppSettings;
using Microsoft.EntityFrameworkCore;
using ShippingRatePortal.Application.Services;
using ShippingRatePortal.Application.Services.ConfigurationService;
using ShippingRatePortal.Data.Entities;

namespace ShippingRatePortal.Application.Startup
{
    public static class DBStartupExtension
    {
        public static void AutoMigrateDBContext(this WebApplicationBuilder builder)
        {
            BaseAppSettings.Startup.AppStartup(builder.Services);
            using (var scope = builder.Services.BuildServiceProvider().CreateScope())
            {
                var _logger = scope.ServiceProvider.GetRequiredService<ILogger<string>>();

                try
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                    // Ensure database is created and apply migrations
                    _logger.LogInformation("Ensuring database exists and applying migrations...");

                    // This will create the database if it doesn't exist and apply all migrations
                    dbContext.Database.Migrate();
                    _logger.LogInformation("Database migration completed successfully.");

                    // Check if database was just created
                    if (WasDatabaseJustCreated(dbContext))
                    {
                        _logger.LogInformation("New database detected. Seeding initial data...");
                    }

                    // Seed default data
                    _logger.LogInformation("Seeding default data...");
                    ConfigurationSetting.SeedDefault(dbContext);

                    // Seed application-specific default data
                    SeedApplicationDefaultData(dbContext, _logger);

                    // Initialize configuration service
                    _logger.LogInformation("Initializing configuration service...");
                    ConfigurationServiceProvider.Instance.initializeConfiguration(dbContext).GetAwaiter().GetResult();

                    _logger.LogInformation("Database startup completed successfully.");
                }
                catch (Exception ex)
                {
                    _logger.LogError("Error during database startup: " + ex.DetailErrorLog(), ex);
                    throw;
                }
            }
        }

        private static bool WasDatabaseJustCreated(DbContext context)
        {
            // Simple check - if there are no migrations applied yet, it's likely a new database
            return !context.Database.GetAppliedMigrations().Any();
        }

        private static void SeedApplicationDefaultData(AppDbContext context, ILogger<string> logger)
        {
            try
            {
                // Add your application-specific default data here
                // For example, ensure default roles, admin user, etc.

                // Check if any data exists to determine if this is a fresh database
                if (!context.Roles.Any())
                {
                    logger.LogInformation("Seeding application default roles and data...");

                    // Call your DatabaseSeeder here if needed
                    // This would be called separately in your Program.cs, but you can add basic seeds here
                }
            }
            catch (Exception ex)
            {
                logger.LogError($"Error seeding application default data: {ex.Message}");
                // Don't throw - this is non-critical
            }
        }
    }
}