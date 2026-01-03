using System.ComponentModel.DataAnnotations;

namespace ShippingRatePortal.Application.Dto
{
    public class ShippingRateDto
    {
        public int Id { get; set; }
        public int VendorId { get; set; }
        public string VendorName { get; set; } = string.Empty;
        public string SourceCityCode { get; set; } = string.Empty;
        public string DestinationCityCode { get; set; } = string.Empty;
        public decimal MinWeight { get; set; }
        public decimal MaxWeight { get; set; }
        public decimal Rate { get; set; }
        public string Currency { get; set; } = "NPR";
        public bool IsActive { get; set; } = true;
    }

    public class ShippingRateDetailDto
    {
        public int Id { get; set; }
        public int VendorId { get; set; }
        public string VendorName { get; set; } = string.Empty;
        public string SourceCityCode { get; set; } = string.Empty;
        public string DestinationCityCode { get; set; } = string.Empty;
        public decimal MinWeight { get; set; }
        public decimal MaxWeight { get; set; }
        public decimal Rate { get; set; }
        public string Currency { get; set; } = "NPR";
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; } = null!;
        public DateTime? ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }
    }

    public class ShippingRateQuoteDto
    {
        public int ShippingRateId { get; set; }
        public int VendorId { get; set; }
        public string VendorName { get; set; } = string.Empty;
        public decimal Rate { get; set; }
        public string Currency { get; set; } = "NPR";
        public string EstimatedDelivery { get; set; } = string.Empty;
        public decimal MinWeight { get; set; }
        public decimal MaxWeight { get; set; }
    }

    public class ShippingRateQueryDto
    {
        [Required(ErrorMessage = "Source city code is required.")]
        public string SourceCityCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Destination city code is required.")]
        public string DestinationCityCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Weight is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Weight must be greater than 0.")]
        public decimal Weight { get; set; }
    }

    public class CreateShippingRateDto
    {
        [Required(ErrorMessage = "Vendor ID is required.")]
        public int VendorId { get; set; }

        [Required(ErrorMessage = "Source city code is required.")]
        [StringLength(10, ErrorMessage = "Source city code cannot exceed 10 characters.")]
        public string SourceCityCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Destination city code is required.")]
        [StringLength(10, ErrorMessage = "Destination city code cannot exceed 10 characters.")]
        public string DestinationCityCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Minimum weight is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Minimum weight must be greater than 0.")]
        public decimal MinWeight { get; set; }

        [Required(ErrorMessage = "Maximum weight is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Maximum weight must be greater than 0.")]
        public decimal MaxWeight { get; set; }

        [Required(ErrorMessage = "Rate is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Rate must be greater than 0.")]
        public decimal Rate { get; set; }

        [Required(ErrorMessage = "Currency is required.")]
        [StringLength(3, ErrorMessage = "Currency code must be 3 characters.")]
        public string Currency { get; set; } = "NPR";

        public bool IsActive { get; set; } = true;
    }

    public class UpdateShippingRateDto
    {
        [Required(ErrorMessage = "Vendor ID is required.")]
        public int VendorId { get; set; }

        [Required(ErrorMessage = "Source city code is required.")]
        [StringLength(10, ErrorMessage = "Source city code cannot exceed 10 characters.")]
        public string SourceCityCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Destination city code is required.")]
        [StringLength(10, ErrorMessage = "Destination city code cannot exceed 10 characters.")]
        public string DestinationCityCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Minimum weight is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Minimum weight must be greater than 0.")]
        public decimal MinWeight { get; set; }

        [Required(ErrorMessage = "Maximum weight is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Maximum weight must be greater than 0.")]
        public decimal MaxWeight { get; set; }

        [Required(ErrorMessage = "Rate is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Rate must be greater than 0.")]
        public decimal Rate { get; set; }

        [Required(ErrorMessage = "Currency is required.")]
        [StringLength(3, ErrorMessage = "Currency code must be 3 characters.")]
        public string Currency { get; set; } = "NPR";

        public bool IsActive { get; set; } = true;
    }
}