using BaseAppSettings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Web;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Microsoft.SqlServer.Server;
using ShippingRatePortal.Application.Dto;
using ShippingRatePortal.Application.Services;
using ShippingRatePortal.Data.Entities;
using ShippingRatePortal.Data.Repository;
using ShippingRatePortal.Services.EmailServices;
using ShippingRatePortal.Application.Filters;

namespace ShippingRatePortal.Application.Controllers
{

    [Route("api/auth")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "Bearer")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly IAuthRepository _authRepository;
        private readonly IEmailService _emailService;
        private readonly IAspNetUserOTPRepository _userOTPRepository;

        private ILogger<AuthController> _logger;

        public AuthController(AuthService authService,
            IAspNetUserOTPRepository aspNetUserOTPRepository,
            IEmailService emailService,
            ILogger<AuthController> logger,
            IAuthRepository authRepository
            )
        {
            _authService = authService;
            _emailService = emailService;
            _userOTPRepository = aspNetUserOTPRepository;
            _logger = logger;
            _authRepository = authRepository;
        }

        public class GoogleAuthRequest
        {
            public string Token { get; set; }
        }

        private (string FirstName, string LastName) GetFirstAndLastName(string username)
        {
            var nameParts = username.Split(' ');

            string firstName = nameParts[0];
            string lastName = nameParts.Length > 1 ? nameParts[1] : "";

            return (firstName, lastName);
        }

