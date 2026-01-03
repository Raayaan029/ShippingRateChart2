using BaseAppSettings;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShippingRatePortal.Data.Entities;
using BaseAppSettings.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BaseAppSettings.Utility.Enum;

namespace ShippingRatePortal.Data.Repository
{
    public interface IAuthRepository
    {
        Task<bool> Login(string username, string password);

        Task ChangePassword2(ApplicationUser user, string oldPassword, string newPassword);
        Task<string> GetResetPasswordToken(ApplicationUser user);
        Task ResetPassword(ApplicationUser user, string password);
        //Task ResetPassword(ApplicationUser user, string token, string password);
        Task Logout();
        Task<string> Register(ApplicationUser user, string password);
        Task<ApplicationUser> Update(ApplicationUser user);
        Task<ApplicationUser> GetUserById(string userId);
        Task<List<string>> GetRolesByUserName(string userName);
        Task<IList<string>> GetRolesByUserId(string userId);
        Task ChangePassword(ApplicationUser user, string oldPassword, string newPassword);

        Task<string> GenerateConfirmationLink(ApplicationUser user);

        Task ConfirmUserConfirmationLink(ApplicationUser user, string token);

        IQueryable<ApplicationUser> GetAllUsers();
        //IQueryable<ApplicationUser> GetAllBranchUsers(int BranchId);
        IQueryable<ApplicationUser> GetAllUsersExceptCustomer();
        IQueryable<ApplicationUserRole> GetAllRoles();
        Task<ApplicationUser?> GetUserByUsername(string username);
        Task<ApplicationUser?> GetUserByEmailAddress(string emailAddress);

        Task<bool> AddUserToRole(ApplicationUser user, string role);
        Task<bool> RemoveAllRoles(ApplicationUser user);
        Task<bool> DeleteUserById(string userId);

    }
    public class AuthRepository : IAuthRepository
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext authDbContext;
        private readonly RoleManager<ApplicationUserRole> _roleManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        public AuthRepository(UserManager<ApplicationUser> userManager, AppDbContext authDbContext, RoleManager<ApplicationUserRole> roleManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            this.authDbContext = authDbContext;
            _roleManager = roleManager;
            _signInManager = signInManager;
        }
        public async Task<string> Register(ApplicationUser user, string password)
        {
            var result = await _userManager.CreateAsync(user, password: password);
            if (!result.Succeeded)
            {
                throw new Exception(result.Errors.FirstOrDefault()?.Description);
            }
            return user.Id;
        }

        public async Task<bool> Login(string userName, string password)
        {
            SignInResult result = await _signInManager.PasswordSignInAsync(userName, password, true, false);
            //if (result.Succeeded)

            //{
            //    return true;
            //}
            return result.Succeeded;
        }
        public async Task Logout()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<ApplicationUser> GetUserById(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
            {
                throw new Exception("Invalid User");
            }
            return user;
        }
        public async Task<List<string>> GetRolesByUserName(string userName)
        {
            var user = await GetUserByUsername(userName);
            var result = await _userManager.GetRolesAsync(user);
            return result.ToList();
        }

        public async Task<IList<string>> GetRolesByUserId(string userId)
        {
            ApplicationUser user = await GetUserById(userId);

            if (user == null)
            {
                // Handle the case when the user is not found
                return null;
            }

            IList<string> roles = await _userManager.GetRolesAsync(user);

            return roles;
        }

        public async Task<string> CreateRole(string roleName)
        {
            IdentityResult result = await _roleManager.CreateAsync(new ApplicationUserRole()
            {
                Name = $"{roleName}",
                ConcurrencyStamp = new Guid().ToString(),
                NormalizedName = roleName.ToString(),
            });
            if (!result.Succeeded)
            {
                throw new Exception(result.Errors.FirstOrDefault()?.Description);
            }

            return roleName;
        }


        //public async Task UnRegisterUser(UnRegisterVm unRegisterVm)

        //{
        //    string userName = GeneralUtility.GetUsernameFromClaim(_httpContextAccessor);


        //    if (string.CompareOrdinal(userName, unRegisterVm.UserName) == 0)
        //    {
        //        throw new Exception($"Log out to unregister {unRegisterVm.UserName}");
        //    }

        //    ApplicationUser ApplicationUser = await _userManager.FindByNameAsync(unRegisterVm.UserName);
        //    if (ApplicationUser is null) throw new Exception("Invalid user");
        //    var roleForUser = await _userManager.GetRolesAsync(ApplicationUser);
        //    var logins = await _userManager.GetLoginsAsync(ApplicationUser);


