using ShippingRatePortal.Data.Entities;
using Microsoft.AspNetCore.Identity;
using BaseAppSettings.Utility;
using System.ComponentModel.DataAnnotations;
using static BaseAppSettings.Utility.Enum;

namespace ShippingRatePortal.Application.Dto
{
    public class AuthDto
    {
        [Required(AllowEmptyStrings = false)]
        public string Username { get; set; } = null!;
    }
    public class AuthDto2
    {
        [Required(AllowEmptyStrings = false)]
        public string Email { get; set; } = null!;
    }
    public class ChangePasswordDto2
    {
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }
    }

    public class AdminChangePasswordDto
    {
        public string UserId { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }
    }
    public class ForgotPasswordDto
    {
        [Required(AllowEmptyStrings = false)]
        public string EmailAddress { get; set; } = null!;
    }
    public class ResetPasswordDto : ForgotPasswordDto
    {
        [Required(AllowEmptyStrings = false)]
        public string Password { get; set; } = null!;
        [Required(AllowEmptyStrings = false)]
        public string ConfirmPassword { get; set; } = null!;

        [Required(AllowEmptyStrings = false)]
        public string Token { get; set; } = null!;
    }

    public class ResetPassV2Dto
    {
        [Required(AllowEmptyStrings = false)]
        public string Password { get; set; } = null!;
        [Required(AllowEmptyStrings = false)]
        public string ConfirmPassword { get; set; } = null!;
        [Required(AllowEmptyStrings = false)]
        //public string Token { get; set; } = null!;
        //[Required(AllowEmptyStrings = false)]
        public string EmailAddress { get; set; } = null!;
        [Required(AllowEmptyStrings = false)]
        public string OTP { get; set; } = null!;
    }

    public class LoginDto : AuthDto2
    {
        [Required(AllowEmptyStrings = false)]
        public string Password { get; set; } = null!;
    }

    public class RegisterAdminDto : AuthDto
    {
        [Required(AllowEmptyStrings = false)]
        public string Password { get; set; } = null!;
        [Required(AllowEmptyStrings = false)]
        public string ConfirmPassword { get; set; } = null!;
        public List<IdentityRole> Roles { get; set; } = new List<IdentityRole>();
    }
    
    public class RegisterUserDto : AuthDto
    {
        [Required(AllowEmptyStrings = false)]
        public string Password { get; set; } = null!;
        [Required(AllowEmptyStrings = false)]
        public string ConfirmPassword { get; set; } = null!;
        public List<IdentityRole> Roles { get; set; } = new List<IdentityRole>();
    }

    public class UpdateAdminDto : AuthDto
    {
        [Required(AllowEmptyStrings = false)]
        public string Username { get; set; } = null!;
        public List<IdentityRole> Roles { get; set; } = new List<IdentityRole>();
    }
    //public class UpdateBranchUserDto : AuthDto
    //{
    //    public string Email { get; set; } = null!;
    //    public List<IdentityRole> Roles { get; set; } = new List<IdentityRole>();
    //    public List<int> BranchIds { get; set; } = new List<int>();
    //}
    //public class UpdateBranchAdminDto : AuthDto
    //{
    //    [Required(AllowEmptyStrings = false)]
    //    public string Username { get; set; } = null!;
    //    public List<IdentityRole> Roles { get; set; } = new List<IdentityRole>();

    //}

    public class CustomerRegistrationInformationDto
    {

    }


    /// <summary>
    /// Represents a user along with their associated roles.
    /// </summary>
    public class UserDto
    {
        /// <summary>
        /// The basic user details (without sensitive info like password).
        /// </summary>
        public AuthOnlyDto User { get; set; }

        /// <summary>
        /// The list of role names assigned to this user.
        /// </summary>
        public List<string> Roles { get; set; } = new List<string>();
    }

    //public class RegisterCustomer
    //{
    //    [Required(AllowEmptyStrings = false)]
    //    public string Password { get; set; } = null!;

    //    [Required(AllowEmptyStrings = false)]
    //    public string ConfirmPassword { get; set; } = null!;
    //    public string Username { get; set; } = null!;
    //    public string firstName { get; set; } = null!;
    //    public string lastName { get; set; } = null!;
    //    public string Email { get; set; } = null!;
    //    public bool HasAcceptedNewsLetter { get; set; } = false;
    //    //public string Address { get; set; } = null!;
    //    public string PhoneNo { get; set; } = null!;
    //    public string? PhoneNo2 { get; set; }
    //    public bool IsGoogleLogin { get; set; } = false;
    //}

    //public class RegisterVendor
    //{
    //    [Required(AllowEmptyStrings = false)]
    //    public string Password { get; set; } = null!;

    //    [Required(AllowEmptyStrings = false)]
    //    public string ConfirmPassword { get; set; } = null!;
    //    public string Username { get; set; } = null!;
    //    public string Name { get; set; } = null!;
    //    public string Email { get; set; } = null!;
    //    //public string Address { get; set; } = null!;
    //    public string PhoneNo { get; set; } = null!;
    //    public string? PhoneNo2 { get; set; }
    //    public bool IsActive { get; set; }
    //}

    public class ChangePasswordDto
    {
        [Required(AllowEmptyStrings = false)]
        public string OldPassword { get; set; }

        [Required(AllowEmptyStrings = false)]
        public string NewPassword { get; set; }
        [Required(AllowEmptyStrings = false)]
        public string ConfirmPassword { get; set; }
    }
    public class TokenDto
    {
        public string UserName { get; set; }
        public string AccessToken { get; set; }
        public int ExpiresIn { get; set; }

    }
    public class AuthOnlyDto
    {

        public string Id { get; set; }
        public string UserName { get; set; }
        public string NormalizedUserName { get; set; }
        public string Email { get; set; }
        public string NormalizedEmail { get; set; }
        public bool EmailConfirmed { get; set; }
        public string PhoneNumber { get; set; }
        public bool PhoneNumberConfirmed { get; set; }
        public bool TwoFactorEnabled { get; set; }
        public DateTimeOffset? LockoutEnd { get; set; }
        public bool LockoutEnabled { get; set; }
        public int AccessFailedCount { get; set; }
        public EnumUserType UserType { get; set; }
        public List<string> Roles { get; set; }
    }
}
