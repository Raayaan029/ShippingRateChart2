using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ShippingRatePortal.Application.Controllers.Interfaces;
using ShippingRatePortal.Application.Dto;
using BaseAppSettings.Helper;

namespace ShippingRatePortal.Application.Controllers
{
    [ApiController]
    public abstract class AuthorizedController : ControllerBase, IAuthorizedController
    {
        private SystemInfoForSession2 _currentUser;

        public SystemInfoForSession2 CurrentUser
        {
            get
            {
                if (_currentUser == null)
                {
                    _currentUser = ExtractUserFromClaims();
                }
                return _currentUser;
            }
        }

        public string UserName => CurrentUser.UserName;
        public List<string> UserRoles => CurrentUser.Roles;
        public int? VendorId => CurrentUser.VendorId;
        public bool IsSuperAdmin => CurrentUser.IsSuperAdmin;
        public bool IsVendor => CurrentUser.IsVendor;
        public bool IsGeneralUser => CurrentUser.IsGeneralUser;

        private SystemInfoForSession2 ExtractUserFromClaims()
        {
            var user = new SystemInfoForSession2
            {
                UserName = User.Identity?.Name ?? string.Empty,
                UserCode = User.FindFirst("UserCode")?.Value ?? string.Empty,
                FullName = User.FindFirst("FullName")?.Value ?? string.Empty,
                ProfilePic = User.FindFirst("ProfilePic")?.Value ?? string.Empty,
                UserType = User.FindFirst("UserType")?.Value ?? string.Empty,
                IsSuperAdmin = bool.Parse(User.FindFirst("IsSuperAdmin")?.Value ?? "false"),
                IsVendor = bool.Parse(User.FindFirst("IsVendor")?.Value ?? "false"),
                IsGeneralUser = bool.Parse(User.FindFirst("IsGeneralUser")?.Value ?? "false")
            };

            // Parse VendorId
            if (int.TryParse(User.FindFirst("VendorId")?.Value, out int vendorId))
            {
                user.VendorId = vendorId;
            }

            // Parse roles
            var rolesClaim = User.FindFirst(ClaimTypes.Role)?.Value;
            if (!string.IsNullOrEmpty(rolesClaim))
            {
                user.Roles = rolesClaim.Split(',').Select(r => r.Trim()).ToList();
            }

            return user;
        }

        public bool HasRole(string role)
        {
            return UserRoles.Contains(role, StringComparer.OrdinalIgnoreCase);
        }

        public bool HasAnyRole(params string[] roles)
        {
            return UserRoles.Any(userRole =>
                roles.Any(requiredRole =>
                    string.Equals(userRole, requiredRole, StringComparison.OrdinalIgnoreCase)));
        }

        public bool HasAllRoles(params string[] roles)
        {
            return roles.All(requiredRole =>
                UserRoles.Any(userRole =>
                    string.Equals(userRole, requiredRole, StringComparison.OrdinalIgnoreCase)));
        }

        protected IActionResult Forbidden(string message = "Access denied")
        {
            return StatusCode(403, new { message });
        }

        protected IActionResult UnauthorizedAccess(string message = "Unauthorized access")
        {
            return StatusCode(401, new { message });
        }

        protected bool IsCurrentUser(string userName)
        {
            return string.Equals(UserName, userName, StringComparison.OrdinalIgnoreCase);
        }
    }
}