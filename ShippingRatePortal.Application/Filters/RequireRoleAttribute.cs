using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace ShippingRatePortal.Application.Filters
{
    public class RequireRoleAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string[] _roles;

        public RequireRoleAttribute(params string[] roles)
        {
            _roles = roles;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            // Check authentication
            if (!context.HttpContext.User.Identity.IsAuthenticated)
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            // Get roles from claims
            var rolesClaim = context.HttpContext.User.FindFirst(ClaimTypes.Role)?.Value;
            if (string.IsNullOrEmpty(rolesClaim))
            {
                context.Result = new ForbidResult();
                return;
            }

            var userRoles = rolesClaim.Split(',').Select(r => r.Trim()).ToList();

            // Check if user has any required role
            bool hasRequiredRole = _roles.Any(requiredRole =>
                userRoles.Any(userRole =>
                    string.Equals(userRole, requiredRole, StringComparison.OrdinalIgnoreCase)));

            if (!hasRequiredRole)
            {
                context.Result = new JsonResult(new
                {
                    message = $"Access denied. Required roles: {string.Join(", ", _roles)}"
                })
                {
                    StatusCode = 403
                };
            }
        }
    }

    // Specific role attributes
    public class RequireSuperAdminAttribute : RequireRoleAttribute
    {
        public RequireSuperAdminAttribute() : base("SuperAdmin") { }
    }

    public class RequireVendorAttribute : RequireRoleAttribute
    {
        public RequireVendorAttribute() : base("Vendor") { }
    }

    public class RequireVendorOrSuperAdminAttribute : RequireRoleAttribute
    {
        public RequireVendorOrSuperAdminAttribute() : base("Vendor", "SuperAdmin") { }
    }

    public class RequireGeneralUserAttribute : RequireRoleAttribute
    {
        public RequireGeneralUserAttribute() : base("GeneralUser") { }
    }
}