        //    if (logins.Any())
        //    {
        //        foreach (var login in logins.ToList())
        //        {
        //            IdentityResult removeLoginResult = await _userManager.RemoveLoginAsync(user: ApplicationUser, login.LoginProvider, login.ProviderKey);
        //            if (!removeLoginResult.Succeeded)
        //            {
        //                throw new Exception(removeLoginResult.Errors.FirstOrDefault()?.Description);
        //            }
        //        }
        //    }

        //    if (roleForUser.Any())
        //    {
        //        foreach (var item in roleForUser.ToList())
        //        {
        //            IdentityResult result = await _userManager.RemoveFromRoleAsync(ApplicationUser, item);
        //            if (!result.Succeeded)
        //            {
        //                throw new Exception(result.Errors.FirstOrDefault()?.Description);
        //            }
        //        }
        //    }
        //    var conn = _connectionFactory.GetSqlConnection(_appDbContext);
        //    var query = @"DELETE * from [MenuAspNetUser] WHERE [AspNetUserId] = @UserId;
        //                DELETE * from [[AspNetUserRoles]] WHERE [UserId] = @UserId;
        //                ";
        //    var param = new DynamicParameters();
        //    param.Add("UserId", ApplicationUser.Id);
        //    await conn.ExecuteAsync(query, param, commandType: CommandType.Text);

        //    await _userManager.DeleteAsync(user: ApplicationUser);
        //}
        public async Task ChangePassword(ApplicationUser user, string oldPassword, string newPassword)
        {

            IdentityResult identityResult = await _userManager.ChangePasswordAsync(user: user,
               oldPassword, newPassword);

            if (!identityResult.Succeeded)
            {
                throw new Exception(identityResult.Errors.FirstOrDefault()?.Description);
            }

        }
        public IQueryable<ApplicationUser> GetAllUsers()
        {
            return _userManager.Users;

        }
        public IQueryable<ApplicationUser> GetAllUsersExceptCustomer()
        {
            return _userManager.Users
                .Where(u => u.UserType != EnumUserType.GeneralUser);
        }
        
        public IQueryable<ApplicationUserRole> GetAllRoles()
        {
            return _roleManager.Roles;
        }
        public async Task<string> GetUserIdByUserName(string username)
        {
            var user = await GetUserByUsername(username);
            return user!.Id;
        }
        public async Task<ApplicationUser?> GetUserByUsername(string username)
        {
            return await _userManager.FindByNameAsync(username);
        }

        public async Task<bool> AddUserToRole(ApplicationUser user, string role)
        {
            //var roless = _roleManager.Roles.ToList();
            //var _t = await GetUserById(user.Id);
            IdentityResult? addUserToRole = await _userManager.AddToRoleAsync(user, role);
            if (!addUserToRole?.Succeeded ?? true)
            {
                throw new Exception(addUserToRole.Errors.FirstOrDefault()?.Description);
            }
            return addUserToRole.Succeeded;
        }

