//using AutoMapper;
//using Microsoft.EntityFrameworkCore;
//using VehicleClaim.Application.Dto;
//using BaseAppSettings.Utility;
//using VehicleClaim.Data.Entities;
//using VehicleClaim.Data.Repository;
//using VehicleClaim.Application.Utility;
//using VehicleClaim.Application.Model;
//using static System.Runtime.InteropServices.JavaScript.JSType;
//using VehicleClaim.Application.Services.ConfigurationService;
//using BaseAppSettings;
//using static BaseAppSettings.Utility.Enum;
//using ShippingRatePortal.Data.Repository;
//using ShippingRatePortal.Data.Entities;
//using ShippingRatePortal.Application.Dto;

//namespace ShippingRatePortal.Application.Services
//{
//    public class ConfigService
//    {
//        public IConfigRepository _configRepository;
//        public IHttpContextAccessor _contextAccessor;
//        private readonly IMapper _mapper;
//        private readonly ILogger<ConfigService> _logger;
//        private readonly AppDbContext _appDbContext;
//        public ConfigService(IConfigRepository configRepository, IHttpContextAccessor contextAccessor, IMapper mapper, ILogger<ConfigService> logger, AppDbContext appDbContext)
//        {
//            _configRepository = configRepository;
//            _contextAccessor = contextAccessor;
//            _mapper = mapper;
//            _logger = logger;
//            _appDbContext = appDbContext;
//        }

//        public async Task<IEnumerable<ConfigurationListDto>> UpdateConfig(List<ConfigurationUpdateDto> data)
//        {
//            foreach (var config in data)
//            {
//                var configData = await _configRepository.GetByName(config.Name).AsNoTracking().FirstOrDefaultAsync();
//                if (configData == null)
//                    throw new Exception("Configuration not found");
//                configData.Value = config.Value;
//                configData.Subject = config.Subject;
//                //configData.Description = configData.Description;
//                configData.ModifiedBy = GeneralUtility.GetCurrentUserName(_contextAccessor);
//                await _configRepository.Update(configData);
//            }
//            ConfigurationServiceProvider.Instance.initializeConfiguration(_appDbContext);
//            return new List<ConfigurationListDto>();
//        }

//        public async Task<PageResult<ConfigurationListDto>> GetList(int? pageNumber, int? pageSize)
//        {
//            pageNumber ??= 1;
//            pageSize ??= 10;
//            if (pageNumber <= 0 || pageSize <= 0)
//            {
//                throw new Exception("Invalid page number or page size.");
//            }
//            var data = _configRepository.GetList().Where(x => x.CanBeEdited == true).AsNoTracking();
//            var totalCount = await data.CountAsync();
//            var processedQuery = data.Select(conf => MapConfigurationList(conf));
//            var resultList = await processedQuery
//                    .Skip((pageNumber.Value - 1) * pageSize.Value)
//                    .Take(pageSize.Value)
//                    .ToListAsync();
//            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize.Value);
//            var pageResult = new PageResult<ConfigurationListDto>
//            {
//                Data = resultList,
//                TotalPages = totalPages,
//                PageSize = pageSize.Value,
//                TotalData = totalCount,
//                CurrentPage = pageNumber.Value
//            };
//            return pageResult;
//        }
//        private static ConfigurationListDto MapConfigurationList(ConfigurationSetting data)
//        {
//            return new ConfigurationListDto
//            {
//                Id = data.Id,
//                Name = data.Name,
//                Value = data.Value,
//                Description = data.Description
//            };
//        }
//        public async Task<ConfigurationListDto> GetByName(string name)
//        {
//            var data = await _configRepository.GetByName(name).FirstOrDefaultAsync();
//            if (data is null)
//            {
//                throw new Exception("No Configuration found");
//            }
//            return _mapper.Map<ConfigurationListDto>(data);
//        }

//        public async Task<IEnumerable<ConfigurationListDto>> GetGeneralSetting()
//        {
//            var generalConfiName = new List<string>()
//            {
//                //ConfigurationSettingName.PaymentCurrency.ToString(),
//                //ConfigurationSettingName.GoogleApiKey.ToString(),
//                //ConfigurationSettingName.GoogleCloudClientId.ToString(),
//                //ConfigurationSettingName.StripeSuccessURL.ToString(),
//                //ConfigurationSettingName.StripeFailureURL.ToString(),
//                //ConfigurationSettingName.StripeSecretKey.ToString(),
//                //ConfigurationSettingName.StripePublishableKey.ToString(),
//                //ConfigurationSettingName.OrderSummaryURL.ToString(),
//                //ConfigurationSettingName.CountryCode.ToString(),
//                //ConfigurationSettingName.ShowPromoCodeFieldOnCheckOut.ToString(),
//            };

//            var data = await _configRepository.GetList()
//                        .Where(x => generalConfiName.Contains(x.Name))
//                        .ToListAsync();

