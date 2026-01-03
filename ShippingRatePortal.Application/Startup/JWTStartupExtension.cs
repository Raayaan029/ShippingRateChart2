using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using ShippingRatePortal.Application.Model;

namespace ShippingRatePortal.Application.Startup
{
    public static class JWTStartupExtension
    {
        public static void ConfigureJWT(this WebApplicationBuilder builder, Microsoft.Extensions.Configuration.ConfigurationManager configuration)
        {
            var jwtConfig = configuration.GetSection("JwtConfig").Get<JwtModel>();
            builder.Services.AddSingleton((x) => jwtConfig);
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(cfg =>
            {
                cfg.RequireHttpsMetadata = false;
                cfg.SaveToken = true;
                cfg.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = jwtConfig.JwtIssuer,
                    ValidAudience = jwtConfig.JwtIssuer,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtConfig.JwtKey)),
                    ClockSkew = TimeSpan.Zero,

                };
            });
        }
    }
}
