using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShippingRatePortal.Data.Entities
{
    public class ShippingRate : DateTimeEntity, ISoftDeletable
    {
        public int Id { get; set; }

        [Required]
        public int VendorId { get; set; }

        [Required]
        [StringLength(10)]
        [Column(TypeName = "varchar(10)")]
        public string SourceCityCode { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        [Column(TypeName = "varchar(10)")]
        public string DestinationCityCode { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal MinWeight { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal MaxWeight { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Rate { get; set; }

        [Required]
        [StringLength(3)]
        [Column(TypeName = "varchar(3)")]
        public string Currency { get; set; } = "NPR";

        public bool IsDeleted { get; set; } = false;

        public bool IsActive { get; set; } = true;

        public Vendor Vendor { get; set; } = null!;
    }
}