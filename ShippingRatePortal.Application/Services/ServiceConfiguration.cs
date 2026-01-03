using BaseAppSettings;
using ShippingRatePortal.Application.Services;
//using VehicleClaim.Application.Helper;
//using VehicleClaim.Application.Interfaces;
//using VehicleClaim.Application.Services.BackgroundJobs;
//using VehicleClaim.Application.Services.Interface;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ShippingRatePortal.Application.Notifier;
//using PostageDeliveryTask.Application.Services.BackgroundJobs;
using ShippingRatePortal.Application.Services.ConfigurationService;
//using VehicleClaim.Application.Services.EmailServices;
using ShippingRatePortal.Data.Entities;
using ShippingRatePortal.Data.Repository;
using ShippingRatePortal.Services.EmailServices;
using ShippingRatePortal.Application.Services.Interface;
using ShippingRatePortal.Application.Services.AuthServices;
using ShippingRatePortal.Data.Repository.Interface;

namespace ShippingRatePortal.Application.Services
{
    public static class ServiceConfiguration
    {
        public static void ServiceServicesConfiguration(this IServiceCollection service, IConfiguration configuration)
        {
            //service.AddSingleton<ConfigurationServiceProvider>();
            service.AddTransient<MigrationService>();
            service.AddTransient<AuthService>();
            service.AddScoped<IEmailService, EmailService>();
            //service.AddTransient<ConfigService>();
            service.AddTransient<AspNetUserOTPService>();
            service.AddScoped<IRoleService, RoleService>();

            // Vendor and Shipping Rate Services
            service.AddScoped<IVendorService, VendorService>();
            service.AddScoped<ICityMappingService, CityMappingService>();
            service.AddScoped<IShippingRateService, ShippingRateService>();

            // Excel Import Service
            service.AddScoped<IExcelImportService, ExcelImportService>();

            //service.AddSingleton<SingleBranchProcessingQueue>();
            //service.AddHostedService<CloudR2SingleFileProcessor>();
            //service.AddScoped<IUnitOfWork, UnitOfWork>();
            //service.AddScoped<IDashboardService, DashboardService>();
            //service.AddTransient<ICustomerService, CostumerService>();
            //service.AddTransient<IProductService, ProductService>();
            //service.AddScoped<IOrganizationService, OrganizationService>();
            //service.AddScoped<IBranchService, BranchService>();
            //service.AddScoped<ICareerAppService, CareerAppService>();
            //service.AddScoped<IDiscountService, DiscountService>();
            //service.AddScoped<IGlobalService, GlobalService>();
            //service.AddScoped<IFeedBackService, FeedBackService>();
            //service.AddScoped<IBlogService, BlogService>();
            //service.AddScoped<ICategoryService, CategoryService>();
            //service.AddScoped<IUnitService, UnitService>();
            //service.AddScoped<ICartService, CartService>();
            //service.AddScoped<IOrderService, OrderService>();
            //service.AddScoped<IHomeConfigService, HomeConfigService>();
            //service.AddScoped<IInvoiceService, InvoiceService>();
            //service.AddScoped<IPaymentService, PaymentService>();
            //service.AddScoped<IAddressSearchService, AddressSearchService>();
            //service.AddScoped<IAddressService, AddressService>();
            //service.AddScoped<ICartPriceCalculator, CartPriceCalculator>();
            //service.AddScoped<ILoyaltyPointService, LoyaltyPointService>();
            //service.AddScoped<IWishlistService, WishlistService>();
            //service.AddHostedService<EmailQueueProcessor>();
            //service.AddTransient<StripeService>();
            //service.AddHttpClient<IXceltextSMSHelper, XceltextSMSHelper>();
            //if (AppSettings.GeneralAppConfig.EnableBulkFileProcessor)
            //service.AddHostedService<BulkFileProcessor>();
        }
    }
}