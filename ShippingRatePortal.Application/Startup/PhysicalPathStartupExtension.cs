using BaseAppSettings;
using Microsoft.Extensions.FileProviders;

namespace ShippingRatePortal.Application.Startup
{
    public static class PhysicalPathStartupExtension
    {
        public static void EnsureRequiredPhysicalPathExists(this WebApplicationBuilder builder)
        {
            try
            {
                Directory.CreateDirectory(Path.Join(builder.Environment.ContentRootPath, "private/http_logs"));
            }
            catch (IOException ioex)
            {
                Console.WriteLine(ioex.DetailErrorLog());
            }
        }
        public static void ConfigureStaticServePath(this WebApplication app, WebApplicationBuilder builder)
        {

            app.UseStaticFiles();
            app.UseDefaultFiles();

            app.UseStaticFiles(
                new StaticFileOptions
                {
                    FileProvider = new PhysicalFileProvider(
                        Path.Combine(builder.Environment.ContentRootPath, "wwwroot")),
                    RequestPath = "/wwwroot"
                }
            );
        }
    }
}
