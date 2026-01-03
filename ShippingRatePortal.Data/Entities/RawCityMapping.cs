using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShippingRatePortal.Data.Entities
{
    public class RawCityMapping : DateTimeEntity, ISoftDeletable
    {
        public int Id { get; set; }

        [Required]
        public int RawExcelImportId { get; set; }

        [StringLength(10)]
        [Column(TypeName = "varchar(10)")]
        public string CityCode { get; set; } = string.Empty;

        [StringLength(100)]
        public string CityName { get; set; } = string.Empty;

        [StringLength(50)]
        public string Country { get; set; } = "Nepal";

        [StringLength(50)]
        public string? Province { get; set; }

        [StringLength(50)]
        public string? Suburb { get; set; }

        public bool IsActive { get; set; } = true;
        public bool IsProcessed { get; set; } = false;
        public bool HasError { get; set; } = false;
        public string? ErrorMessage { get; set; }
        public bool IsDeleted { get; set; } = false;

        // Navigation property
        public virtual RawExcelImport RawExcelImport { get; set; } = null!;
    }
}