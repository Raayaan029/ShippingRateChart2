using AspNetCoreRateLimit;

namespace ShippingRatePortal.Application.Startup
{
    public static class IPRateLimitStartupExtension
    {
        public static void ConfigureIPRateLimiting(this WebApplicationBuilder builder, Microsoft.Extensions.Configuration.ConfigurationManager configuration)
        {
            builder.Services.AddInMemoryRateLimiting();
            builder.Services.Configure<IpRateLimitOptions>(configuration.GetSection("IpRateLimit"));
            builder.Services.Configure<IpRateLimitPolicies>(configuration.GetSection("IpRateLimitPolicies"));
            builder.Services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();
            builder.Services.AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>();
            builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
        }
    }
}
