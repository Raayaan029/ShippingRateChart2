using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShippingRatePortal.Application.Services.Interface;
using ShippingRatePortal.Application.Dto;
using ShippingRatePortal.Application.Filters;
using Microsoft.AspNetCore.Authorization;

namespace ShippingRatePortal.Application.Controllers
{
    /// <summary>
    /// Controller for managing Excel import/export operations
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [RequireSuperAdmin] // Only SuperAdmin can manage imports/exports
    public class ExcelImportController : ControllerBase
    {
        private readonly IExcelImportService _excelImportService;

        public ExcelImportController(IExcelImportService excelImportService)
        {
            _excelImportService = excelImportService;
        }

        /// <summary>
        /// Imports an Excel file for city mappings or shipping rates
        /// </summary>
        /// <param name="requestDto">Excel file and import type</param>
        /// <returns>Import result</returns>
        [HttpPost("import")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<RawExcelImportDto>> ImportExcelFile([FromForm] ExcelImportRequestDto requestDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _excelImportService.ImportExcelFileAsync(requestDto);
            if (!response.Success)
            {
                if (response.Message.Contains("No file") || response.Message.Contains("file type"))
                    return BadRequest(new { message = response.Message });

                return StatusCode(500, new { message = response.Message, errors = response.Errors });
            }

            return Ok(response.Data);
        }

        /// <summary>
        /// Checks for duplicates in imported city mapping data
        /// </summary>
        /// <param name="importId">Raw Excel import ID</param>
        /// <returns>Duplicate check results</returns>
        [HttpGet("city-mapping/duplicates/{importId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<DuplicateCheckResultDto>> CheckCityMappingDuplicates(int importId)
        {
            var response = await _excelImportService.CheckCityMappingDuplicatesAsync(importId);
            if (!response.Success)
            {
                if (response.Message.Contains("not found"))
                    return NotFound(new { message = response.Message });

                return StatusCode(500, new { message = response.Message, errors = response.Errors });
            }

            return Ok(response.Data);
        }

        /// <summary>
        /// Checks for duplicates in imported shipping rate data
        /// </summary>
        /// <param name="importId">Raw Excel import ID</param>
        /// <returns>Duplicate check results</returns>
        [HttpGet("shipping-rate/duplicates/{importId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<DuplicateCheckResultDto>> CheckShippingRateDuplicates(int importId)
        {
            var response = await _excelImportService.CheckShippingRateDuplicatesAsync(importId);
            if (!response.Success)
            {
                if (response.Message.Contains("not found"))
                    return NotFound(new { message = response.Message });

                return StatusCode(500, new { message = response.Message, errors = response.Errors });
            }

            return Ok(response.Data);
        }

        /// <summary>
        /// Processes imported city mapping data to main table
        /// </summary>
        /// <param name="requestDto">Processing request</param>
        /// <returns>Processing results</returns>
        [HttpPost("city-mapping/process")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ProcessResultDto>> ProcessCityMappingData([FromBody] ProcessRawDataRequestDto requestDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _excelImportService.ProcessCityMappingDataAsync(requestDto);
            if (!response.Success)
            {
                if (response.Message.Contains("not found"))
                    return NotFound(new { message = response.Message });

                return StatusCode(500, new { message = response.Message, errors = response.Errors });
            }

            return Ok(response.Data);
        }

        /// <summary>
        /// Processes imported shipping rate data to main table
        /// </summary>
        /// <param name="requestDto">Processing request</param>
        /// <returns>Processing results</returns>
        [HttpPost("shipping-rate/process")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ProcessResultDto>> ProcessShippingRateData([FromBody] ProcessRawDataRequestDto requestDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _excelImportService.ProcessShippingRateDataAsync(requestDto);
            if (!response.Success)
            {
                if (response.Message.Contains("not found"))
                    return NotFound(new { message = response.Message });

                return StatusCode(500, new { message = response.Message, errors = response.Errors });
            }

            return Ok(response.Data);
        }

        /// <summary>
        /// Exports all city mappings to Excel
        /// </summary>
        /// <returns>Excel file</returns>
        [HttpGet("export/city-mappings")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ExportCityMappings()
        {
            var response = await _excelImportService.ExportCityMappingsToExcelAsync();
            if (!response.Success)
            {
                return StatusCode(500, new { message = response.Message, errors = response.Errors });
            }

            var fileName = $"CityMappings_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(response.Data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        /// <summary>
        /// Exports all shipping rates to Excel
        /// </summary>
        /// <returns>Excel file</returns>
        [HttpGet("export/shipping-rates")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ExportShippingRates()
        {
            var response = await _excelImportService.ExportShippingRatesToExcelAsync();
            if (!response.Success)
            {
                return StatusCode(500, new { response });
            }

            var fileName = $"ShippingRates_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(response.Data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        /// <summary>
        /// Gets all import records
        /// </summary>
        /// <returns>List of import records</returns>
        [HttpGet("imports")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<RawExcelImportDto>>> GetAllImports()
        {
            var response = await _excelImportService.GetAllImportsAsync();
            if (!response.Success)
            {
                return StatusCode(500, new { response });
            }

            return Ok(response);
        }

        /// <summary>
        /// Gets a specific import record by ID
        /// </summary>
        /// <param name="id">Import record ID</param>
        /// <returns>Import record details</returns>
        [HttpGet("imports/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<RawExcelImportDto>> GetImportById(int id)
        {
            var response = await _excelImportService.GetImportByIdAsync(id);
            if (!response.Success)
            {
                if (response.Message.Contains("not found"))
                    return NotFound(new { response });

                return StatusCode(500, new { response });
            }

            return Ok(response);
        }
    }
}