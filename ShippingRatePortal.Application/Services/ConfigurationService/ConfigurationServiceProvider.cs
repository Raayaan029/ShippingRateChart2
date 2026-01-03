using Microsoft.EntityFrameworkCore;
using ShippingRatePortal.Data.Repository;
using BaseAppSettings.Utility;
using ShippingRatePortal.Data.Entities;

namespace ShippingRatePortal.Application.Services.ConfigurationService
{
    public class ConfigurationServiceProvider
    {
        public List<ConfigurationSetting> configList = new List<ConfigurationSetting>();
        bool isDevEnvironment = true;
        private ConfigurationServiceProvider()
        {
        }
        private static ConfigurationServiceProvider? instance = null;
        public static ConfigurationServiceProvider Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new ConfigurationServiceProvider();
                }
                return instance;
            }
        }

        public async Task initializeConfiguration(AppDbContext appDbContext)
        {
            var data = await appDbContext.ConfigurationSettings.AsNoTracking().ToListAsync();
            configList = data.ToList();
        }
        //public IConfigRepository GetRepo()
        //{
        //    using var scope = _scopeFactory.CreateScope();
        //    return scope.ServiceProvider.GetRequiredService<IConfigRepository>();

        //}


    }
}
