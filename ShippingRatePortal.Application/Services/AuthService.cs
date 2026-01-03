using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Transactions;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Security.Principal;
using BaseAppSettings;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using Microsoft.AspNetCore.Http.HttpResults;
using static System.Net.WebRequestMethods;
using static System.Net.Mime.MediaTypeNames;
using static BaseAppSettings.Utility.Enum;
using ShippingRatePortal.Application.Dto;
using ShippingRatePortal.Application.Model;
using ShippingRatePortal.Application.Utility;
using ShippingRatePortal.Data.Entities;
using ShippingRatePortal.Data.Repository;

using ShippingRatePortal.Services.EmailServices;
using BaseAppSettings.Helper;

namespace ShippingRatePortal.Application.Services
{
    public class AuthService
    {
        private readonly JwtModel _jwtModel;
        private readonly IAuthRepository _authRepository;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _accessor;
        private readonly IEmailService _emailService;
        private readonly IConfigRepository _configRepository;
        private readonly RoleManager<ApplicationUserRole> _roleManager;
        private readonly AspNetUserOTPService _aspNetUserOTPService;
        private readonly IAspNetUserOTPRepository _aspNetUserOTPRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        public AuthService(
            IAuthRepository authRepository,
            JwtModel jwtModel,
            IMapper mapper,
            IHttpContextAccessor accessor,
            IEmailService emailService,
            IConfigRepository configRepository,
            RoleManager<ApplicationUserRole> roleManager,
            AspNetUserOTPService aspNetUserOTPService,
            IAspNetUserOTPRepository aspNetUserOTPRepository,
            UserManager<ApplicationUser> userManager
            )
        {
            _authRepository = authRepository;
            _jwtModel = jwtModel;
            _mapper = mapper;
            _accessor = accessor;
            _emailService = emailService;
            _configRepository = configRepository;
            _roleManager = roleManager;
            _aspNetUserOTPService = aspNetUserOTPService;
            _aspNetUserOTPRepository = aspNetUserOTPRepository;
            _userManager = userManager;
        }
        public async Task<Object> LoginUser(LoginDto loginDto)
        {
            ApplicationUser? user = await _authRepository.GetUserByEmailAddress(loginDto.Email);
            if (user is null)
            {
                //throw new Exception($"User with username {loginDto.Username} doesnt exists");
                throw new Exception("User name or password in incorrect");
            }
            
            var status = await _authRepository.Login(user.UserName, loginDto.Password);
            if (!status)
            {

                throw new Exception("User name or password in incorrect");
            }

            var userRoles = await _authRepository.GetRolesByUserName(user.UserName);

            if (userRoles.Contains("Customer"))
            {
                //throw new Exception("Access denied. User is not a admin.");
                throw new Exception("User name or password in incorrect");
            }
            // Determine UserType based on roles
            EnumUserType userType = DetermineUserType(userRoles.ToList());
            // Get user information first to populate SystemInfoForSession
            dynamic? loggedInUser = await GetUserInformation(user.UserName);
            if (loggedInUser == null)
                throw new Exception("Cannot Log in, Please try again");

            // Create SystemInfoForSession
            var systemInfo = new SystemInfoForSession
            {
                UserCode = user.UserName,
                FullName = loggedInUser.Username, 
                ProfilePic = loggedInUser.ProfilePic, 
                VendorId = loggedInUser.VendorId, 
                UserType = userType
            };

            var token = await GenerateJwtToken(user,systemInfo);

            if (loggedInUser == null) throw new Exception("Cannnot Log in, Please try again");
            return new
            {
                UserName = user.UserName!,
                AccessToken = token,
                ExpiresIn = Convert.ToInt32(_jwtModel.JwtExpireDays) * 24 * 1000,
                User = loggedInUser
            };
        }
        public async Task ChangePassword2(ChangePasswordDto2 changePasswordDto)
        {
            var userName = GeneralUtility.GetCurrentUserName(_accessor);
            if (string.IsNullOrEmpty(userName))
            {
                throw new Exception("User not found");
            }

            var user = await _authRepository.GetUserByUsername(userName);
            if (user is null)
            {
                throw new Exception("User not found");
            }

            // Verify current password
            var isCurrentPasswordValid = await _authRepository.Login(userName, changePasswordDto.CurrentPassword);
            if (!isCurrentPasswordValid)
            {
                throw new Exception("Current password is incorrect");
            }

            // Change password
            await _authRepository.ChangePassword(user, changePasswordDto.CurrentPassword, changePasswordDto.NewPassword);
        }

