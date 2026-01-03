using System.Text;
using Microsoft.Extensions.Configuration;

namespace BaseAppSettings
{
    public static class ExceptionExtension
    {

        public static string DetailErrorLog(this Exception ex)
        {
            if (ex.InnerException == null)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine(ex.Message);
                sb.AppendLine(ex.StackTrace);

                return sb.ToString();
            }
            else
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine(ex.Message);
                sb.AppendLine(ex.InnerException.Message);
                return sb.ToString();
            }
        }
    }

   

   
    public class GeneralAppConfig
    {
        public bool IsUATMode { get; set; }
        public bool EnableHangFireJobs { get; set; }



        //public bool EnableDummyLabel { get; set; } = false;
    }


    public class XceltextSMSConfig
    {
        public string BaseURL { get; set; }
        public string ApiKey { get; set; }
        public string SenderId { get; set; }
    }

    public static class AppSettings
    {
        public static bool IsUATMode => GeneralAppConfig.IsUATMode;
        public static GeneralAppConfig GeneralAppConfig { get; set; } = new GeneralAppConfig();
        public static XceltextSMSConfig XceltextSMSConfig { get; set; } = new XceltextSMSConfig();
        public static void LoadConfiguration(IConfiguration configuration)
        {
            configuration.GetSection("XceltextSMSConfig").Bind(XceltextSMSConfig);
        }
    }


    public enum enumCacheKey
    {
        GoogleApikey,
        StripePublishableKey,
        StripeSecretKey,
        MailServerAddress,
        MailServerPort,
        ServerEmailFromUserName,
        ServerEmailAddress,
        ServerEmailPassword,
        ServerUseSsl,
        SignatureSurcharge,
        ResidentialSurcharge,
    }

    public static class AppCacheValues
    {
        private static IDictionary<enumCacheKey, string> _Values = new Dictionary<enumCacheKey, string>();
        public static bool SetValue(enumCacheKey key, string value)
        {
            _Values[key] = value;
            return true;
        }
        public static string GetString(enumCacheKey key)
        {
            if (_Values.ContainsKey(key))
            {
                return _Values[key];
            }
            return string.Empty;
        }

        public static bool GetBool(enumCacheKey key)
        {
            try
            {
                return bool.Parse(_Values[key]);
            }
            catch
            {
                return false;
            }
        }
        public static int GetInt(enumCacheKey key)
        {
            try
            {
                return int.Parse(_Values[key]);
            }
            catch
            {
                return 0;
            }
        }
        public static decimal GetDecimal(enumCacheKey key)
        {
            try
            {
                return decimal.Parse(_Values[key]);
            }
            catch
            {
                return 0;
            }
        }
    }
}