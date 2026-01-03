using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using BaseAppSettings.Utility;
using ShippingRatePortal.Data.Entities;
using ShippingRatePortal.Application.Dto;
using ShippingRatePortal.Application.Services.ConfigurationService;
using System.IdentityModel.Tokens.Jwt;
using System;

namespace ShippingRatePortal.Application.Utility
{
    public static class GeneralUtility
    {
        public static int GetIdFromToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var jwtToken = tokenHandler.ReadJwtToken(token);

            var idClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "Id");

            return idClaim != null && int.TryParse(idClaim.Value, out int id) ? id : 0;
        }
        public static string GetShipmentReferenceId(string sourceCountryCode, string destinationCountryCode)
        {
            var guid = Guid.NewGuid().ToString();
            var tempGuid = guid.Replace("-", "").TakeLast(6).ToArray();
            return "afs" + sourceCountryCode.ToLower() + new string(tempGuid) + destinationCountryCode.ToLower();
        }
        public static DateTime GetCurrentDateTime()
        {
            return DateTime.Now;
        }
        public static string GetCurrentDateTimeInISO()
        {
            return GetCurrentDateTime().ToString("yyyy-MM-ddThh:mm");
        }
        public static TimeSpan? ParseDurationToTimeSpan(string? value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return null;
            }
            var times = value.Split(":");
            if (times.Length != 2)
                throw new Exception("Error, Invalid Time, Time should be in format hh:mm");
            return new TimeSpan(int.Parse(times[0]), int.Parse(times[1]), 0);
        }

        public static string GetCurrentUserName(IHttpContextAccessor accessor)
        {
            var user = accessor.HttpContext?.User ?? throw new Exception("User not found, Please try again");
            return user.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Name)?.Value ?? throw new Exception("Please Login to continue");
        }

        public static int GetUserIdFromToken(IHttpContextAccessor accessor)
        {
            var user = accessor.HttpContext?.User ?? throw new Exception("User not found, Please try again");
            var userIdClaim = user.Claims.FirstOrDefault(x => x.Type == "Id")?.Value;

            if (string.IsNullOrEmpty(userIdClaim))
            {
                throw new Exception("User ID not found. Please Login to continue");
            }

            if (int.TryParse(userIdClaim, out int userId))
            {
                return userId;
            }

            throw new Exception("Invalid User ID format. Please Login to continue");
        }

        public static int? GetUserIdFromTokenNullable(IHttpContextAccessor accessor)
        {
            var user = accessor.HttpContext?.User;
            if (user == null) return null;

            var userIdClaim = user.Claims.FirstOrDefault(x => x.Type == "Id")?.Value;
            if (string.IsNullOrEmpty(userIdClaim)) return null;

            if (int.TryParse(userIdClaim, out int userId))
            {
                return userId;
            }

            return null;
        }


        

        public static string GetCurrentUserEmail(IHttpContextAccessor accessor)
        {
            var user = accessor.HttpContext?.User ?? throw new Exception("User not found, Please try again");
            return user.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Name)?.Value ?? throw new Exception("Please Login to continue");
        }

        public static async Task<string> SaveLabelFile(byte[] fileContent)
        {
            var fileName = DateTime.Now.ToString("yyyyMMddhhmms") + ".pdf";
            var filePath = Path.Join("Label", fileName);
            Directory.CreateDirectory("Label");
            await File.WriteAllBytesAsync(filePath, fileContent);
            return fileName;
        }

        public static string FixWindowsPath(string ImproperPath)
        {
            return string.IsNullOrEmpty(ImproperPath) ? ""
                : ImproperPath.Trim()
                .Replace("\\", "/");
        }

        private static Random random = new Random();

        public static string GenerateRandomUniqueString()
        {
            // Generate random part
            string randomPart = new string(Enumerable.Repeat("ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789", 5)
            .Select(s => s[random.Next(s.Length)]).ToArray());

            // Combine with modified date and time
            string uniqueString = $"{DateTime.Now:yyMMddHHmm}-{randomPart}";

            return uniqueString;
        }
    }
}