        public async Task AdminChangePassword(AdminChangePasswordDto adminChangePasswordDto)
        {
            // Check if current user is SuperAdmin
            var currentUserName = GeneralUtility.GetCurrentUserName(_accessor);
            var currentUserRoles = await _authRepository.GetRolesByUserName(currentUserName);

            if (!currentUserRoles.Contains("SuperAdmin"))
            {
                throw new Exception("Only SuperAdmin can change passwords for other users");
            }

            var user = await _authRepository.GetUserById(adminChangePasswordDto.UserId);
            if (user is null)
            {
                throw new Exception("User not found");
            }

            // For SuperAdmin, reset password without requiring current password
            await _authRepository.ResetPassword(user, adminChangePasswordDto.NewPassword);
        }


        private EnumUserType DetermineUserType(List<string> roles)
        {
            return roles switch
            {
                var r when r.Contains("SuperAdmin") => EnumUserType.SuperAdmin,
                var r when r.Contains("Vendor") => EnumUserType.Vendor,
                _ => EnumUserType.GeneralUser
            };
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        

        
        public List<ApplicationUserRole> GetAdminRoles()
        {
            var data = _roleManager.Roles.Where(x => x.Name != "SuperAdmin" && x.Name != "Customer").ToList();
            //var data = _roleManager.Roles.ToList();
            return data;
        }
        public async Task ConfirmUser(string userId, string token)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
            {
                throw new Exception("Error, Cannot verify user");
            }
            var user = await _authRepository.GetUserById(userId);
            if (user is null)
                throw new Exception("Error, Cannot verify user");
            await _authRepository.ConfirmUserConfirmationLink(user, token);
        }

        public async Task<Tuple<ApplicationUser, string>> TestEmailConfirmation(string email)
        {
            var user = await _authRepository.GetUserByEmailAddress(email);
            var token = await _authRepository.GenerateConfirmationLink(user);
            return new Tuple<ApplicationUser, string>(user, token);

        }


        public async Task Logout()
        {
            await _authRepository.Logout();
            //todo maybe remove something from database
        }

        //public async Task ResetPassword(ResetPassV2Dto dto)
        //{
        //    if (dto.Password != dto.ConfirmPassword)
        //    {
        //        throw new Exception("Password and confirm password do not match");
        //    }
        //    var user = await _authRepository.GetUserByEmailAddress(dto.EmailAddress);
        //    if (user is null)
        //    {
        //        throw new Exception("User doesnt exists");
        //    }

        //    /*var storedOTP = _aspNetUserOTPRepository.GetList(false)
        //        .Where(x => x.Email == dto.EmailAddress)
        //        .Select(x => x.OTP)
        //        .FirstOrDefault();*/

        //    var userOTPData = _aspNetUserOTPRepository.GetList(false)
        //        .Where(x => x.Email == dto.EmailAddress)
        //        .FirstOrDefault();

        //    // Compare the provided OTP with the stored OTP
        //    if (userOTPData.OTP != dto.OTP)
        //    {
        //        throw new Exception("Invalid OTP");
        //    }

        //    if (userOTPData.IsAlreadyUsed)
        //    {
        //        throw new Exception("OTP already used");
        //    }

        //    if (userOTPData.ExiryDate < DateTime.UtcNow)
        //    {
        //        throw new Exception("The OTP has expired. Please request a new OTP.");
        //    }

        //    try
        //    {
        //        //await _authRepository.ResetPassword(user!, dto.Token, dto.Password);

        //        await _authRepository.ResetPassword(user!, dto.Password);

        //        AspNetUserOTP? existingUser = _aspNetUserOTPRepository
        //        .GetByUserEmail(user.Email)
        //        .FirstOrDefault();
        //        if (existingUser != null)
        //        {
        //            existingUser.IsAlreadyUsed = true;
        //            await _aspNetUserOTPRepository.Update(existingUser);
        //        }

        //        await AddResetPassworEmailInfo(user.Email, user.UserName);
        //    }
        //    catch (Exception ex)
        //    {
        //        // Handle password reset exception
        //        // Log the error, notify the user, or take appropriate action
        //        throw new Exception("Failed to reset password", ex);
        //    }
        //}

        //public async Task<bool> ProcessForgotPassword(string email)
        //{
        //    try
        //    {
        //        var user = await _authRepository.GetUserByEmailAddress(email);
        //        if (user == null)
        //        {
        //            throw new Exception("User doesnt exists");
        //        }

