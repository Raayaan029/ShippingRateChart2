using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShippingRatePortal.Application.Services.Interface;
using ShippingRatePortal.Application.Dto;
using ShippingRatePortal.Application.Filters;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace ShippingRatePortal.Application.Controllers
{
    /// <summary>
    /// Controller for managing shipping rates
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Require authentication for all endpoints
    public class ShippingRateController : ControllerBase
    {
        private readonly IShippingRateService _shippingRateService;

        public ShippingRateController(IShippingRateService shippingRateService)
        {
            _shippingRateService = shippingRateService;
        }

        /// <summary>
        /// Retrieves all shipping rates
        /// </summary>
        /// <returns>List of all shipping rates</returns>
        /// <response code="200">Returns the list of shipping rates</response>
        /// <response code="403">Forbidden - Only SuperAdmin can view all shipping rates</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpGet]
        [RequireSuperAdmin] // Only SuperAdmin can see all shipping rates
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<ShippingRateDto>>> GetAllShippingRates()
        {
            var response = await _shippingRateService.GetAllShippingRatesAsync();
            if (!response.Success)
            {
                return StatusCode(500, new { response });
            }
            return Ok(response);
        }

        /// <summary>
        /// Retrieves a specific shipping rate by ID
        /// </summary>
        /// <param name="id">Shipping rate ID</param>
        /// <returns>Shipping rate details</returns>
        /// <response code="200">Returns the shipping rate details</response>
        /// <response code="403">Forbidden - Can only access own vendor's shipping rates</response>
        /// <response code="404">Shipping rate not found</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpGet("{id}")]
        [RequireRole("SuperAdmin", "Vendor")] // SuperAdmin and Vendors can access
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ShippingRateDetailDto>> GetShippingRateById(int id)
        {
            // Check if vendor is trying to access another vendor's shipping rate
            if (!await CanAccessShippingRate(id))
            {
                return Forbid("You can only access your own vendor's shipping rates.");
            }

            var response = await _shippingRateService.GetShippingRateByIdAsync(id);
            if (!response.Success)
            {
                if (response.Message.Contains("not found"))
                {
                    return NotFound(new { response });
                }
                return StatusCode(500, new { response });
            }
            return Ok(response);
        }

        /// <summary>
        /// Retrieves all shipping rates for a specific vendor
        /// </summary>
        /// <param name="vendorId">Vendor ID</param>
        /// <returns>List of shipping rates for the vendor</returns>
        /// <response code="200">Returns the list of shipping rates</response>
        /// <response code="403">Forbidden - Can only access own vendor's shipping rates</response>
        /// <response code="404">Vendor not found</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpGet("vendor/{vendorId}")]
        [RequireRole("SuperAdmin", "Vendor")] // SuperAdmin and Vendors can access
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<ShippingRateDto>>> GetShippingRatesByVendor(int vendorId)
        {
            // Check if vendor is trying to access another vendor's shipping rates
            if (!IsSuperAdmin() && !IsCurrentUserVendor(vendorId))
            {
                return Forbid("You can only access your own vendor's shipping rates.");
            }

            var response = await _shippingRateService.GetShippingRatesByVendorAsync(vendorId);
            if (!response.Success)
            {
                if (response.Message.Contains("not found"))
                {
                    return NotFound(new { response });
                }
                return StatusCode(500, new { response });
            }
            return Ok(response);
        }

        /// <summary>
        /// Retrieves current vendor's shipping rates
        /// </summary>
        /// <returns>List of shipping rates for the current vendor</returns>
        /// <response code="200">Returns the list of shipping rates</response>
        /// <response code="404">Vendor profile not found</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpGet("my-rates")]
        [RequireVendor] // Only vendors can access their own rates
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<ShippingRateDto>>> GetMyShippingRates()
        {
            var vendorId = GetCurrentUserVendorId();
            if (!vendorId.HasValue)
            {
                return NotFound(new { message = "Vendor profile not found for current user." });
            }

            var response = await _shippingRateService.GetShippingRatesByVendorAsync(vendorId.Value);
            if (!response.Success)
            {
                return StatusCode(500, new { response });
            }
            return Ok(response);
        }

        /// <summary>
        /// Retrieves shipping rates for a specific route (source to destination)
        /// </summary>
        /// <param name="sourceCityCode">Source city code</param>
        /// <param name="destinationCityCode">Destination city code</param>
        /// <returns>List of shipping rates for the route</returns>
        /// <response code="200">Returns the list of shipping rates</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpGet("route")]
        [RequireRole("SuperAdmin", "Vendor", "GeneralUser")] // All authenticated users can access routes
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<ShippingRateDto>>> GetShippingRatesByCityCodes(
            [FromQuery] string sourceCityCode, [FromQuery] string destinationCityCode)
        {
            var response = await _shippingRateService.GetShippingRatesByCityCodesAsync(sourceCityCode, destinationCityCode);
            if (!response.Success)
            {
                return StatusCode(500, new { response });
            }
            return Ok(response);
        }

        /// <summary>
        /// Retrieves all active shipping rates
        /// </summary>
        /// <returns>List of active shipping rates</returns>
        /// <response code="200">Returns the list of active shipping rates</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpGet("active")]
        [RequireRole("SuperAdmin", "Vendor", "GeneralUser")] // All authenticated users can see active rates
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<ShippingRateDto>>> GetActiveShippingRates()
        {
            var response = await _shippingRateService.GetActiveShippingRatesAsync();
            if (!response.Success)
            {
                return StatusCode(500, new { response });
            }
            return Ok(response);
        }

        /// <summary>
        /// Searches for shipping rates based on various criteria
        /// </summary>
        /// <param name="vendorId">Vendor ID (optional)</param>
        /// <param name="sourceCityCode">Source city code (optional)</param>
        /// <param name="destinationCityCode">Destination city code (optional)</param>
        /// <param name="weight">Weight for filtering applicable rates (optional)</param>
        /// <returns>List of shipping rates matching the search criteria</returns>
        /// <response code="200">Returns the list of matching shipping rates</response>
        /// <response code="403">Forbidden - Can only search own vendor's shipping rates</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpGet("search")]
        [RequireRole("SuperAdmin", "Vendor")] // SuperAdmin and Vendors can search
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<ShippingRateDto>>> SearchShippingRates(
            [FromQuery] int? vendorId = null,
            [FromQuery] string? sourceCityCode = null,
            [FromQuery] string? destinationCityCode = null,
            [FromQuery] decimal? weight = null)
        {
            // If vendor is searching, they can only search their own rates
            if (IsVendor() && vendorId.HasValue && !IsCurrentUserVendor(vendorId.Value))
            {
                return Forbid("You can only search your own vendor's shipping rates.");
            }

            // If vendor doesn't specify vendorId, default to their own
            if (IsVendor() && !vendorId.HasValue)
            {
                var currentVendorId = GetCurrentUserVendorId();
                if (currentVendorId.HasValue)
                {
                    vendorId = currentVendorId;
                }
                else
                {
                    return Forbid("Vendor profile not found.");
                }
            }

            var response = await _shippingRateService.SearchShippingRatesAsync(vendorId, sourceCityCode, destinationCityCode, weight);
            if (!response.Success)
            {
                return StatusCode(500, new { response });
            }
            return Ok(response);
        }

        /// <summary>
        /// Gets applicable shipping rates for a specific shipment query
        /// </summary>
        /// <param name="queryDto">Shipment query parameters</param>
        /// <returns>List of applicable shipping rate quotes</returns>
        /// <response code="200">Returns the list of applicable shipping rates</response>
        /// <response code="400">Invalid query parameters</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpPost("quote")]
        [RequireRole("SuperAdmin", "Vendor", "GeneralUser")] // All authenticated users can get quotes
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<ShippingRateQuoteDto>>> GetApplicableShippingRates([FromBody] ShippingRateQueryDto queryDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _shippingRateService.GetApplicableShippingRatesAsync(queryDto);
            if (!response.Success)
            {
                return StatusCode(500, new { response });
            }
            return Ok(response);
        }

        /// <summary>
        /// Creates a new shipping rate
        /// </summary>
        /// <param name="createShippingRateDto">Shipping rate creation data</param>
        /// <returns>Created shipping rate information</returns>
        /// <response code="201">Shipping rate created successfully</response>
        /// <response code="400">Invalid data or conflicts</response>
        /// <response code="403">Forbidden - Can only create rates for own vendor</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpPost]
        [RequireRole("SuperAdmin", "Vendor")] // SuperAdmin and Vendors can create
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ShippingRateDto>> CreateShippingRate([FromBody] CreateShippingRateDto createShippingRateDto)
        {
            // Check if vendor is trying to create rate for another vendor
            if (!IsSuperAdmin() && !IsCurrentUserVendor(createShippingRateDto.VendorId))
            {
                return Forbid("You can only create shipping rates for your own vendor account.");
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _shippingRateService.CreateShippingRateAsync(createShippingRateDto);
            if (!response.Success)
            {
                if (response.Message.Contains("not found") || response.Message.Contains("already exists"))
                    return BadRequest(new { response });

                return StatusCode(500, new { response });
            }

            return CreatedAtAction(nameof(GetShippingRateById), new { id = response.Data.Id }, response);
        }

        /// <summary>
        /// Updates an existing shipping rate
        /// </summary>
        /// <param name="id">Shipping rate ID to update</param>
        /// <param name="updateShippingRateDto">Updated shipping rate data</param>
        /// <returns>Updated shipping rate information</returns>
        /// <response code="200">Shipping rate updated successfully</response>
        /// <response code="400">Invalid data or conflicts</response>
        /// <response code="403">Forbidden - Can only update own vendor's shipping rates</response>
        /// <response code="404">Shipping rate not found</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpPut("{id}")]
        [RequireRole("SuperAdmin", "Vendor")] // SuperAdmin and Vendors can update
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ShippingRateDto>> UpdateShippingRate(int id, [FromBody] UpdateShippingRateDto updateShippingRateDto)
        {
            // Check if vendor is trying to update another vendor's shipping rate
            if (!await CanModifyShippingRate(id))
            {
                return Forbid("You can only update your own vendor's shipping rates.");
            }

            // Check if vendor is trying to change vendor ID
            if (!IsSuperAdmin() && !IsCurrentUserVendor(updateShippingRateDto.VendorId))
            {
                return Forbid("You cannot change the vendor ID for shipping rates.");
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _shippingRateService.UpdateShippingRateAsync(id, updateShippingRateDto);
            if (!response.Success)
            {
                if (response.Message.Contains("not found"))
                    return NotFound(new { response });
                if (response.Message.Contains("already exists"))
                    return BadRequest(new { response });

                return StatusCode(500, new { response });
            }

            return Ok(response);
        }

        /// <summary>
        /// Deletes a shipping rate (soft delete)
        /// </summary>
        /// <param name="id">Shipping rate ID to delete</param>
        /// <returns>Success message</returns>
        /// <response code="200">Shipping rate deleted successfully</response>
        /// <response code="403">Forbidden - Can only delete own vendor's shipping rates</response>
        /// <response code="404">Shipping rate not found</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpDelete("{id}")]
        [RequireRole("SuperAdmin", "Vendor")] // SuperAdmin and Vendors can delete
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> DeleteShippingRate(int id)
        {
            // Check if vendor is trying to delete another vendor's shipping rate
            if (!await CanModifyShippingRate(id))
            {
                return Forbid("You can only delete your own vendor's shipping rates.");
            }

            var response = await _shippingRateService.DeleteShippingRateAsync(id);
            if (!response.Success)
            {
                if (response.Message.Contains("not found"))
                    return NotFound(new { response });

                return StatusCode(500, new { response });
            }

            return Ok(new { message = response });
        }

        /// <summary>
        /// Restores a soft-deleted shipping rate
        /// </summary>
        /// <param name="id">Shipping rate ID to restore</param>
        /// <returns>Success message</returns>
        /// <response code="200">Shipping rate restored successfully</response>
        /// <response code="400">Failed to restore shipping rate</response>
        /// <response code="403">Forbidden - Can only restore own vendor's shipping rates</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpPatch("{id}/restore")]
        [RequireRole("SuperAdmin", "Vendor")] // SuperAdmin and Vendors can restore
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> RestoreShippingRate(int id)
        {
            // Check if vendor is trying to restore another vendor's shipping rate
            if (!await CanModifyShippingRate(id))
            {
                return Forbid("You can only restore your own vendor's shipping rates.");
            }

            var response = await _shippingRateService.RestoreShippingRateAsync(id);
            if (!response.Success)
            {
                return BadRequest(new { response });
            }

            return Ok(new { message = response });
        }

        /// <summary>
        /// Toggles the active status of a shipping rate
        /// </summary>
        /// <param name="id">Shipping rate ID</param>
        /// <param name="isActive">New active status</param>
        /// <returns>Success message</returns>
        /// <response code="200">Shipping rate status updated successfully</response>
        /// <response code="400">Failed to update shipping rate status</response>
        /// <response code="403">Forbidden - Can only toggle own vendor's shipping rates</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpPatch("{id}/status")]
        [RequireRole("SuperAdmin", "Vendor")] // SuperAdmin and Vendors can toggle status
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> ToggleShippingRateStatus(int id, [FromBody] bool isActive)
        {
            // Check if vendor is trying to toggle another vendor's shipping rate
            if (!await CanModifyShippingRate(id))
            {
                return Forbid("You can only toggle your own vendor's shipping rates.");
            }

            var response = await _shippingRateService.ToggleShippingRateStatusAsync(id, isActive);
            if (!response.Success)
            {
                return BadRequest(new { response });
            }

            return Ok(new { response });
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

        private async Task<bool> CanAccessShippingRate(int shippingRateId)
        {
            if (IsSuperAdmin()) return true;

            var vendorId = GetCurrentUserVendorId();
            if (!vendorId.HasValue) return false;

            // You would need to add a method to your service to check if the shipping rate belongs to the vendor
            var shippingRate = await _shippingRateService.GetShippingRateByIdAsync(shippingRateId);
            return shippingRate.Success && shippingRate.Data?.VendorId == vendorId.Value;
        }

        private async Task<bool> CanModifyShippingRate(int shippingRateId)
        {
            if (IsSuperAdmin()) return true;

            var vendorId = GetCurrentUserVendorId();
            if (!vendorId.HasValue) return false;

            // You would need to add a method to your service to check if the shipping rate belongs to the vendor
            var shippingRate = await _shippingRateService.GetShippingRateByIdAsync(shippingRateId);
            return shippingRate.Success && shippingRate.Data?.VendorId == vendorId.Value;
        }

        private ActionResult Forbid(string message)
        {
            return StatusCode(403, new { message });
        }

        #endregion
    }
}