using Hangfire;

namespace ShippingRatePortal.Application.Startup
{
    public static class HangFireStartupExtension
    {
        public static void ConfigureHangFire(this WebApplicationBuilder builder, Microsoft.Extensions.Configuration.ConfigurationManager configuration)
        {

            builder.Services.AddHangfire(config => config
                           .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                           .UseSimpleAssemblyNameTypeSerializer()
                           .UseRecommendedSerializerSettings()
                           .UseSqlServerStorage(configuration.GetConnectionString("HangfireConnection")));

            builder.Services.AddHangfireServer();

        }

    }
}