        //        var otp = GenerateOTP();

        //        var userOTPData = _aspNetUserOTPRepository.GetList(false)
        //            .Where(x => x.Email == email)
        //            .FirstOrDefault();

        //        if (userOTPData != null)
        //        {
        //            userOTPData.OTP = otp;
        //            userOTPData.IsAlreadyUsed = false;
        //            userOTPData.ModifiedDate = GeneralUtility.GetCurrentDateTime();
        //            userOTPData.ExiryDate = DateTime.UtcNow.AddMinutes(5);

        //            await _aspNetUserOTPRepository.Update(userOTPData);
        //        }

        //        await AddForgetPasswordEmailInfo(email, otp);

        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }
        //}
        public async Task<ApplicationUser> RegisterAdmin(RegisterAdminDto model)
        {
            if (model.Password != model.ConfirmPassword)
            {
                throw new Exception("Password and confirm password do not match");
            }

            using TransactionScope trans = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            try
            {
                ApplicationUser? user = await _authRepository.GetUserByUsername(model.Username);

                if (user is not null)
                {
                    throw new Exception("User with the same email address already exists. Please use a different email address");
                }

                var toRegister = new ApplicationUser()
                {
                    UserName = model.Username,
                    Email = model.Username,
                };

                var result = await _authRepository.Register(toRegister, model.Password);
                user = await _authRepository.GetUserById(result);

                foreach (var role in model.Roles)
                {
                    await _authRepository.AddUserToRole(user, role.Name);
                }

                trans.Complete();
                return user;
            }
            catch (Exception e)
            {
                throw;
            }
            finally
            {
                trans.Dispose();
            }
        }


        /// <summary>
        /// NOTE: This method has been added specifically to handle registration of Vendors
        /// with linked ApplicationUser and roles in this project setup. 
        /// It is project-specific and can be removed or refactored in other applications if not needed.
        /// </summary>
        public async Task<bool> RegisterVendor(VendorCreateAuthDto model, int VendorId)
        {
            if (model.Password != model.ConfirmPassword)
            {
                throw new Exception("Password and confirm password do not match");
            }

            using TransactionScope trans = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            try
            {
                ApplicationUser? user = await _authRepository.GetUserByUsername(model.Username);

                if (user is not null)
                {
                    throw new Exception("User with the same email address already exists. Please use a different email address");
                }

                var toRegister = new ApplicationUser()
                {
                    UserName = model.Username,
                    Email = model.Username,
                    vendorId = VendorId,
                    UserType = EnumUserType.Vendor,
                };
                bool Completed = false;
                var result = await _authRepository.Register(toRegister, model.Password);
                user = await _authRepository.GetUserById(result);
                await _authRepository.AddUserToRole(user, "Vendor");
                if (user != null)
                {
                    Completed = true;
                }
                trans.Complete();
                return Completed;
            }
            catch (Exception e)
            {
                throw;
            }
            finally
            {
                trans.Dispose();
            }
        }
        public async Task<UserDto> GetUserById(string userId)
        {
            try
            {
                var user = await _authRepository.GetUserById(userId);
                if (user != null)
                {
                    var roles = await _authRepository.GetRolesByUserName(user.UserName);

                    if (!roles.Contains("Customer"))
                    {
                        return new UserDto
                        {
                            User = MapToAuthOnlyDto(user, roles.ToList()),
                            Roles = roles.ToList()
                        };
                    }
                }
                return null;
            }
            catch (Exception)
            {
                throw;
            }
        }


        public async Task<ApplicationUser> UpdateAdmin(string id, UpdateAdminDto model)
        {
            using TransactionScope trans = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            try
            {
                //check if the user is superAdmin (must be superAdmin)
                var userName = GeneralUtility.GetCurrentUserName(_accessor);

                var roles = await _authRepository.GetRolesByUserName(userName);
                if (!roles.Contains("SuperAdmin"))
                {
                    throw new Exception("user must be superadmin to make changes");
                }


                ApplicationUser existingAdmin = await _authRepository.GetUserById(id);

                if (existingAdmin is null)
                {
                    throw new Exception("Admin not found");
                }

                existingAdmin.UserName = model.Username;

                var result = await _authRepository.Update(existingAdmin);

                if (result is null)
                {
                    throw new Exception("Failed to update admin");
                }

                await _authRepository.RemoveAllRoles(existingAdmin);

                foreach (var role in model.Roles)
                {
                    await _authRepository.AddUserToRole(existingAdmin, role.Name);
                }

                trans.Complete();
                return result;
            }
            catch (Exception e)
            {
                throw new Exception($"Failed to update admin. {e.Message}", e);
            }
            finally
            {
                trans.Dispose();
            }
        }