        public async Task<string> GetResetPasswordToken(ApplicationUser user)
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            return token;


        }

        /*public async Task ResetPassword(ApplicationUser user, string token, string password)
        {
            var result = await _userManager.ResetPasswordAsync(user, token, password);
            if (!result?.Succeeded ?? true)
            {
                throw new Exception(result.Errors.FirstOrDefault()?.Description);
            }
        }*/

        public async Task ResetPassword(ApplicationUser user, string password)
        {

            await _userManager.RemovePasswordAsync(user);
            await _userManager.AddPasswordAsync(user, password);
            /*var result = await _userManager.ResetPasswordAsync(user,token, password);
            if (!result?.Succeeded ?? true)
            {
                throw new Exception(result.Errors.FirstOrDefault()?.Description);
            }*/
        }

        public async Task<ApplicationUser?> GetUserByEmailAddress(string emailAddress)
        {
            var data = await _userManager.FindByEmailAsync(emailAddress);
            return data;
        }

        public async Task ChangePassword2(ApplicationUser user, string oldPassword, string newPassword)
        {
            IdentityResult identityResult = await _userManager.ChangePasswordAsync(user: user,
               oldPassword, newPassword);

            if (!identityResult.Succeeded)
            {
                throw new Exception(identityResult.Errors.FirstOrDefault()?.Description);
            }
        }
        public async Task<string> GenerateConfirmationLink(ApplicationUser user)
        {
            var data = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            if (data is null)
                throw new Exception();
            return data;
        }

        public async Task ConfirmUserConfirmationLink(ApplicationUser user, string token)
        {
            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (!result?.Succeeded ?? true)
            {
                throw new Exception(result.Errors.FirstOrDefault()?.Description);
            }
        }

        public async Task<ApplicationUser> Update(ApplicationUser user)
        {
            try
            {
                // Update the user entity in the UserManager
                var result = await _userManager.UpdateAsync(user);

                // Check if the update was successful
                if (!result.Succeeded)
                {
                    // If the update fails, throw an exception with the first error description
                    throw new Exception(result.Errors.FirstOrDefault()?.Description);
                }

                // Return the updated user
                return user;
            }
            catch (Exception ex)
            {
                // If an exception occurs during the update, throw a new exception with details
                throw new Exception($"Failed to update user. {ex.Message}", ex);
            }
        }

        /*public async Task<bool> DeleteUserById(string userId)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);

                if (user is null)
                {
                    throw new Exception("User not found");
                }
                var result = await _userManager.DeleteAsync(user);

                if (!result.Succeeded)
                {
                    throw new Exception(result.Errors.FirstOrDefault()?.Description);
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to delete user. {ex.DetailErrorLog()}", ex);
            }
        }*/

        public async Task<bool> DeleteUserById(string userId)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);

                if (user is null)
                {
                    throw new Exception("User not found");
                }

                //var relatedCustomers = authDbContext.Customers.Where(c => c.AccountEmailAddress == user.Email);

                //var userCustomerAssociations = authDbContext.AspNetUserCustomerAssociations
                                                        //.Where(assoc => assoc.CustomerId == relatedCustomers.Select(c => c.Id).FirstOrDefault());

                //authDbContext.AspNetUserCustomerAssociations.RemoveRange(userCustomerAssociations);

                //authDbContext.Customers.RemoveRange(relatedCustomers);

                var result = await _userManager.DeleteAsync(user);

                if (!result.Succeeded)
                {
                    throw new Exception(result.Errors.FirstOrDefault()?.Description);
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to delete user. {ex.Message}", ex);
            }
        }


        public async Task<bool> RemoveAllRoles(ApplicationUser user)
        {
            // Get the current roles for the user
            var userRoles = await _userManager.GetRolesAsync(user);

            // Remove the user from each role
            foreach (var role in userRoles)
            {
                var removeRoleResult = await _userManager.RemoveFromRoleAsync(user, role);

                // Check if removal from the role was successful
                if (!removeRoleResult.Succeeded)
                {
                    throw new Exception($"Failed to remove user from role '{role}': {removeRoleResult.Errors.FirstOrDefault()?.Description}");
                }
            }

            return true;
        }

        //public async Task VerifyEmailConfirm(string userId, string code)
        //{
        //    ApplicationUser user = await GetUserById(userId);

        //    var token = await GetToken(code);
        //    if (DateTime.Compare(token.CreatedDate.AddDays(1), GeneralUtility.GetCurrentDateTime()) < 0 || token.IsTokenBlackListed)
        //    {
        //        throw new Exception("Token has already been expired");
        //    }

        //    IdentityResult result = await _userManager.ConfirmEmailAsync(user, code);

        //    if (!result.Succeeded)
        //    {
        //        throw new Exception(result.Errors.FirstOrDefault()?.Description);
        //    }

        //    token.IsTokenBlackListed = true;
        //    token.ModifiedDate = GeneralUtility.GetCurrentDateTime();
        //    await _appDbContext.SaveChangesAsync();

        //}
        //public async Task<Token> GetToken(string token)
        //{
        //    var data = await _appDbContext.Tokens.FirstOrDefaultAsync(x => x.TokenUrl == token);
        //    return data;

        //}

        //public async Task<string> ForgotPassword(string username)
        //{
        //    if (string.IsNullOrEmpty(username))
        //    {
        //        throw new Exception("Username is required");
        //    }

        //    ApplicationUser user = await GetUserName(username);

        //    string token = await _userManager.GeneratePasswordResetTokenAsync(user);

        //    if (string.IsNullOrEmpty(token))
        //    {
        //        throw new Exception("Something went wrong. Try again later");
        //    }
        //    return token;
        //}

        //public async Task<(string username, Token token)> VerifyPasswordResetToken(string userId, string code)
        //{
        //    ApplicationUser user = await GetUserById(userId);
        //    var token = await GetToken(code);
        //    return (username: user.UserName, token);
        //}

        //public async Task<ApplicationUser> FindByEmail(string email)
        //{
        //    var user = await _userManager.FindByEmailAsync(email);
        //    if (user is null)
        //    {
        //        throw new Exception("Invalid User");
        //    }

        //    return user;
        //}


        //public async Task InsertToken(Token token)
        //{
        //    token.CreatedDate = GeneralUtility.GetCurrentDateTime();
        //    await _appDbContext.Tokens.AddAsync(token);
        //    await _appDbContext.SaveChangesAsync();
        //}

        //public async Task BlackListTokens(string userId, string token)
        //{
        //    await using var conn = _connectionFactory.GetSqlConnection(_appDbContext);
        //    const string query =
        //        "UPDATE Tokens SET IsTokenBlackListed = 1 WHERE UserId = @UserId AND [Type] = 'verify-email' AND TokenUrl <> @Token";
        //    var param = new DynamicParameters();
        //    param.Add("@Token", token);
        //    param.Add("@UserId", userId);
        //    await conn.ExecuteAsync(query, param, commandType: CommandType.Text);
        //}

        //public async Task<string> GetProviderName(string userId)
        //{
        //    await using var conn = _connectionFactory.GetSqlConnection(_appDbContext);
        //    const string query =
        //        "SELECT anut.LoginProvider FROM [AspNetUserLogins] anut WHERE anut.UserId = @UserId";
        //    var param = new DynamicParameters();
        //    param.Add("@UserId", userId);
        //    return await conn.QueryFirstOrDefaultAsync<string>(query, param, commandType: CommandType.Text);
        //}

        //public async Task BlackListToken(string token, string userId)
        //{
        //    await using var conn = _connectionFactory.GetSqlConnection(_appDbContext);
        //    const string query = "UPDATE Tokens SET IsTokenBlackListed = 1  WHERE TokenUrl = @TokenUrl";
        //    var param = new DynamicParameters();
        //    param.Add("@TokenUrl", token);
        //    await conn.ExecuteAsync(query, param, commandType: CommandType.Text);
        //}

        //public async Task<ApplicationUser> RegisterAdmin(RegisterAdminVm model)
        //{

        //    using TransactionScope trans = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
        //    {
        //        try
        //        {
        //            ApplicationUser user = await _userManager.FindByEmailAsync(model.Username);
        //            if (user is not null)
        //            {
        //                throw new Exception("User with same email address already exists, Please use different email address");
        //            }
        //            string role = "Admin";

        //            var toRegister = new ApplicationUser()
        //            {
        //                UserName = model.Username,
        //                Name = model.Name,
        //                Email = model.Username,
        //                PhoneNumber = model.PhoneNumber ?? ""
        //            };
        //            var result = await _userManager.CreateAsync(toRegister, model.Password);

        //            if (!result.Succeeded)
        //            {
        //                throw new Exception(result.Errors.FirstOrDefault()?.Description);
        //            }

        //            user = await _userManager.FindByNameAsync(model.Username);
        //            if (user is null)
        //            {
        //                throw new Exception("Invalid user");
        //            }

        //            IdentityResult addUserToRole = await _userManager.AddToRoleAsync(user, role);
        //            if (!addUserToRole.Succeeded)
        //            {
        //                throw new Exception(addUserToRole.Errors.FirstOrDefault()?.Description);
        //            }
        //            await using var conn = _connectionFactory.GetSqlConnection(_dbContext);
        //            string query = @"SELECT Id FROM AccessLevel WHERE Name = @Name";
        //            var param = new DynamicParameters();
        //            param.Add("@Name", role);
        //            int accessLevelId = await conn.QueryFirstOrDefaultAsync<int>(query, param, commandType: CommandType.Text);
        //            query = @"INSERT INTO MenuAspNetUser(AspNetUserId, MenuId)
        //            SELECT @userId, mal.MenuId FROM MenuAccessLevel mal WHERE mal.AccessLevelId = @AccessLevelId";
        //            param = new DynamicParameters();
        //            param.Add("@AccessLevelId", accessLevelId);
        //            param.Add("@userId", user.Id);
        //            await conn.ExecuteAsync(query, param, commandType: CommandType.Text);

        //            var value = await _userManager.AddLoginAsync(user, new UserLoginInfo("Email", user.Id, user.Name));
        //            if (!value.Succeeded)
        //            {
        //                throw new Exception(value.Errors.FirstOrDefault()?.Description);
        //            }
        //            trans.Complete();
        //            return user;
        //        }
        //        catch (Exception e)
        //        {
        //            trans.Dispose();
        //            throw new Exception(e.Message);
        //        }
        //    }
        //}



        //public async Task<string> GetRoleNameById(string id)
        //{
        //    return await _appDbContext.AspNetRoles.Where(x => x.Id == id).Select(x => x.Name).FirstOrDefaultAsync();

        //}
    }


}