//            var sensitiveKeys = new HashSet<string>
//            {
//                //ConfigurationSettingName.GoogleApiKey.ToString(),
//                //ConfigurationSettingName.GoogleCloudClientId.ToString(),
//                //ConfigurationSettingName.StripeSecretKey.ToString(),
//                //ConfigurationSettingName.StripePublishableKey.ToString()
//            };

//            var result = data.Select(x => new ConfigurationListDto
//            {
//                Name = x.Name,
//                Description = x.Description,
//                Value = sensitiveKeys.Contains(x.Name) ? "***********" : x.Value
//            });

//            return result;
//        }




//        public async Task UpdateGeneralSetting(GeneralSettingDto setting)
//        {
//            try
//            {
//                var toBeUpdateData = new List<ConfigurationUpdateDto>() {
//                    new ConfigurationUpdateDto()
//                    {
//                        Name= ConfigurationSettingName.PaymentCurrency.ToString(),
//                        Value=setting.GoCardLessVault.ToString(),
//                    },
//                };
//                await UpdateConfig(toBeUpdateData);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex.DetailErrorLog(), ex);
//                throw;
//            }
//        }

//        public async Task<IEnumerable<ConfigurationListDto>> GetEmailTemplateList()
//        {
//            var generalConfiName = new List<string>() {
//            ConfigurationSettingName.ResetPasswordEmail.ToString(),
//            ConfigurationSettingName.ForgotPasswordEmail.ToString(),
//            ConfigurationSettingName.ChangePasswordConfirmationEmail.ToString(),
//            ConfigurationSettingName.ResendEmail.ToString(),
//            ConfigurationSettingName.UserRegisteredEmail.ToString(),
//            ConfigurationSettingName.OrderStatusTracking.ToString(),
//            };
//            var data = await _configRepository.GetList().Where(x => generalConfiName.Contains(x.Name)).ToListAsync();
//            return _mapper.Map<IEnumerable<ConfigurationListDto>>(data);
//        }

//        public async Task<List<EmailTemplateDto>> GetEmailSettingList()
//        {
//            var generalConfiName = new List<string>() {
//            ConfigurationSettingName.MailServerAddress.ToString(),
//            ConfigurationSettingName.MailServerPort.ToString(),
//            ConfigurationSettingName.ServerEmailPassword.ToString(),
//            ConfigurationSettingName.ServerEmailFromUserName.ToString(),
//            ConfigurationSettingName.ServerEmailAddress.ToString(),
//            ConfigurationSettingName.ServerUseSsl.ToString(),
//            };
//            var data = _configRepository.GetList().Where(x => generalConfiName.Contains(x.Name));
//            var result = await data.Select(x => new EmailTemplateDto
//            {
//                Key = x.Name,
//                Description = x.Description,
//                Subject = x.Subject,
//                Body = x.Name == ConfigurationSettingName.ServerEmailPassword.ToString()
//                            ? "***********"
//                            : x.Value
//            }).ToListAsync();
//            return result;
//        }

//        public async Task<EmailTemplateDto?> GetEmailConfirmationTemplate()
//        {
//            var data = _configRepository.GetList().Where(x => ConfigurationSettingName.SignupEmailConfirmation.ToString() == (x.Name));
//            var result = await data.Select(x => new EmailTemplateDto
//            {
//                Key = x.Name,
//                Description = x.Description,
//                Subject = x.Subject,
//                Body = x.Value
//            }).FirstOrDefaultAsync();
//            return result;
//        }

//        public async Task UpdateSpecificEmailTemplate(SpecificEmailUpdateDto updateData)
//        {
//            var toBeUpdateData = new List<ConfigurationUpdateDto>() {
//            new ConfigurationUpdateDto()
//            {
//                Name= updateData.Key.ToString(),
//                Value=updateData.Body,
//                Subject=updateData.Subject,
//             }
//            };
//            await UpdateConfig(toBeUpdateData);
//        }


//        public async Task<ConfigurationListDto> GetResetPasswordTemplate()
//        {
//            var data = await _configRepository.GetList().Where(x => ConfigurationSettingName.ResetPasswordEmail.ToString() == (x.Name)).FirstOrDefaultAsync();
//            return _mapper.Map<ConfigurationListDto>(data);
//        }
//        public async Task<ConfigurationListDto> GetSignupEmailConfirmationTemplate()
//        {
//            var data = await _configRepository.GetList().Where(x => ConfigurationSettingName.SignupEmailConfirmation.ToString() == (x.Name)).FirstOrDefaultAsync();
//            return _mapper.Map<ConfigurationListDto>(data);
//        }
//        public async Task<ConfigurationListDto> GetForgotPasswordEmailTemplate()
//        {
//            var data = await _configRepository.GetList().Where(x => ConfigurationSettingName.ForgotPasswordEmail.ToString() == (x.Name)).FirstOrDefaultAsync();
//            return _mapper.Map<ConfigurationListDto>(data);
//        }
//        public async Task<ConfigurationListDto> GetChangePasswordConfirmationEmailTemplate()
//        {
//            var data = await _configRepository.GetList().Where(x => ConfigurationSettingName.ChangePasswordConfirmationEmail.ToString() == (x.Name)).FirstOrDefaultAsync();
//            return _mapper.Map<ConfigurationListDto>(data);
//        }