        [HttpPost]
        [Route("change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto2 changePasswordDto)
        {
            try
            {
                if (changePasswordDto.NewPassword != changePasswordDto.ConfirmPassword)
                {
                    return BadRequest("New password and confirm password do not match");
                }

                await _authService.ChangePassword2(changePasswordDto);
                return Ok("Password changed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error changing password: {ex.DetailErrorLog()}", ex);
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("admin-change-password")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> AdminChangePassword(AdminChangePasswordDto adminChangePasswordDto)
        {
            try
            {
                if (adminChangePasswordDto.NewPassword != adminChangePasswordDto.ConfirmPassword)
                {
                    return BadRequest("New password and confirm password do not match");
                }

                await _authService.AdminChangePassword(adminChangePasswordDto);
                return Ok("Password changed successfully by admin");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error changing password by admin: {ex.DetailErrorLog()}", ex);
                return BadRequest(ex.Message);
            }
        }


        [HttpPost]
        [AllowAnonymous]
        [Route("login")]
        public async Task<IActionResult> Login(LoginDto model)
        {
            try
            {
                var result = await _authService.LoginUser(model);
                var resultType = result.GetType();
                var accessToken = resultType.GetProperty("AccessToken")?.GetValue(result) as string;
                var expiresIn = (int)resultType.GetProperty("ExpiresIn")?.GetValue(result);

                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTime.UtcNow.AddMilliseconds(expiresIn)
                };

                // Set the cookie
                Response.Cookies.Append("accessToken", accessToken, cookieOptions);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while Logging in with Credentials email : {model.Email} and Password: {model.Password}: {ex.DetailErrorLog()}", ex);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        

        //[HttpPost]
        //[AllowAnonymous]
        //[Route("loginVendor")]
        //public async Task<IActionResult> LoginVendor(LoginDto model)
        //{
        //    try
        //    {
        //        var result = await _authService.LoginUserVendor(model);
        //        return Ok(result);
        //    }
        //    catch (Exception ex)

        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        //    }
        //}


        [HttpGet, Route("roles")]
        public IActionResult GetRolesForAdmin()
        {
            try
            {
                var data = _authService.GetAdminRoles();
                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError($"error while getting roles of Logged in user : {ex.DetailErrorLog()}", ex);
                return BadRequest(ex.Message);
            }
        }


        [HttpGet]
        [AllowAnonymous]
        [Route("/api/user-confirmation")]
        public async Task<IActionResult> ConfirmUser(string userId, string token)
        {
            try
            {
                await _authService.ConfirmUser(userId, (token));

                return Ok("Email has been verified");
            }
            catch (Exception ex)

            {
                _logger.LogError($"Error Confirming the user with token {token}: {ex.DetailErrorLog()}", ex);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("/api/validate-token")]
        public async Task<IActionResult> ValidateToken(string auth_token)
        {
            try
            {
                await _authService.ValidateToken(auth_token);

                return Ok(true);
            }
            catch (Exception ex)

            {
                _logger.LogError($"Error Confirming the user with token {auth_token}: {ex.DetailErrorLog()}", ex);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        //[HttpGet]
        //[AllowAnonymous]
        //[Route("/api/verifyEmail")]
        //public async Task<IActionResult> verifyEmail(int userId)
        //{
        //    try
        //    {
        //        //bool result = await _authService.ValidateOTP(email, OTP);

        //        await _authService.UpdateAllEmailsAsync();
        //        return Ok("Updated !!!");

        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"Error Calidating OTP sent to email: {ex.DetailErrorLog()}", ex);
        //        return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        //    }
        //}

        [HttpGet]
        [AllowAnonymous]
        [Route("/api/validate-otp")]
        public async Task<IActionResult> ValidateOTP(string email, string OTP)
        {
            try
            {
                bool result = await _authService.ValidateOTP(email, OTP);
                if (result == true)
                {
                    await _authService.UpdateIsEmailUsed(email);
                    return Ok(result);
                }

                return BadRequest("Invalid OTP");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error Calidating OTP sent to email  {email}: {ex.DetailErrorLog()}", ex);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        

        /*[HttpGet]
        [AllowAnonymous]
        [Route("/api/validate-otp/{customerId}")]
        public async Task<IActionResult> ValidateOTP(int customerId, string OTP)
        {
            try
            {
                bool result = await _authService.ValidateOTP(customerId, OTP);
                if (result == true)
                {
                    await _customerService.UpdateIsEmailVerified(customerId);
                    return Ok(result);
                }

                return BadRequest("Invalid OTP");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }*/

        //[HttpPost]
        //[Route("/api/test-email-confirmation")]
        //public async Task<IActionResult> TestEmailConfirmation(string email)
        //{
        //    try
        //    {
        //       var data= await _authService.TestEmailConfirmation(email);
        //        await _emailService.SendMessage(new Model.EmailModel()
        //        {
        //            Content = Request.Scheme + "://" + Request.Host + $"/api/user-confirmation?userId={data.Item1.Id}&token={Uri.EscapeDataString(data.Item2)}",
        //            Subject = "Confirmation",
        //            ToAddress = email,
        //            ToName="rrr"
        //        }) ;
        //        return Ok("Email has been confirmed");
        //    }
        //    catch (Exception ex)

        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        //    }
        //}

        [Route("logout")]
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            try
            {
                await _authService.Logout();
                return Ok("Logout successful!");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while logging out: {ex.DetailErrorLog()}", ex);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /*[Route("[action]")]
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> TestSendGrid()
        {
            dynamic emailInfo = new
            {
                ToAddress = "abisheksuwal1@gmail.com",
                ToName = "Test User",
                Subject = "Sending with Twilio SendGrid is Fun",
                PlainTextContent = "and easy to do anywhere, even with C#",
                HtmlContent = "<strong>and easy to do anywhere, even with C#</strong>"
            };

            SendEmailService.SendMail(emailInfo);
            return Ok("send");
        }*/

        [Route("register-admin")]
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> RegisterAdmin(RegisterAdminDto registerDto)
        {
            try
            {
                var user = await _authService.RegisterAdmin(registerDto);
                return Ok(user.UserName);
            }
            catch (Exception ex)

            {
                _logger.LogError($"Error Registering Admin for username {registerDto.Username}: {ex.DetailErrorLog()}", ex);
                return BadRequest(ex.Message);
            }
        }



        [RequireSuperAdmin]
        [Route("get-users")]
        [HttpGet]
        public async Task<IActionResult> GetAdminLists()
        {
            try
            {
                var users = await _authService.GetAllUsersWithRolesExceptSuperAdmin();
                return Ok(users);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting Admin Lists: {ex.DetailErrorLog()}", ex);

                return BadRequest(ex.Message);
            }
        }

        [Route("get-user/{userId}")]
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetUserById(string userId)
        {
            try
            {
                var user = await _authService.GetUserById(userId);

                if (user != null)
                {
                    return Ok(user);
                }
                else
                {
                    return NotFound($"User with ID {userId} not found");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error Getting User of UserId {userId}: {ex.DetailErrorLog()}", ex);
                return BadRequest(ex.Message);
            }
        }

        [HttpPut, Route("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateAdminDto adminDto)
        {
            try
            {
                var updatedData = await _authService.UpdateAdmin(id, adminDto);
                return Ok(updatedData);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error Updating User of Username {adminDto.Username}: {ex.DetailErrorLog()}", ex);
                return BadRequest($"Failed to Update Admin. {ex.Message}");
            }
        }

        [HttpDelete, Route("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                await _authService.DeleteUserById(id);
                return Ok("Data has been Deleted");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error Deleting User of UserId {id}: {ex.DetailErrorLog()}", ex);
                return BadRequest($"Failed to delete data. {ex.Message}");
            }
        }

        //[Route("register")]
        //[HttpPost]
        //[AllowAnonymous]
        //public async Task<IActionResult> RegisterUser(RegisterCustomer registerDto)
        //{
        //    try
        //    {
        //        var data = await _authService.RegisterCustomer(registerDto);

        //        var url = AppSettings.GeneralAppConfig.EmailVerification;
        //        //var url = $"{baseUrl}/{data.Item2.Id}";

        //        var user = await _authRepository.GetUserByUsername(registerDto.Username);
        //        if (user is null)
        //        {
        //            throw new Exception("User doesnt exists");
        //        }

        //        return Ok(user.UserName);
        //    }
        //    catch (Exception ex)

        //    {
        //        return BadRequest(ex.Message);
        //    }
        //}

        

        //[Route("me")]
        //[HttpPost]
        //public async Task<IActionResult> GetMyDetails()
        //{
        //    try
        //    {

        //        //var data = await _authService.GetMyDetails();
        //        //return Ok(data);
        //        return Ok();
        //    }
        //    catch (Exception ex)

        //    {
        //        return BadRequest(ex.Message);
        //    }
        //}

    }
}
