//using Auspost.Repository;
using BaseAppSettings;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using ShippingRatePortal.Application.Dto;
using BaseAppSettings.Utility;
using static iText.Svg.SvgConstants;
using System.Data;
using ShippingRatePortal.Data.Entities;
using ShippingRatePortal.Data.Repository;
using static BaseAppSettings.Utility.Enum;

namespace ShippingRatePortal.Application.Services
{
    public class MigrationService
    {
        private readonly AppDbContext _appDbContext;
        private readonly ILogger<MigrationService> _logger;
        private readonly IAuthRepository _authRepository;

        public MigrationService(AppDbContext appDbContext, IAuthRepository authRepository, ILogger<MigrationService> logger)
        {
            _appDbContext = appDbContext;
            _logger = logger;
            _authRepository = authRepository;
        }
        public async Task SeedData()
        {
            await SeedDefaultData();
            await SeedSuperAdmin();
            ConfigurationSetting.SeedDefault(_appDbContext);

        }
        public async Task SeedDefaultData()
        {
            try
            {

                ApplicationUserRole.SeedDefaultData(_appDbContext);

                ConfigurationSetting.SeedDefault(_appDbContext);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.DetailErrorLog(), ex);
                throw;
            }
        }

        public async Task SeedCountryData()
        {
            try
            {
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.DetailErrorLog(), ex);
                throw;
            }
        }

        public async Task SeedSuperAdmin()
        {
            try
            {
                if (await _appDbContext.Users.AnyAsync(x => x.UserName == "superadmin"))
                {
                    return;
                }
                else
                {
                    var result = await _authRepository.Register(new ApplicationUser()
                    {
                        UserName = "superadmin",
                        Email = "superadmin",
                    }, "Admin@123#");
                    var user = await _authRepository.GetUserById(result);
                    await _authRepository.AddUserToRole(user, Roles.SuperAdmin.ToString());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.DetailErrorLog(), ex);
            }
        }
    }
}
