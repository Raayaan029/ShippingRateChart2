using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using ShippingRatePortal.Application.Dto;
using ShippingRatePortal.Data.Repository.Interface;
using ShippingRatePortal.Data.Entities;
using ShippingRatePortal.Application.Services.Interface;

namespace ShippingRatePortal.Application.Services.AuthServices
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;

        public RoleService(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<IEnumerable<RoleDto>> GetAllRolesAsync()
        {
            var roles = await _roleRepository.GetAllRolesAsync();
            return roles.Select(r => new RoleDto
            {
                Id = r.Id,
                Name = r.Name,
                NormalizedName = r.NormalizedName,
                ConcurrencyStamp = r.ConcurrencyStamp
            });
        }

        public async Task<RoleDto> GetRoleByIdAsync(string id)
        {
            var role = await _roleRepository.GetRoleByIdAsync(id);
            if (role == null) return null;

            return new RoleDto
            {
                Id = role.Id,
                Name = role.Name,
                NormalizedName = role.NormalizedName,
                ConcurrencyStamp = role.ConcurrencyStamp
            };
        }

        public async Task<RoleDto> GetRoleByNameAsync(string roleName)
        {
            var role = await _roleRepository.GetRoleByNameAsync(roleName);
            if (role == null) return null;

            return new RoleDto
            {
                Id = role.Id,
                Name = role.Name,
                NormalizedName = role.NormalizedName,
                ConcurrencyStamp = role.ConcurrencyStamp
            };
        }

        public async Task<(bool Succeeded, string Message, RoleDto Role)> CreateRoleAsync(CreateRoleDto dto)
        {
            var exists = await _roleRepository.RoleExistsAsync(dto.Name);
            if (exists)
                return (false, $"Role '{dto.Name}' already exists.", null);

            var role = new ApplicationUserRole(dto.Name);
            var result = await _roleRepository.CreateRoleAsync(role);

            if (!result.Succeeded)
                return (false, string.Join(", ", result.Errors.Select(e => e.Description)), null);

            return (true, "Role created successfully.", new RoleDto
            {
                Id = role.Id,
                Name = role.Name,
                NormalizedName = role.NormalizedName,
                ConcurrencyStamp = role.ConcurrencyStamp
            });
        }

        public async Task<(bool Succeeded, string Message, RoleDto Role)> UpdateRoleAsync(string id, UpdateRoleDto dto)
        {
            var role = await _roleRepository.GetRoleByIdAsync(id);
            if (role == null)
                return (false, $"Role with ID '{id}' not found.", null);

            var existingRole = await _roleRepository.GetRoleByNameAsync(dto.Name);
            if (existingRole != null && existingRole.Id != id)
                return (false, $"Role name '{dto.Name}' is already taken.", null);

            role.Name = dto.Name;
            var result = await _roleRepository.UpdateRoleAsync(role);

            if (!result.Succeeded)
                return (false, string.Join(", ", result.Errors.Select(e => e.Description)), null);

            return (true, "Role updated successfully.", new RoleDto
            {
                Id = role.Id,
                Name = role.Name,
                NormalizedName = role.NormalizedName,
                ConcurrencyStamp = role.ConcurrencyStamp
            });
        }

        public async Task<(bool Succeeded, string Message)> DeleteRoleAsync(string id)
        {
            var role = await _roleRepository.GetRoleByIdAsync(id);
            if (role == null)
                return (false, $"Role with ID '{id}' not found.");

            var users = await _roleRepository.GetUsersInRoleAsync(role.Name);
            if (users.Any())
                return (false, $"Cannot delete role '{role.Name}' because it is assigned to {users.Count} user(s).");

            var result = await _roleRepository.DeleteRoleAsync(role);
            if (!result.Succeeded)
                return (false, string.Join(", ", result.Errors.Select(e => e.Description)));

            return (true, $"Role '{role.Name}' deleted successfully.");
        }

        public async Task<(bool Succeeded, string Message, IEnumerable<string> UserIds)> GetUsersInRoleAsync(string roleName)
        {
            var exists = await _roleRepository.RoleExistsAsync(roleName);
            if (!exists)
                return (false, $"Role '{roleName}' not found.", null);

            var users = await _roleRepository.GetUsersInRoleAsync(roleName);
            var userIds = users.Select(u => u.Id);

            return (true, "Users fetched successfully.", userIds);
        }
    }
}
