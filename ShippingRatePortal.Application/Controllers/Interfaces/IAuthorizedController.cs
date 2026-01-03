using BaseAppSettings.Helper;
using Microsoft.AspNetCore.Mvc;
using ShippingRatePortal.Application.Dto;

namespace ShippingRatePortal.Application.Controllers.Interfaces
{
    public interface IAuthorizedController
    {
        SystemInfoForSession2 CurrentUser { get; }
        string UserName { get; }
        List<string> UserRoles { get; }
        int? VendorId { get; }
        bool IsSuperAdmin { get; }
        bool IsVendor { get; }
        bool IsGeneralUser { get; }

        bool HasRole(string role);
        bool HasAnyRole(params string[] roles);
        bool HasAllRoles(params string[] roles);
    }
}