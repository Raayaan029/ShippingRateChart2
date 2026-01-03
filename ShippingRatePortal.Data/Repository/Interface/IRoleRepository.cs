using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using ShippingRatePortal.Data.Entities;

namespace ShippingRatePortal.Data.Repository.Interface
{
    public interface IRoleRepository
    {
        Task<IEnumerable<ApplicationUserRole>> GetAllRolesAsync();
        Task<ApplicationUserRole> GetRoleByIdAsync(string id);
        Task<ApplicationUserRole> GetRoleByNameAsync(string roleName);
        Task<IdentityResult> CreateRoleAsync(ApplicationUserRole role);
        Task<IdentityResult> UpdateRoleAsync(ApplicationUserRole role);
        Task<IdentityResult> DeleteRoleAsync(ApplicationUserRole role);
        Task<bool> RoleExistsAsync(string roleName);
        Task<IList<ApplicationUser>> GetUsersInRoleAsync(string roleName);
    }
}