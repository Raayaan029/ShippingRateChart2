using AspNetCoreRateLimit;
using BaseAppSettings;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;
using Serilog;
using System.Runtime;
using System;
using ShippingRatePortal.Application.Mapper;
using ShippingRatePortal.Application.Startup;
using ShippingRatePortal.Application.Utility;
using ShippingRatePortal.Data;
using ShippingRatePortal.Application.Services;
using ShippingRatePortal.Application.Middleware;
using ShippingRatePortal.Data.Repository;
using ShippingRatePortal.Application.Notifier;
using ShippingRatePortal.Data.DataSeeder;
using ShippingRatePortal.Data.Entities;


try
{
    Console.WriteLine("Starting Application.");
    var builder = WebApplication.CreateBuilder(args);

    ConfigurationManager configuration = builder.Configuration;

    //AppSettings.GeneralAppConfig = builder.Configuration.Get<GeneralAppConfig>("GeneralAppConfig");

    builder.Services.AddMemoryCache();

    builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
    builder.Services.AddAutoMapper(typeof(ModelMapper));
    //builder.Services.AddAutoMapper(typeof(Startup));

    builder.Services.AddIdentity<ApplicationUser, ApplicationUserRole>()
        .AddRoles<ApplicationUserRole>()
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();
    BaseAppSettings.Startup.ConfigureServices(builder.Services, configuration);

    builder.Services.AddRouting(options =>
    {
        options.LowercaseUrls = true;
        options.LowercaseQueryStrings = false;
    });
    //Policy for CORS
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("MyPolicy", builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyHeader()
                   .AllowAnyMethod();
        });
    });

    //serilog
    builder.ConfigureSeriLog(configuration);

    Console.WriteLine("3");

    //JWT Related
    builder.ConfigureJWT(configuration);

    //Swagger
    builder.ConfigureSwagger();
    builder.ConfigureHangFire(configuration);
    //Configurationgs of Services and Data


    //Rate Limit Based on IP
    builder.ConfigureIPRateLimiting(configuration);


    builder.Services.AddControllers(options =>
    {
        options.Filters.Add(new ValidateModelHandler());
    });
    builder.Services.AddEndpointsApiExplorer();

    //Module Based Configs
    //AramexStartup.ConfigureService(builder);//, ConfigurationServiceProvider.Instance.GetAramexConfigSecretName());
    //CourierPleaseStartup.ConfigureService(builder);
    //AUPostStartup.ConfigureService(builder);

    builder.Services.HttpClientConfiguration(configuration);
    builder.Services.DataServicesConfiguration(configuration);
    builder.Services.ServiceServicesConfiguration(configuration);

    builder.Services.AddMvc();

    builder.Services.AddScoped<ConfigChangeNotifier>();

    var app = builder.Build();
    app.UseCors("MyPolicy");



    //app.UseMiddleware<OutgoingRequestLoggingMiddleware>();
    app.UseMiddleware<HttpLoggingMiddleware>(Path.Join(builder.Environment.ContentRootPath, "private/http_logs"));
    app.ConfigureStaticServePath(builder);

    //app.UseSpaStaticFiles();

    // Configure the HTTP request pipeline.
    // if (app.Environment.IsDevelopment())
    // {
    app.UseSwagger();
    app.UseSwaggerUI();

    Console.WriteLine("2");

    // }
    app.UseIpRateLimiting();
    app.UseHttpsRedirection();

    app.UseAuthentication();
    app.UseAuthorization();

    app.UseMiddleware<TokenMiddleware>();

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");


    builder.LoadCacheValues();

    //Defaults initializations in migrations
    builder.AutoMigrateDBContext();

    //function get settings/config values from db and set it to appchaches
    builder.LoadCacheValuesFromDB();

    using (var serviceScope = app.Services.CreateScope())
    {
        IConfigRepository configRepository = serviceScope.ServiceProvider.GetRequiredService<IConfigRepository>();

        using (var scope = app.Services.CreateScope())
        {
            var services = scope.ServiceProvider;
            await DatabaseSeeder.InitializeAsync(services);

        }

        //make change to cache value after saving config value from admin general settings
        ConfigChangeNotifier notifier = new ConfigChangeNotifier(configRepository);
        notifier.MonitorDatabaseChanges();

        notifier.ConfigChanged += (sender, args) =>
        {
            builder.LoadCacheValuesFromDB();
        };
    }

    Console.WriteLine("1");
    app.Run();
}
catch (Exception ex)
{
    Log.Error(ex, "An error occurred" + (ex.InnerException != null ? ex.InnerException.DetailErrorLog() + ex.DetailErrorLog() : ex.DetailErrorLog()));
    throw;
}