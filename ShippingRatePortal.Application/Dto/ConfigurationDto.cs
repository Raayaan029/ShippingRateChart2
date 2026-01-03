using BaseAppSettings.Utility;
using System.Text.Json.Serialization;
using static BaseAppSettings.Utility.Enum;

namespace ShippingRatePortal.Application.Dto
{
    public class ConfigurationListDto : ConfigurationUpdateDto
    {
        public int Id { get; set; }
    }

    public class ConfigurationUpdateDto
    {
        public string Name { get; set; } = null!;
        public string Value { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string? Subject { get; set; }
    }


    public class GeneralSettingDto
    {
        public decimal Tax { get; set; }
        public decimal SgrRate { get; set; }
        public string IntlParcelSenderName { get; set; } = null!;
        public decimal AusPostWithSignAdditionalCharge { get; set; }
        public decimal CourierPleaseWithSignAdditionalCharge { get; set; }
        public string AirWallexVault { get; set; }
        public string GoCardLessVault { get; set; }
        public string PaypalVault { get; set; }
        public string QuickBookVault { get; set; }
        public string QBORefreshToken { get; set; }
    }
    

    public class EmailUpdateDto
    {
        public string Body { get; set; } = null!;
        public string Subject { get; set; } = null!;
    }
    public class SpecificEmailUpdateDto
    {

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public ConfigurationSettingName Key { get; set; }
        public string Body { get; set; } = null!;
        public string Subject { get; set; } = null!;
    }

    public class EmailTemplateDto
    {
        public string Key { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string? Subject { get; set; }
        public string Body { get; set; } = null!;
    }
}

