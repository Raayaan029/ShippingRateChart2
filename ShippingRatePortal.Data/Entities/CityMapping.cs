using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShippingRatePortal.Data.Entities
{
    public class CityMapping : DateTimeEntity, ISoftDeletable
    {
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        [Column(TypeName = "varchar(10)")]
        public string CityCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string CityName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Country { get; set; } = "Nepal";

        public bool IsDeleted { get; set; } = false;

        [StringLength(50)]
        public string? Province { get; set; }

        [StringLength(50)]
        public string? Suburb { get; set; }

        public bool IsActive { get; set; } = true;
    }
}