//        //
//        public async Task UpdateResetPasswordTemplate(EmailUpdateDto data)
//        {
//            try
//            {
//                var toBeUpdateData = new List<ConfigurationUpdateDto>() {
//            new ConfigurationUpdateDto()
//            {
//                Name= ConfigurationSettingName.ResetPasswordEmail.ToString(),
//                Value=data.Body,
//                Subject=data.Subject,
//             }
//            };
//                await UpdateConfig(toBeUpdateData);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex.DetailErrorLog(), ex);
//                throw;
//            }
//        }
//        public async Task UpdateSignupEmailConfirmationTemplate(EmailUpdateDto data)
//        {
//            try
//            {
//                var toBeUpdateData = new List<ConfigurationUpdateDto>() {
//            new ConfigurationUpdateDto()
//            {
//                Name= ConfigurationSettingName.SignupEmailConfirmation.ToString(),
//                  Value=data.Body,
//                Subject=data.Subject,
//             }
//            };
//                await UpdateConfig(toBeUpdateData);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex.DetailErrorLog(), ex);
//                throw;
//            }
//        }
//        public async Task UpdateForgotPasswordEmailTemplate(EmailUpdateDto data)
//        {
//            try
//            {
//                var toBeUpdateData = new List<ConfigurationUpdateDto>() {
//            new ConfigurationUpdateDto()
//            {
//                Name= ConfigurationSettingName.ForgotPasswordEmail.ToString(),
//                 Value=data.Body,
//                Subject=data.Subject,
//             }
//            };
//                await UpdateConfig(toBeUpdateData);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex.DetailErrorLog(), ex);
//                throw;
//            }
//        }
//        public async Task UpdateChangePasswordConfirmationEmailTemplate(EmailUpdateDto data)
//        {
//            try
//            {
//                var toBeUpdateData = new List<ConfigurationUpdateDto>() {
//            new ConfigurationUpdateDto()
//            {
//                Name= ConfigurationSettingName.ChangePasswordConfirmationEmail.ToString(),
//                Value=data.Body,
//                Subject=data.Subject,

//             }
//            };
//                await UpdateConfig(toBeUpdateData);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex.DetailErrorLog(), ex);
//                throw;
//            }
//        }
//        //

//        public async Task<IEnumerable<ConfigurationListDto>> GetEmailConfigurationSetting()
//        {
//            var generalConfiName = new List<string>() {
//            ConfigurationSettingName.MailServerAddress.ToString(),
//            ConfigurationSettingName.MailServerPort.ToString(),
//            ConfigurationSettingName.ServerEmailAddress.ToString(),
//            ConfigurationSettingName.ServerEmailPassword.ToString(),
//            ConfigurationSettingName.ServerEmailFromUserName.ToString(),
//            ConfigurationSettingName.ServerUseSsl.ToString(),
//            };
//            var data = await _configRepository.GetList().Where(x => generalConfiName.Contains(x.Name)).ToListAsync();
//            return data.Select(x =>
//            {
//                var temp = _mapper.Map<ConfigurationListDto>(x);
//                //if (AppConstant.HidePasswordSetting.Contains(x.Name) && x.Name == ConfigurationSettingName.ServerEmailPassword.ToString())
//                //{
//                //    temp.Value = "";
//                //}

//                return temp;
//            });
//        }

//        public async Task UpdateEmailConfiguration(EmailConfiguration data)
//        {
//            var toBeUpdateData = new List<ConfigurationUpdateDto>() {
//            new ConfigurationUpdateDto()
//            {
//                Name= ConfigurationSettingName.MailServerAddress.ToString(),
//                Value=data.MailServerName,
//            }
//            , new ConfigurationUpdateDto()
//            {
//                Name= ConfigurationSettingName.MailServerPort.ToString(),
//                Value=data.ServerPort.ToString(),
//            }
//            , new ConfigurationUpdateDto()
//            {
//                Name= ConfigurationSettingName.ServerEmailAddress.ToString(),
//                Value=data.EmailAddress,
//            }
//            , new ConfigurationUpdateDto()
//            {
//                Name= ConfigurationSettingName.ServerEmailPassword.ToString(),
//                Value=data.Password,
//            }, new ConfigurationUpdateDto()
//            {
//                Name= ConfigurationSettingName.ServerEmailFromUserName.ToString(),
//                Value=data.FromUserName,
//            }, new ConfigurationUpdateDto()
//            {
//                Name= ConfigurationSettingName.ServerUseSsl.ToString(),
//                Value=data.UseSsl.ToString(),
//            }
//            };
//            await UpdateConfig(toBeUpdateData);
//        }



        
        
//    }
//}
