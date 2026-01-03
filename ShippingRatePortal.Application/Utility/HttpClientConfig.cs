using BaseAppSettings;
using BaseAppSettings.Middlewares;
using ShippingRatePortal.Application.Services;
using System.Net.Http.Headers;
using System.Text;

namespace ShippingRatePortal.Application.Utility
{
    public static class HttpClientConfig
    {

        public static void HttpClientConfiguration(this IServiceCollection service, IConfiguration configuration)
        {
            //service.AddHttpClient("CountryClient", client =>
            //{
            //    client.BaseAddress = new Uri(AppSettings.CurrentUrlConfig.CountryBaseUrl!);
            //});

            //var airWallexBaseUrl = AppSettings.CurrentUrlConfig.AirWallexBaseUrl!;
            //service.AddHttpClient("AirWallexAuth", client =>
            //{
            //    AirWallexConfig creds = new AirWallexManagerService().TryGetAuthKey().GetAwaiter().GetResult();
            //    client.BaseAddress = new Uri(airWallexBaseUrl);
            //    client.DefaultRequestHeaders.Add("x-client-id", creds.ClientId);
            //    client.DefaultRequestHeaders.Add("x-api-key", creds.ApiKey);
            //})
            //    .AddHttpMessageHandler<OutgoingRequestLoggingHandler>()
            //    ;
            /*service.AddHttpClient("AirWallexAuth", client =>
            {
                client.BaseAddress = new Uri(airWallexBaseUrl);
            })
                .AddHttpMessageHandler<AirWallexDelegateHandler>()
                .AddHttpMessageHandler<OutgoingRequestLoggingHandler>()
                .Services.AddScoped<IAirWallexServiceProvider, AirWallexServiceProvider>();
            ;*/

            //service.AddHttpClient("AirWallex", client =>
            //{
            //    client.BaseAddress = new Uri(airWallexBaseUrl);
            //})
            //    .AddHttpMessageHandler<OutgoingRequestLoggingHandler>()
            //    ;

            //string goCardLessURL = "https://api-sandbox.gocardless.com/";// AppSettings.CurrentUrlConfig.AirWallexBaseUrl!;
            //service.AddHttpClient("GoCardLessClient", client =>
            //{
            //    client.BaseAddress = new Uri(goCardLessURL);
            //})
            //    .AddHttpMessageHandler<OutgoingRequestLoggingHandler>()
            //    ;

            // paypal client configuration
            //service.AddSingleton(x =>
            //{
            //    PaypalConfig creds = new PaypalManagerService().TryGetAuthKey().GetAwaiter().GetResult();
            //    return new PaypalClient(
            //         creds.ClientId,
            //         creds.ClientSecret,
            //                       configuration["PayPalConfig:Mode"]
            //   );
            //}
            //);

            //var payPalBaseUrl = AppSettings.CurrentUrlConfig.Paypal!;
            //service.AddHttpClient("PaypalAuth", client =>
            //{
            //    PaypalConfig creds = new PaypalManagerService().TryGetAuthKey().GetAwaiter().GetResult();
            //    var auth = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{creds.ClientId}:{creds.ClientSecret}"));
            //    client.BaseAddress = new Uri(payPalBaseUrl);
            //    client.DefaultRequestHeaders.Add("Authorization", $"Basic {auth}");
            //})
            //    .AddHttpMessageHandler<OutgoingRequestLoggingHandler>()
            //    ;

            //service.AddHttpClient("Paypal", client =>
            //{
            //    client.BaseAddress = new Uri(payPalBaseUrl);
            //})
            //    .AddHttpMessageHandler<OutgoingRequestLoggingHandler>()
            //    ;

            //var QuickBookBaseUrl = configuration.GetSection("QuickBook:RefereshTokenUrl").Value;
            //var clientId = configuration.GetSection("QuickBook:ClientId").Value;
            //var clientSecret = configuration.GetSection("QuickBook:ClientSecret").Value;
            var QuickBookBaseUrl = "https://oauth.platform.intuit.com/oauth2/v1/tokens/bearer";
            var clientId = "ABJarFc2ed0kw9lQJ1h5DAMgrDoqONdO3q8Tsf8mcgiU5EQCda";
            var clientSecret = "5jbr8C0nmmvaL5zmToprJo2sMGPF4Uy03zG5RYDm";

            //service.AddHttpClient("QuickBookAuth", client =>
            //{
            //    var auth = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{clientId}:{clientSecret}"));
            //    client.BaseAddress = new Uri(QuickBookBaseUrl);
            //    client.DefaultRequestHeaders.Add("Authorization", $"Basic {auth}");
            //})
            //    .AddHttpMessageHandler<OutgoingRequestLoggingHandler>()
            //    ;

            //service.AddHttpClient("QuickBook", client =>
            //{
            //    client.BaseAddress = new Uri(QuickBookBaseUrl);
            //})
            //    .AddHttpMessageHandler<OutgoingRequestLoggingHandler>()
            //    ;

            //service.AddHttpClient("QBO", client =>
            //{
            //})
            //    .AddHttpMessageHandler<OutgoingRequestLoggingHandler>()
            //    ;
            //service.AddHttpClient("QuickBook", client =>
            //{
            //    var sandboxBaseUrl = configuration.GetSection("QuickBook:SandBoxBaseUrl").Value!;
            //    var companyId = configuration.GetSection("QuickBook:CompanyId").Value!;

            //    client.BaseAddress = new Uri($"{sandboxBaseUrl}/v3/company/{companyId}/");
            //    client.DefaultRequestHeaders.Accept.Add(
            //        new MediaTypeWithQualityHeaderValue("application/json"));
            //});

        }
    }
}
