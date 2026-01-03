using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ShippingRatePortal.Application.Dto
{
    public class RawExcelImportDto
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string FileSize { get; set; } = string.Empty;
        public int TotalRecords { get; set; }
        public int ImportedRecords { get; set; }
        public int FailedRecords { get; set; }
        public bool IsCityMappingFile { get; set; }
        public bool IsShippingRateFile { get; set; }
        public string ImportStatus { get; set; } = "Pending";
        public string? ErrorMessage { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class RawCityMappingDto
    {
        public int Id { get; set; }
        public int RawExcelImportId { get; set; }
        public string CityCode { get; set; } = string.Empty;
        public string CityName { get; set; } = string.Empty;
        public string Country { get; set; } = "Nepal";
        public string? Province { get; set; }
        public string? Suburb { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsProcessed { get; set; }
        public bool HasError { get; set; }
        public string? ErrorMessage { get; set; }
    }

    public class RawShippingRateDto
    {
        public int Id { get; set; }
        public int RawExcelImportId { get; set; }
        public int VendorId { get; set; }
        public string VendorName { get; set; } = string.Empty;
        public string SourceCityCode { get; set; } = string.Empty;
        public string DestinationCityCode { get; set; } = string.Empty;
        public decimal MinWeight { get; set; }
        public decimal MaxWeight { get; set; }
        public decimal Rate { get; set; }
        public string Currency { get; set; } = "NPR";
        public bool IsActive { get; set; } = true;
        public bool IsProcessed { get; set; }
        public bool HasError { get; set; }
        public string? ErrorMessage { get; set; }
    }

    public class ExcelImportRequestDto
    {
        [Required]
        public IFormFile File { get; set; } = null!;

        [Required]
        public bool IsCityMappingFile { get; set; }

        [Required]
        public bool IsShippingRateFile { get; set; }
    }

    public class ProcessRawDataRequestDto
    {
        [Required]
        public int RawExcelImportId { get; set; }

        public bool OverrideExisting { get; set; } = false;
    }

    public class DuplicateCheckResultDto
    {
        public int RawExcelImportId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public int TotalRecords { get; set; }
        public int DuplicateCount { get; set; }
        public int ValidCount { get; set; }
        public List<DuplicateItemDto> Duplicates { get; set; } = new List<DuplicateItemDto>();
    }

    public class DuplicateItemDto
    {
        public int RawRecordId { get; set; }
        public string Identifier { get; set; } = string.Empty; // CityCode or Vendor+Route combination
        public string ErrorMessage { get; set; } = string.Empty;
    }

    public class ProcessResultDto
    {
        public int RawExcelImportId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public int TotalRecords { get; set; }
        public int ProcessedRecords { get; set; }
        public int FailedRecords { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
        public bool Success { get; set; }
    }
}