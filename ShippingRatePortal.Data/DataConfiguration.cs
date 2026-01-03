using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ShippingRatePortal.Data.Entities;
using ShippingRatePortal.Data.Repository.Interface;
using ShippingRatePortal.Data.Repository;

namespace ShippingRatePortal.Data
{
    public static class DataConfiguration
    {
        public static void DataServicesConfiguration(this IServiceCollection service, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection").ToString();
            service.AddDbContext<AppDbContext>(options =>
                           options.UseSqlServer(connectionString)
                       //, b => b.MigrationsAssembly("PostageDeliveryTask.Application"))
                       );
            //todo add this
            service.Configure<IdentityOptions>(options =>
            {
                options.Password.RequireDigit = false;
                options.Password.RequiredLength = 5;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.SignIn.RequireConfirmedEmail = false;

            });

            service.AddScoped<IAuthRepository, AuthRepository>();
            service.AddScoped<IConfigRepository, ConfigRepository>();
            service.AddScoped<IAspNetUserOTPRepository, AspNetUserOTPRepository>();
            service.AddScoped<ISeriLogRepository, SeriLogRepository>();
            service.AddScoped<IEmailLogsRepository, EmailLogsRepository>();
            service.AddScoped<IRoleRepository, RoleRepository>();

            // Vendor and Shipping Rate Repositories
            service.AddScoped<IVendorRepository, VendorRepository>();
            service.AddScoped<ICityMappingRepository, CityMappingRepository>();
            service.AddScoped<IShippingRateRepository, ShippingRateRepository>();

            // Excel Import Repositories
            service.AddScoped<IRawExcelImportRepository, RawExcelImportRepository>();
            service.AddScoped<IRawCityMappingRepository, RawCityMappingRepository>();
            service.AddScoped<IRawShippingRateRepository, RawShippingRateRepository>();

            //service.AddScoped<ICustomerRepository, CustomerRepository>();
            //service.AddScoped<ICategoryRepository, CategoryRepository>();
            //service.AddScoped<ICartRepository, CartRepository>();
            //service.AddScoped<ICartSummaryRepo, CartSummaryRepo>();
            //service.AddScoped<IProductsRepository, ProductsRepository>();
            //service.AddScoped<IRatingRepository, RatingRepository>();
            //service.AddScoped<IDiscountsRepository, DiscountsRepository>();
            //service.AddScoped<ILoyaltyPointRepository, LoyaltyPointRepository>();
            //service.AddScoped<ICustomerTypeRepository, CustomerTypeRepository>();
            //service.AddScoped<IOrganizationRepo, OrganizationRepo>();
            //service.AddScoped<IBranchRepository, BranchRepository>();
            //service.AddScoped<ICareerApplicationRepository, CareerApplicationRepository>();
            //service.AddScoped<ISkillRepository, SkillRepository>();
            //service.AddScoped<IFeedBackRepository, FeedBackRepository>();
            //service.AddScoped<IGeneralEnquiryRepository, GeneralEnquiryRepository>();
            //service.AddScoped<IFranchiseEnquiryRepository, FranchiseEnquiryRepository>();
            //service.AddScoped<IBlogRepository, BlogRepository>();
            //service.AddScoped<IProductUnitRepository, ProductUnitRepository>();
            //service.AddScoped<ICustomerLoyaltyPointRepository, CustomerLoyaltyPointRepository>();
            //service.AddScoped<IProductBranchRepository, ProductBranchRepository>();
            //service.AddScoped<IHomeConfigRepository, HomeConfigRepository>();
            //service.AddScoped<IOrderSummaryRepository, OrderSummaryRepository>();
            //service.AddScoped<IUnitRepository, UnitRepository>();
            //service.AddScoped<IOrderDetailRepo, OrderDetailRepo>();
            //service.AddScoped<IOrderLogRepository, OrderLogRepository>();
            //service.AddScoped<IProductImageRepository, ProductImageRepository>();
            //service.AddScoped<IProductsAttributesRepository, ProductsAttributesRepository>();
            //service.AddScoped<IProductAttributeTypeRepository, ProductAttributeTypeRepository>();
            //service.AddScoped<ILoyaltyPointRepository,  LoyaltyPointRepository>();
            //service.AddScoped<ILoyaltyPointLogRepo, LoyaltyPointLogRepo>();
            //service.AddScoped<IAboutConfigRepo, AboutConfigRepo>();
            //service.AddScoped<ITagsRepo, TagsRepo>();
            //service.AddScoped<IFAQRepository, FAQRepository>();
            //service.AddScoped<IPaymentRepo, PaymentRepo>();
            //service.AddScoped<IInvoiceRepo, InvoiceRepo>();
            //service.AddScoped<IEmailQueueRepo, EmailQueueRepo>();
            //service.AddScoped<IAddressRepository, AddressRepository>();
            //service.AddScoped<IStripeEventRepository, StripeEventRepository>();
            //service.AddScoped<IPaymentPortalsRepo, PaymentPortalsRepo>();
            //service.AddScoped<IDeliveryPortalsRepo, DeliveryPortalsRepo>();
            //service.AddScoped<ICountryRepository, CountryRepository>();
            //service.AddScoped<IWishlistRepository, WishlistRepository>();
            //service.AddScoped<IPromoCodeLogsRepo, PromoCodeLogsRepo>();
            //service.AddScoped<IAccessListRepo, AccessListRepo>();
            //service.AddScoped<IUserPermissionListRepo, UserPermissionListRepo>();
            //service.AddScoped<ICustomerInformationRepo, CustomerInformationRepo>();
            //service.AddScoped<IPolicyRepository, PolicyRepository>();
            //service.AddScoped<IBrandRepository, BrandRepository>();
            //service.AddScoped<IPortalRepository, PortalRepository>();
            //service.AddScoped<IShippingRateRepository, ShippingRateRepository>();
            //service.AddScoped<ICountryRegionRepository, CountryRegionRepository>();
            //service.AddScoped<IShippingZoneRepository,  ShippingZoneRepository>();
            ////service.AddScoped<IProductUnitRepository, ProductUnitRepository>();
        }

    }
}