        public class ApplicationUserDto
        {
            public string Id { get; set; }
            public string UserName { get; set; }
            public string Email { get; set; }
        }



        public async Task<bool> DeleteUserById(string userId)
        {
            try
            {
                //check if the user is superAdmin (must be superAdmin)
                var userName = GeneralUtility.GetCurrentUserName(_accessor);

                var roles = await _authRepository.GetRolesByUserName(userName);
                if (!roles.Contains("SuperAdmin"))
                {
                    throw new Exception("user must be superadmin to make changes");
                }

                var user = await _authRepository.GetUserById(userId);

                if (user is null)
                {
                    throw new Exception("User not found");
                }

                var result = await _authRepository.DeleteUserById(userId);

                if (!result)
                {
                    throw new Exception("Failed to delete user");
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to delete user. {ex.Message}", ex);
            }
        }
        public class UserWithRolesDto
        {
            public AuthOnlyDto User { get; set; }
            public List<string> Roles { get; set; }
        }
        public async Task<IEnumerable<UserWithRolesDto>> GetAllUsersWithRolesExceptSuperAdmin()
        {
            try
            {
                var users = await _authRepository.GetAllUsers().ToListAsync();
                var usersWithRoles = new List<UserWithRolesDto>();

                foreach (var user in users)
                {
                    var roles = await _authRepository.GetRolesByUserName(user.UserName);
                    if (!roles.Contains("SuperAdmin"))
                    {
                        usersWithRoles.Add(new UserWithRolesDto
                        {
                            User = MapToAuthOnlyDto(user, roles.ToList()),
                            Roles = roles.ToList()
                        });
                    }
                }
                return usersWithRoles;
            }
            catch (Exception)
            {
                throw;
            }
        }
        //public async Task<IEnumerable<UserWithRolesDto>> GetAllBranchUsersWithRolesExceptCustomer(int? BranchId)
        //{
        //    try
        //    {
        //        var users = await _authRepository.GetAllUsersExceptCustomer()
        //            .ToListAsync();

        //        if (BranchId.HasValue)
        //        {
        //            users = users.Where(x => x.UserBranches.Any(pb => pb.BranchId == BranchId.Value)).ToList();
        //        }

        //        var usersWithRoles = new List<UserWithRolesDto>();

        //        foreach (var user in users)
        //        {
        //            var roles = await _authRepository.GetRolesByUserName(user.UserName);

        //            usersWithRoles.Add(new UserWithRolesDto
        //            {
        //                User = MapToAuthOnlyDto(user, roles.ToList()),
        //                Roles = roles.ToList()
        //            });
        //        }

        //        return usersWithRoles;
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        private AuthOnlyDto MapToAuthOnlyDto(ApplicationUser user, List<string> roles)
        {
            if (user == null)
            {
                return null;
            }

            return new AuthOnlyDto
            {
                Id = user.Id,
                UserName = user.UserName,
                NormalizedUserName = user.NormalizedUserName,
                Email = user.Email,
                NormalizedEmail = user.NormalizedEmail,
                EmailConfirmed = user.EmailConfirmed,
                PhoneNumber = user.PhoneNumber,
                PhoneNumberConfirmed = user.PhoneNumberConfirmed,
                TwoFactorEnabled = user.TwoFactorEnabled,
                LockoutEnd = user.LockoutEnd,
                LockoutEnabled = user.LockoutEnabled,
                AccessFailedCount = user.AccessFailedCount,
                UserType = user.UserType,
                Roles = roles ?? new List<string>()
            };
        }

        

        private static string GenerateOTP()
        {
            Random random = new Random();
            int otp = random.Next(100000, 999999);
            return otp.ToString();
        }
        
        

        

        

        
        private async Task mapAndAddUserOTP(ApplicationUser user, string recentOTP)
        {
            var newAspNetUserOTP = new AspNetUserOTP
            {
                UserName = user.UserName,
                Email = user.Email,
                OTP = recentOTP,
                CreatedBy = "admin",
                IsAlreadyUsed = false,
                ExiryDate = DateTime.UtcNow.AddMinutes(5)
            };

            await _aspNetUserOTPRepository.Add(newAspNetUserOTP);
        }

        
      


        

        /*public async Task<dynamic> GetMyDetails()
        {
            var userName = GeneralUtility.GetCurrentUserName(_accessor);
            *//*dynamic? loggedInUser = await GetUserInformation(userName);
            return loggedInUser;*//*
        }*/

        private async Task<dynamic> GetUserInformation(string userName)
        {
            var roles = await _authRepository.GetRolesByUserName(userName);
            var user = await _authRepository.GetUserByUsername(userName);
            if (user == null) throw new Exception("Cannot find user");
            dynamic? userDto;

            /*if (roles.Any(x => x == Roles.Customer.ToString()))
            {
                var customer = await _customerRepository.GetByUserId(user.Id)
                    .Include(x => x.HearAboutUs)
                    .Include(x => x.AspNetUserCustomerAssociations).ThenInclude(x => x.CustomerType)
                    .Include(x => x.Country).Include(x => x.User).FirstAsync();
                //var customerType = _userCustomerAssociationRepository.GetByCustomerId(customer.Id).Include(x => x.CustomerType);
                var mappedCustomer = _mapper.Map<CustomerDto>(customer);
                var customerType = customer.AspNetUserCustomerAssociations.FirstOrDefault()?.CustomerType;
                mappedCustomer.CustomerType = customerType == null ? null : _mapper.Map<CustomerTypeListDto>(customerType);
                mappedCustomer.HeadAboutUsName = customer.HearAboutUs.Name;
                mappedCustomer.PhoneNumber = customer.User.PhoneNumber ?? "";
                mappedCustomer.EmailAddress = customer.User.Email ?? "";
                mappedCustomer.CountryName = customer.Country.Name;
                mappedCustomer.Username = customer.User.UserName!;
                mappedCustomer.QuickBookId = customer.QuickBookId;
                mappedCustomer.IsSystemVerified = customer.IsSystemVerified;
                //mappedCustomer.CustomerType = _mapper.Map<CustomerTypeListDto>(await customerType.Select(x => x.CustomerType).FirstOrDefaultAsync());
                mappedCustomer.Roles = roles;
                userDto = mappedCustomer;
            }
            else*/
            userDto = new
            {
                Email = user.Email,
                Username = user.UserName,
                VendorId = user.vendorId,
                ProfilePic = "",
                PhoneNumber = user.PhoneNumber,
                Roles = roles
            };
            return userDto;
        }

        //private async Task<string> GenerateJwtToken(ApplicationUser user)
        //{

        //    var theRole = await _authRepository.GetRolesByUserName(user.UserName);
        //    var claims = new List<Claim>
        //    {
        //        new Claim(ClaimTypes.Name, user.UserName),
        //        new Claim(ClaimTypes.Role, string.Join(",",theRole)),
        //    };
        //    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtModel.JwtKey));
        //    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        //    var expires = DateTime.Now.AddDays(Convert.ToDouble(_jwtModel.JwtExpireDays));
        //    var token = new JwtSecurityToken(
        //        _jwtModel.JwtIssuer,
        //       _jwtModel.JwtIssuer,
        //        claims,
        //        expires: expires,
        //        signingCredentials: creds
        //    );
        //    return new JwtSecurityTokenHandler().WriteToken(token).ToString();
        //}

        private async Task<string> GenerateJwtToken(ApplicationUser user, SystemInfoForSession systemInfo)
        {
            var theRole = await _authRepository.GetRolesByUserName(user.UserName);

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.UserName),
        new Claim(ClaimTypes.Role, string.Join(",", theRole)),

        // ✅ Custom claims from SystemInfoForSession
        new Claim("UserCode", systemInfo.UserCode ?? string.Empty),
        new Claim("FullName", systemInfo.FullName ?? string.Empty),
        new Claim("ProfilePic", systemInfo.ProfilePic ?? string.Empty),
        new Claim("VendorId", systemInfo.VendorId?.ToString() ?? string.Empty),
        new Claim("UserType", systemInfo.UserType.ToString()),
        new Claim("IsSuperAdmin", systemInfo.IsSuperAdmin.ToString()),
        new Claim("IsVendor", systemInfo.IsVendor.ToString()),
        new Claim("IsGeneralUser", systemInfo.IsGeneralUser.ToString()),


    };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtModel.JwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.Now.AddDays(Convert.ToDouble(_jwtModel.JwtExpireDays));

