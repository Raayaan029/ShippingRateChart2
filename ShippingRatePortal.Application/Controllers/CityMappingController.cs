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
    /// Controller for managing city mappings
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Require authentication for all endpoints
    public class CityMappingController : ControllerBase
    {
        private readonly ICityMappingService _cityMappingService;

        /// <summary>
        /// Constructor - Injects city mapping service
        /// </summary>
        /// <param name="cityMappingService">City mapping service interface</param>
        public CityMappingController(ICityMappingService cityMappingService)
        {
            _cityMappingService = cityMappingService;
        }

        /// <summary>
        /// Retrieves all city mappings
        /// </summary>
        /// <returns>List of all city mappings</returns>
        /// <response code="200">Returns the list of city mappings</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpGet]
        [RequireRole("SuperAdmin", "Vendor", "GeneralUser")] // All authenticated users can read
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<CityMappingDto>>> GetAllCityMappings()
        {
            var response = await _cityMappingService.GetAllCityMappingsAsync();
            if (!response.Success)
            {
                return StatusCode(500, new { response });
            }
            return Ok(response);
        }

        /// <summary>
        /// Retrieves a specific city mapping by ID
        /// </summary>
        /// <param name="id">City mapping ID</param>
        /// <returns>City mapping details</returns>
        /// <response code="200">Returns the city mapping details</response>
        /// <response code="404">City mapping not found</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpGet("{id}")]
        [RequireRole("SuperAdmin", "Vendor", "GeneralUser")] // All authenticated users can read
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<CityMappingDetailDto>> GetCityMappingById(int id)
        {
            var response = await _cityMappingService.GetCityMappingByIdAsync(id);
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
        /// Retrieves a city mapping by city code
        /// </summary>
        /// <param name="cityCode">City code</param>
        /// <returns>City mapping details</returns>
        /// <response code="200">Returns the city mapping details</response>
        /// <response code="404">City mapping not found</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpGet("code/{cityCode}")]
        [RequireRole("SuperAdmin", "Vendor", "GeneralUser")] // All authenticated users can read
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<CityMappingDto>> GetCityMappingByCode(string cityCode)
        {
            var response = await _cityMappingService.GetCityMappingByCodeAsync(cityCode);
            if (!response.Success)
            {
                if (response.Message.Contains("not found"))
                {
                    return NotFound(new {response });
                }
                return StatusCode(500, new { response });
            }
            return Ok(response);
        }

        /// <summary>
        /// Retrieves city mappings by country
        /// </summary>
        /// <param name="country">Country name</param>
        /// <returns>List of city mappings for the specified country</returns>
        /// <response code="200">Returns the list of city mappings</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpGet("country/{country}")]
        [RequireRole("SuperAdmin", "Vendor", "GeneralUser")] // All authenticated users can read
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<CityMappingDto>>> GetCityMappingsByCountry(string country)
        {
            var response = await _cityMappingService.GetCityMappingsByCountryAsync(country);
            if (!response.Success)
            {
                return StatusCode(500, new { response});
            }
            return Ok(response);
        }

        /// <summary>
        /// Retrieves all active city mappings
        /// </summary>
        /// <returns>List of active city mappings</returns>
        /// <response code="200">Returns the list of active city mappings</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpGet("active")]
        [RequireRole("SuperAdmin", "Vendor", "GeneralUser")] // All authenticated users can read
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<CityMappingDto>>> GetActiveCityMappings()
        {
            var response = await _cityMappingService.GetActiveCityMappingsAsync();
            if (!response.Success)
            {
                return StatusCode(500, new { response });
            }
            return Ok(response);
        }

        /// <summary>
        /// Searches for city mappings by various criteria
        /// </summary>
        /// <param name="cityCode">City code to search (optional)</param>
        /// <param name="cityName">City name to search (optional)</param>
        /// <param name="country">Country to search (optional)</param>
        /// <returns>List of city mappings matching the search criteria</returns>
        /// <response code="200">Returns the list of matching city mappings</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpGet("search")]
        [RequireRole("SuperAdmin", "Vendor", "GeneralUser")] // All authenticated users can search
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<CityMappingDto>>> SearchCityMappings(
            [FromQuery] string? cityCode = null,
            [FromQuery] string? cityName = null,
            [FromQuery] string? country = null)
        {
            var response = await _cityMappingService.SearchCityMappingsAsync(cityCode, cityName, country);
            if (!response.Success)
            {
                return StatusCode(500, new { response });
            }

            return Ok(response);
        }

        /// <summary>
        /// Creates a new city mapping
        /// </summary>
        /// <param name="createCityMappingDto">City mapping creation data</param>
        /// <returns>Created city mapping information</returns>
        /// <response code="201">City mapping created successfully</response>
        /// <response code="400">Invalid data or duplicate city code</response>
        /// <response code="403">Forbidden - Only SuperAdmin can create city mappings</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpPost]
        [RequireSuperAdmin] // Only SuperAdmin can create
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<CityMappingDto>> CreateCityMapping([FromBody] CreateCityMappingDto createCityMappingDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _cityMappingService.CreateCityMappingAsync(createCityMappingDto);
            if (!response.Success)
            {
                if (response.Message.Contains("already exists"))
                    return BadRequest(new { response });

                return StatusCode(500, new { response });
            }

            return CreatedAtAction(nameof(GetCityMappingById), new { id = response.Data.Id }, response);
        }

        /// <summary>
        /// Updates an existing city mapping
        /// </summary>
        /// <param name="id">City mapping ID to update</param>
        /// <param name="updateCityMappingDto">Updated city mapping data</param>
        /// <returns>Updated city mapping information</returns>
        /// <response code="200">City mapping updated successfully</response>
        /// <response code="400">Invalid data or duplicate city code</response>
        /// <response code="403">Forbidden - Only SuperAdmin can update city mappings</response>
        /// <response code="404">City mapping not found</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpPut("{id}")]
        [RequireSuperAdmin] // Only SuperAdmin can update
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<CityMappingDto>> UpdateCityMapping(int id, [FromBody] UpdateCityMappingDto updateCityMappingDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _cityMappingService.UpdateCityMappingAsync(id, updateCityMappingDto);
            if (!response.Success)
            {
                if (response.Message.Contains("not found"))
                    return NotFound(new { response });
                if (response.Message.Contains("already in use"))
                    return BadRequest(new { response });

                return StatusCode(500, new { response });
            }

            return Ok(response);
        }

        /// <summary>
        /// Deletes a city mapping (soft delete)
        /// </summary>
        /// <param name="id">City mapping ID to delete</param>
        /// <returns>Success message</returns>
        /// <response code="200">City mapping deleted successfully</response>
        /// <response code="403">Forbidden - Only SuperAdmin can delete city mappings</response>
        /// <response code="404">City mapping not found</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpDelete("{id}")]
        [RequireSuperAdmin] // Only SuperAdmin can delete
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> DeleteCityMapping(int id)
        {
            var response = await _cityMappingService.DeleteCityMappingAsync(id);
            if (!response.Success)
            {
                if (response.Message.Contains("not found"))
                    return NotFound(new { response });

                return StatusCode(500, new { response });
            }

            return Ok(new { response });
        }

        /// <summary>
        /// Restores a soft-deleted city mapping
        /// </summary>
        /// <param name="id">City mapping ID to restore</param>
        /// <returns>Success message</returns>
        /// <response code="200">City mapping restored successfully</response>
        /// <response code="400">Failed to restore city mapping</response>
        /// <response code="403">Forbidden - Only SuperAdmin can restore city mappings</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpPatch("{id}/restore")]
        [RequireSuperAdmin] // Only SuperAdmin can restore
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> RestoreCityMapping(int id)
        {
            var response = await _cityMappingService.RestoreCityMappingAsync(id);
            if (!response.Success)
            {
                return BadRequest(new { response });
            }

            return Ok(new { response });
        }

        /// <summary>
        /// Toggles the active status of a city mapping
        /// </summary>
        /// <param name="id">City mapping ID</param>
        /// <param name="isActive">New active status</param>
        /// <returns>Success message</returns>
        /// <response code="200">City mapping status updated successfully</response>
        /// <response code="400">Failed to update city mapping status</response>
        /// <response code="403">Forbidden - Only SuperAdmin can toggle city mapping status</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpPatch("{id}/status")]
        [RequireSuperAdmin] // Only SuperAdmin can toggle status
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> ToggleCityMappingStatus(int id, [FromBody] bool isActive)
        {
            var response = await _cityMappingService.ToggleCityMappingStatusAsync(id, isActive);
            if (!response.Success)
            {
                return BadRequest(new { response });
            }

            return Ok(new { response });
        }
    }
}