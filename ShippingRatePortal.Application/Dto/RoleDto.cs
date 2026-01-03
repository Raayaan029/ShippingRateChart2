using System.ComponentModel.DataAnnotations;

namespace ShippingRatePortal.Application.Dto
{
    public class RoleDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string NormalizedName { get; set; }
        public string ConcurrencyStamp { get; set; }
    }

    public class CreateRoleDto
    {
        [Required(ErrorMessage = "Role name is required.")]
        [StringLength(256, MinimumLength = 2, ErrorMessage = "Role name must be between 2 and 256 characters.")]
        public string Name { get; set; }
    }

    public class UpdateRoleDto
    {
        [Required(ErrorMessage = "Role name is required.")]
        [StringLength(256, MinimumLength = 2, ErrorMessage = "Role name must be between 2 and 256 characters.")]
        public string Name { get; set; }
    }
}
