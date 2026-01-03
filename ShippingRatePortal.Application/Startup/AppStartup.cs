using BaseAppSettings;
using ShippingRatePortal.Application.Services.ConfigurationService;
using ShippingRatePortal.Application.Services;
using ShippingRatePortal.Data.Entities;
using ShippingRatePortal.Data.Repository;
using System.Configuration;
using BaseAppSettings.Utility;

namespace ShippingRatePortal.Application.Startup
{
    public static class AppStartup
    {
        public static void LoadCacheValues(this WebApplicationBuilder builder)
        {
            //AppCacheValues.SetValue(enumCacheKey.GoogleApikey, AppSettings.GeneralAppConfig.GoogleApiKey);
            //AppCacheValues.SetValue(enumCacheKey.StripeSecretKey, AppSettings.GeneralAppConfig.StripeConfig.StripeSecretKey);
            //AppCacheValues.SetValue(enumCacheKey.StripePublishableKey, AppSettings.GeneralAppConfig.StripeConfig.StripePublishableKey);
        }
        public static void LoadCacheValuesFromDB(this WebApplicationBuilder builder)
        {
            using (var scope = builder.Services.BuildServiceProvider().CreateScope())
            {
                var configRepo = scope.ServiceProvider.GetRequiredService<IConfigRepository>();
                try
                {
                    //todo: no aread to set value from admin section, so disabled it for this time

                    //AppCacheValues.SetValue(enumCacheKey.GoogleApikey, configRepo.GetString(ConfigurationSettingName.GoogleApiKey));
                    //AppCacheValues.SetValue(enumCacheKey.StripeSecretKey, configRepo.GetString(ConfigurationSettingName.StripeSecretKey));
                    //AppCacheValues.SetValue(enumCacheKey.StripePublishableKey, configRepo.GetString(ConfigurationSettingName.StripePublishableKey));
                    //AppCacheValues.SetValue(enumCacheKey.MailServerPort, configRepo.GetString(ConfigurationSettingName.MailServerPort));
                    //AppCacheValues.SetValue(enumCacheKey.MailServerAddress, configRepo.GetString(ConfigurationSettingName.MailServerAddress));
                    //AppCacheValues.SetValue(enumCacheKey.ServerEmailAddress, configRepo.GetString(ConfigurationSettingName.ServerEmailAddress));
                    //AppCacheValues.SetValue(enumCacheKey.ServerEmailFromUserName, configRepo.GetString(ConfigurationSettingName.ServerEmailFromUserName));
                    //AppCacheValues.SetValue(enumCacheKey.ServerEmailPassword, configRepo.GetString(ConfigurationSettingName.ServerEmailPassword));
                    //AppCacheValues.SetValue(enumCacheKey.ServerUseSsl, configRepo.GetString(ConfigurationSettingName.ServerUseSsl));
                    //AppCacheValues.SetValue(enumCacheKey.SignatureSurcharge, configRepo.GetString(ConfigurationSettingName.SignatureSurcharge));
                    //AppCacheValues.SetValue(enumCacheKey.ResidentialSurcharge, configRepo.GetString(ConfigurationSettingName.ResidentialSurcharge));

                }
                catch (Exception ex)
                {

                }
            }
        }
    }
}
