using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShippingRatePortal.Data.Entities
{
    public class RawExcelImport : DateTimeEntity, ISoftDeletable
    {
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string FileName { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string FilePath { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string FileSize { get; set; } = string.Empty;

        public int TotalRecords { get; set; }
        public int ImportedRecords { get; set; }
        public int FailedRecords { get; set; }

        public bool IsCityMappingFile { get; set; }
        public bool IsShippingRateFile { get; set; }

        public string ImportStatus { get; set; } = "Pending"; // Pending, Processing, Completed, Failed
        public string? ErrorMessage { get; set; }

        public bool IsDeleted { get; set; } = false;

        // Navigation properties
        public virtual ICollection<RawCityMapping>? RawCityMappings { get; set; }
        public virtual ICollection<RawShippingRate>? RawShippingRates { get; set; }
    }
}