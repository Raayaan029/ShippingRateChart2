using System.Collections.Generic;
using System.Threading.Tasks;
using ShippingRatePortal.Application.Dto;

namespace ShippingRatePortal.Application.Services.Interface
{
    public interface IRoleService
    {
        Task<IEnumerable<RoleDto>> GetAllRolesAsync();
        Task<RoleDto> GetRoleByIdAsync(string id);
        Task<RoleDto> GetRoleByNameAsync(string roleName);
        Task<(bool Succeeded, string Message, RoleDto Role)> CreateRoleAsync(CreateRoleDto dto);
        Task<(bool Succeeded, string Message, RoleDto Role)> UpdateRoleAsync(string id, UpdateRoleDto dto);
        Task<(bool Succeeded, string Message)> DeleteRoleAsync(string id);
        Task<(bool Succeeded, string Message, IEnumerable<string> UserIds)> GetUsersInRoleAsync(string roleName);
    }
}
