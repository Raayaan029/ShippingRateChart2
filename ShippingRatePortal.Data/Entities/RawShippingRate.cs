using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShippingRatePortal.Data.Entities
{
    public class RawShippingRate : DateTimeEntity, ISoftDeletable
    {
        public int Id { get; set; }

        [Required]
        public int RawExcelImportId { get; set; }

        public int VendorId { get; set; }

        [StringLength(10)]
        [Column(TypeName = "varchar(10)")]
        public string SourceCityCode { get; set; } = string.Empty;

        [StringLength(10)]
        [Column(TypeName = "varchar(10)")]
        public string DestinationCityCode { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal MinWeight { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MaxWeight { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Rate { get; set; }

        [StringLength(3)]
        [Column(TypeName = "varchar(3)")]
        public string Currency { get; set; } = "NPR";

        public bool IsActive { get; set; } = true;
        public bool IsProcessed { get; set; } = false;
        public bool HasError { get; set; } = false;
        public string? ErrorMessage { get; set; }
        public bool IsDeleted { get; set; } = false;

        // Navigation properties
        public virtual RawExcelImport RawExcelImport { get; set; } = null!;
        public virtual Vendor Vendor { get; set; } = null!;
    }
}