            var token = new JwtSecurityToken(
                issuer: _jwtModel.JwtIssuer,
                audience: _jwtModel.JwtIssuer,
                claims: claims,
                expires: expires,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }


        public async Task<bool> ValidateToken(string authToken)
        {
            try
            {
                if (string.IsNullOrEmpty(authToken))
                {
                    throw new Exception("Invalid token");
                }
                var tokenHandler = new JwtSecurityTokenHandler();
                var validationParameters = GetValidationParameters();
                SecurityToken validatedToken;
                IPrincipal principal = tokenHandler.ValidateToken(authToken, validationParameters, out validatedToken);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception during token validation: {ex.DetailErrorLog()}");
                return false;
            }
        }

        public async Task<bool> UpdateIsEmailUsed(string email)
        {
            ApplicationUser? user = await _authRepository.GetUserByEmailAddress(email);
            if (user != null)
            {
                user.EmailConfirmed = true;
                await _authRepository.Update(user);
            }

            AspNetUserOTP? existingUser = _aspNetUserOTPRepository
                .GetByUserEmail(email)
                .FirstOrDefault();
            if (existingUser != null)
            {
                existingUser.IsAlreadyUsed = true;
                await _aspNetUserOTPRepository.Update(existingUser);
            }
            return true;
        }

