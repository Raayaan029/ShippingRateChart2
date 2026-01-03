using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShippingRatePortal.Application.Dto;
using ShippingRatePortal.Application.Services.Interface;

namespace ShippingRatePortal.Application.Controllers
{
    /// <summary>
    /// Controller responsible for managing application roles and their associated users.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController : ControllerBase
    {
        private readonly IRoleService _roleService;

        /// <summary>
        /// Initializes a new instance of the <see cref="RolesController"/> class.
        /// </summary>
        /// <param name="roleService">Service layer interface for role management operations.</param>
        public RolesController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        /// <summary>
        /// Retrieves all roles available in the system.
        /// </summary>
        /// <returns>A list of all roles.</returns>
        /// <response code="200">Returns a list of roles.</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
            => Ok(await _roleService.GetAllRolesAsync());

        /// <summary>
        /// Retrieves a specific role by its unique ID.
        /// </summary>
        /// <param name="id">The unique identifier of the role.</param>
        /// <returns>Role details if found.</returns>
        /// <response code="200">Returns the requested role.</response>
        /// <response code="404">If the role is not found.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(string id)
        {
            var role = await _roleService.GetRoleByIdAsync(id);
            if (role == null) return NotFound(new { message = $"Role with ID '{id}' not found." });
            return Ok(role);
        }

        /// <summary>
        /// Creates a new role in the system.
        /// </summary>
        /// <param name="dto">The role creation data transfer object.</param>
        /// <returns>The created role with its details.</returns>
        /// <response code="201">Returns the newly created role.</response>
        /// <response code="400">If the role already exists or validation fails.</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create(CreateRoleDto dto)
        {
            var (ok, msg, role) = await _roleService.CreateRoleAsync(dto);
            if (!ok) return BadRequest(new { message = msg });
            return CreatedAtAction(nameof(GetById), new { id = role.Id }, role);
        }

        /// <summary>
        /// Updates an existing role’s name.
        /// </summary>
        /// <param name="id">The unique identifier of the role to update.</param>
        /// <param name="dto">The updated role data transfer object.</param>
        /// <returns>The updated role details.</returns>
        /// <response code="200">Returns the updated role.</response>
        /// <response code="400">If the update fails or the name already exists.</response>
        /// <response code="404">If the role is not found.</response>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(string id, UpdateRoleDto dto)
        {
            var (ok, msg, role) = await _roleService.UpdateRoleAsync(id, dto);
            if (!ok) return BadRequest(new { message = msg });
            return Ok(role);
        }

        /// <summary>
        /// Deletes a role from the system.
        /// </summary>
        /// <param name="id">The unique identifier of the role to delete.</param>
        /// <returns>A message indicating the result of the deletion.</returns>
        /// <response code="200">If the role was deleted successfully.</response>
        /// <response code="400">If the role cannot be deleted because users are assigned to it.</response>
        /// <response code="404">If the role is not found.</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(string id)
        {
            var (ok, msg) = await _roleService.DeleteRoleAsync(id);
            if (!ok) return BadRequest(new { message = msg });
            return Ok(new { message = msg });
        }

        /// <summary>
        /// Retrieves all users assigned to a specific role.
        /// </summary>
        /// <param name="roleName">The name of the role.</param>
        /// <returns>A list of user IDs assigned to the role.</returns>
        /// <response code="200">Returns users belonging to the role.</response>
        /// <response code="404">If the role is not found.</response>
        [HttpGet("{roleName}/users")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetUsersInRole(string roleName)
        {
            var (ok, msg, users) = await _roleService.GetUsersInRoleAsync(roleName);
            if (!ok) return NotFound(new { message = msg });
            return Ok(new { roleName, users });
        }
    }
}
