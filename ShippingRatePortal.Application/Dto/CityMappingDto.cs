using System.ComponentModel.DataAnnotations;

namespace ShippingRatePortal.Application.Dto
{
    public class CityMappingDto
    {
        public int Id { get; set; }
        public string CityCode { get; set; } = string.Empty;
        public string CityName { get; set; } = string.Empty;
        public string Country { get; set; } = "Nepal";
        public string? Province { get; set; }
        public string? Suburb { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class CityMappingDetailDto
    {
        public int Id { get; set; }
        public string CityCode { get; set; } = string.Empty;
        public string CityName { get; set; } = string.Empty;
        public string Country { get; set; } = "Nepal";
        public string? Province { get; set; }
        public string? Suburb { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; } = null!;
        public DateTime? ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }
    }

    public class CreateCityMappingDto
    {
        [Required(ErrorMessage = "City code is required.")]
        [StringLength(10, ErrorMessage = "City code cannot exceed 10 characters.")]
        public string CityCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "City name is required.")]
        [StringLength(100, ErrorMessage = "City name cannot exceed 100 characters.")]
        public string CityName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Country is required.")]
        [StringLength(50, ErrorMessage = "Country cannot exceed 50 characters.")]
        public string Country { get; set; } = "Nepal";

        [StringLength(50, ErrorMessage = "Province cannot exceed 50 characters.")]
        public string? Province { get; set; }

        [StringLength(50, ErrorMessage = "Suburb cannot exceed 50 characters.")]
        public string? Suburb { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class UpdateCityMappingDto
    {
        [Required(ErrorMessage = "City code is required.")]
        [StringLength(10, ErrorMessage = "City code cannot exceed 10 characters.")]
        public string CityCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "City name is required.")]
        [StringLength(100, ErrorMessage = "City name cannot exceed 100 characters.")]
        public string CityName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Country is required.")]
        [StringLength(50, ErrorMessage = "Country cannot exceed 50 characters.")]
        public string Country { get; set; } = "Nepal";

        [StringLength(50, ErrorMessage = "Province cannot exceed 50 characters.")]
        public string? Province { get; set; }

        [StringLength(50, ErrorMessage = "Suburb cannot exceed 50 characters.")]
        public string? Suburb { get; set; }

        public bool IsActive { get; set; } = true;
    }
}