        public async Task<bool> UpdateAllEmailsAsync()
        {
            var users = await _authRepository.GetAllUsers().ToListAsync(); // Ensure GetAllUsers returns IQueryable or IEnumerable
            if (users == null || !users.Any())
                return false;

            foreach (var user in users)
            {
                user.EmailConfirmed = true;
                await _authRepository.Update(user); // Or use a bulk update if available
            }

            return true;
        }


        public async Task<bool> ValidateOTP(string email, string OTP)
        {
            try
            {
                if (string.IsNullOrEmpty(OTP))
                {
                    throw new ArgumentException("Invalid OTP", nameof(OTP));
                }

                /*var customer = _customerRepository.GetById(customerId).FirstOrDefault();
                var customerEmail = customer?.AccountEmailAddress;*/
                var customerEmail = email;

                if (string.IsNullOrEmpty(customerEmail))
                {
                    throw new Exception("Customer email not found");
                }

                var userOTPData = _aspNetUserOTPRepository.GetList(false)
                .Where(x => x.Email == email)
                .FirstOrDefault();

                // Compare the provided OTP with the stored OTP
                if (userOTPData.OTP != OTP)
                {
                    throw new Exception("Invalid OTP");
                }

                /*if (userOTPData.IsAlreadyUsed)
                {
                    throw new Exception("OTP already used");
                }

                if (userOTPData.ExiryDate < DateTime.UtcNow)
                {
                    throw new Exception("The OTP has expired. Please request a new OTP.");
                }*/

                var isOTPValid = _aspNetUserOTPRepository
                    .GetList(false)
                    .Any(x => x.OTP == OTP && x.Email == customerEmail);

                return isOTPValid;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception during token validation: {ex.DetailErrorLog()}");
                return false;
            }
        }

        //public async Task<bool> RegenerateOTP(string email)
        //{
        //    try
        //    {
        //        string recentOtp = AspNetUserOTPService.GenerateOTP();
        //        AspNetUserOTP? existingUserOTP = _aspNetUserOTPRepository
        //            .GetByUserEmail(email)
        //            .FirstOrDefault();
        //        if (existingUserOTP != null)
        //        {
        //            existingUserOTP.OTP = recentOtp;
        //            existingUserOTP.ExiryDate = DateTime.UtcNow.AddMinutes(5);
        //            existingUserOTP.IsAlreadyUsed = false;
        //            await _aspNetUserOTPRepository.Update(existingUserOTP);
        //        }
        //        else
        //        {
        //            throw new Exception("Please try again with valid email.");
        //        }

        //        await AddResendEmailInfo(email, existingUserOTP.OTP);

        //        return true;
        //    }
        //    catch
        //    {
        //        throw;
        //    }
        //}


        private TokenValidationParameters GetValidationParameters()
        {
            return new TokenValidationParameters
            {
                ValidateLifetime = true,
                ValidateAudience = false,
                ValidateIssuer = true,
                ValidIssuer = _jwtModel.JwtIssuer,
                ValidAudience = "",
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtModel.JwtKey))
            };
        }


        
    }
}
