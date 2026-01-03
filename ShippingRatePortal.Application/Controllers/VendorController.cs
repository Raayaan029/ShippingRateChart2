using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShippingRatePortal.Application.Services.Interface;
using ShippingRatePortal.Application.Dto;
using ShippingRatePortal.Application.Services;
using Microsoft.AspNetCore.Identity;
using ShippingRatePortal.Application.Filters;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace ShippingRatePortal.Application.Controllers
{
    /// <summary>
    /// Controller for managing vendors
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Require authentication for all endpoints
    public class VendorController : ControllerBase
    {
        private readonly IVendorService _vendorService;
        private readonly AuthService _authService;

        /// <summary>
        /// Constructor - Injects vendor service
        /// </summary>
        /// <param name="vendorService">Vendor service interface</param>
        /// <param name="authService">Auth service </param>
        public VendorController(IVendorService vendorService, AuthService authService)
        {
            _vendorService = vendorService;
            _authService = authService;
        }

        /// <summary>
        /// Retrieves all vendors with their basic information
        /// </summary>
        /// <returns>List of all vendors with shipping rate count and user details</returns>
        /// <response code="200">Returns the list of vendors</response>
        /// <response code="403">Forbidden - Only SuperAdmin can view all vendors</response>
        /// <response code="500">Internal server error occurred</response>
        // GET: api/Vendor
        [HttpGet]
        [RequireSuperAdmin] // Only SuperAdmin can see all vendors
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<VendorDto>>> GetAllVendors()
        {
            // Call service to get all vendors
            var response = await _vendorService.GetAllVendorsAsync();

            // Check if operation was successful
            if (!response.Success)
            {
                return StatusCode(500, new { response });
            }

            return Ok(response);
        }

        /// <summary>
        /// Retrieves a specific vendor by their ID with full details including shipping rates
        /// </summary>
        /// <param name="id">Vendor ID</param>
        /// <returns>Vendor details with associated shipping rates</returns>
        /// <response code="200">Returns the vendor details</response>
        /// <response code="403">Forbidden - Can only access own vendor profile</response>
        /// <response code="404">Vendor not found</response>
        /// <response code="500">Internal server error occurred</response>
        // GET: api/Vendor/{id}
        [HttpGet("{id}")]
        [RequireRole("SuperAdmin", "Vendor")] // SuperAdmin and Vendors can access
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<VendorDetailDto>> GetVendorById(int id)
        {
            // Check if vendor is trying to access another vendor's data
            if (!IsSuperAdmin() && !IsCurrentUserVendor(id))
            {
                return Forbid("You can only access your own vendor profile.");
            }

            // Call service to get vendor by ID
            var response = await _vendorService.GetVendorByIdAsync(id);

            // Check if operation was successful
            if (!response.Success)
            {
                // Return 404 if vendor not found
                if (response.Message.Contains("not found"))
                {
                    return NotFound(new { response });
                }
                // Return 500 for other errors
                return StatusCode(500, new { response });
            }

            return Ok(response);
        }

        /// <summary>
        /// Retrieves vendor information by their associated user ID
        /// </summary>
        /// <param name="userId">Application User ID</param>
        /// <returns>Vendor details associated with the user</returns>
        /// <response code="200">Returns the vendor details</response>
        /// <response code="403">Forbidden - Only SuperAdmin can access by user ID</response>
        /// <response code="404">Vendor for the user not found</response>
        /// <response code="500">Internal server error occurred</response>
        // GET: api/Vendor/user/{userId}
        [HttpGet("user/{userId}")]
        [RequireSuperAdmin] // Only SuperAdmin can access by user ID
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<VendorDetailDto>> GetVendorByUserId(string userId)
        {
            // Call service to get vendor by user ID
            var response = await _vendorService.GetVendorByUserIdAsync(userId);

            // Check if operation was successful
            if (!response.Success)
            {
                // Return 404 if vendor not found
                if (response.Message.Contains("not found"))
                {
                    return NotFound(new { response });
                }
                // Return 500 for other errors
                return StatusCode(500, new { response });
            }

            return Ok(response);
        }

        /// <summary>
        /// Retrieves the current user's vendor profile
        /// </summary>
        /// <returns>Current user's vendor details</returns>
        /// <response code="200">Returns the vendor details</response>
        /// <response code="404">Vendor profile not found</response>
        /// <response code="500">Internal server error occurred</response>
        // GET: api/Vendor/my-profile
        [HttpGet("my-profile")]
        [RequireVendor] // Only vendors can access their own profile
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<VendorDetailDto>> GetMyVendorProfile()
        {
            var vendorId = GetCurrentUserVendorId();
            if (!vendorId.HasValue)
            {
                return NotFound(new { message = "Vendor profile not found for current user." });
            }

            var response = await _vendorService.GetVendorByIdAsync(vendorId.Value);
            if (!response.Success)
            {
                return NotFound(new { response });
            }

            return Ok(response);
        }

        /// <summary>
        /// Creates a new vendor and registers them as a system user
        /// </summary>
        /// <param name="createVendorDto">Vendor creation data</param>
        /// <returns>Created vendor information</returns>
        /// <response code="201">Vendor created successfully</response>
        /// <response code="400">Invalid data or duplicate contact number</response>
        /// <response code="403">Forbidden - Only SuperAdmin can create vendors</response>
        /// <response code="500">Internal server error occurred</response>
        // POST: api/Vendor
        [HttpPost]
        [RequireSuperAdmin] // Only SuperAdmin can create vendors
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<VendorDto>> CreateVendor([FromBody] CreateVendorDto createVendorDto)
        {
            // Validate model state
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // Call service to create vendor
                var response = await _vendorService.CreateVendorAsync(createVendorDto);

                if (!response.Success)
                {
                    if (response.Message.Contains("already exists"))
                        return BadRequest(new { response });

                    return StatusCode(500, new { response });
                }

                // Register the vendor as a system user
                var vendorUserDto = new VendorCreateAuthDto
                {
                    Username = createVendorDto.Email,
                    Password = createVendorDto.Password,
                    ConfirmPassword = createVendorDto.ConfirmPassword,
                    Roles = new List<IdentityRole>() // assign Vendor role
                };

                var userCreated = await _authService.RegisterVendor(vendorUserDto, response.Data.Id);

                // Optional: you could check if userCreated is false and handle it

                // Return 201 Created with location header
                return CreatedAtAction(nameof(GetVendorById), new { id = response.Data.Id }, response);
            }
            catch (Exception ex)
            {
                // Log exception if needed
                return StatusCode(500, new { message = "An error occurred while creating the vendor", error = ex.Message });
            }
        }

        /// <summary>
        /// Updates an existing vendor's information
        /// </summary>
        /// <param name="id">Vendor ID to update</param>
        /// <param name="updateVendorDto">Updated vendor data</param>
        /// <returns>Updated vendor information</returns>
        /// <response code="200">Vendor updated successfully</response>
        /// <response code="400">Invalid data or duplicate contact number</response>
        /// <response code="403">Forbidden - Can only update own vendor profile</response>
        /// <response code="404">Vendor not found</response>
        /// <response code="500">Internal server error occurred</response>
        // PUT: api/Vendor/{id}
        [HttpPut("{id}")]
        [RequireRole("SuperAdmin", "Vendor")] // SuperAdmin and Vendors can update
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<VendorDto>> UpdateVendor(int id, [FromBody] UpdateVendorDto updateVendorDto)
        {
            // Check if vendor is trying to update another vendor's data
            if (!IsSuperAdmin() && !IsCurrentUserVendor(id))
            {
                return Forbid("You can only update your own vendor profile.");
            }

            // Validate model state
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Call service to update vendor
            var response = await _vendorService.UpdateVendorAsync(id, updateVendorDto);

            // Check if operation was successful
            if (!response.Success)
            {
                // Return 404 if vendor not found
                if (response.Message.Contains("not found"))
                {
                    return NotFound(new { response });
                }
                // Return 400 if contact number already in use
                if (response.Message.Contains("already in use"))
                {
                    return BadRequest(new { response });
                }
                // Return 500 for other errors
                return StatusCode(500, new { response });
            }

            return Ok(response);
        }

        /// <summary>
        /// Deletes a vendor if they have no associated shipping rates
        /// </summary>
        /// <param name="id">Vendor ID to delete</param>
        /// <returns>Success message</returns>
        /// <response code="200">Vendor deleted successfully</response>
        /// <response code="400">Cannot delete - vendor has shipping rates</response>
        /// <response code="403">Forbidden - Only SuperAdmin can delete vendors</response>
        /// <response code="404">Vendor not found</response>
        /// <response code="500">Internal server error occurred</response>
        // DELETE: api/Vendor/{id}
        [HttpDelete("{id}")]
        [RequireSuperAdmin] // Only SuperAdmin can delete vendors
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> DeleteVendor(int id)
        {
            // Call service to delete vendor
            var response = await _vendorService.DeleteVendorAsync(id);

            // Check if operation was successful
            if (!response.Success)
            {
                // Return 404 if vendor not found
                if (response.Message.Contains("not found"))
                {
                    return NotFound(new { response });
                }
                // Return 400 if vendor has shipping rates (cannot delete)
                if (response.Message.Contains("Cannot delete"))
                {
                    return BadRequest(new { response});
                }
                // Return 500 for other errors
                return StatusCode(500, new { response });
            }

            return Ok(new { response });
        }

        /// <summary>
        /// Retrieves all shipping rates provided by a specific vendor
        /// </summary>
        /// <param name="id">Vendor ID</param>
        /// <returns>List of shipping rates provided by the vendor</returns>
        /// <response code="200">Returns the list of shipping rates</response>
        /// <response code="403">Forbidden - Can only access own vendor's shipping rates</response>
        /// <response code="404">Vendor not found</response>
        /// <response code="500">Internal server error occurred</response>
        // GET: api/Vendor/{id}/shipping-rates
        [HttpGet("{id}/shipping-rates")]
        [RequireRole("SuperAdmin", "Vendor")] // SuperAdmin and Vendors can access
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<ShippingRateBasicDto>>> GetVendorShippingRates(int id)
        {
            // Check if vendor is trying to access another vendor's shipping rates
            if (!IsSuperAdmin() && !IsCurrentUserVendor(id))
            {
                return Forbid("You can only access your own vendor's shipping rates.");
            }

            // Call service to get vendor's shipping rates
            var response = await _vendorService.GetVendorShippingRatesAsync(id);

            // Check if operation was successful
            if (!response.Success)
            {
                // Return 404 if vendor not found
                if (response.Message.Contains("not found"))
                {
                    return NotFound(new { response });
                }
                // Return 500 for other errors
                return StatusCode(500, new { response });
            }

            return Ok(response);
        }

        /// <summary>
        /// Searches for vendors by name and/or contact number
        /// </summary>
        /// <param name="name">Vendor name to search (optional)</param>
        /// <param name="contactNo">Contact number to search (optional)</param>
        /// <returns>List of vendors matching the search criteria</returns>
        /// <response code="200">Returns the list of matching vendors</response>
        /// <response code="403">Forbidden - Only SuperAdmin can search vendors</response>
        /// <response code="500">Internal server error occurred</response>
        // GET: api/Vendor/search?name={name}&contactNo={contactNo}
        [HttpGet("search")]
        [RequireSuperAdmin] // Only SuperAdmin can search vendors
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<VendorDto>>> SearchVendors(
            [FromQuery] string? name = null,
            [FromQuery] string? contactNo = null)
        {
            // Call service to search vendors
            var response = await _vendorService.SearchVendorsAsync(name, contactNo);

            // Check if operation was successful
            if (!response.Success)
            {
                return StatusCode(500, new { response });
            }

            return Ok(response);
        }

        #region Helper Methods

        private bool IsSuperAdmin()
        {
            var rolesClaim = User.FindFirst(ClaimTypes.Role)?.Value;
            if (string.IsNullOrEmpty(rolesClaim)) return false;

            var userRoles = rolesClaim.Split(',').Select(r => r.Trim()).ToList();
            return userRoles.Any(role => string.Equals(role, "SuperAdmin", StringComparison.OrdinalIgnoreCase));
        }

        private bool IsVendor()
        {
            var rolesClaim = User.FindFirst(ClaimTypes.Role)?.Value;
            if (string.IsNullOrEmpty(rolesClaim)) return false;

            var userRoles = rolesClaim.Split(',').Select(r => r.Trim()).ToList();
            return userRoles.Any(role => string.Equals(role, "Vendor", StringComparison.OrdinalIgnoreCase));
        }

        private int? GetCurrentUserVendorId()
        {
            var vendorIdClaim = User.FindFirst("VendorId")?.Value;
            if (int.TryParse(vendorIdClaim, out int vendorId))
            {
                return vendorId;
            }
            return null;
        }

        private bool IsCurrentUserVendor(int vendorId)
        {
            var currentUserVendorId = GetCurrentUserVendorId();
            return currentUserVendorId.HasValue && currentUserVendorId.Value == vendorId;
        }

        private ActionResult Forbid(string message)
        {
            return StatusCode(403, new { message });
        }

        #endregion
    }
}