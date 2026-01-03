using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ShippingRatePortal.Application.Dto
{
    public class VendorDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string ContactNo { get; set; }
        public int ShippingRateCount { get; set; }
        public string? UserId { get; set; }
        public string? UserEmail { get; set; }
    }

    public class VendorDetailDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string ContactNo { get; set; }
        public string? UserId { get; set; }
        public string? UserEmail { get; set; }
        public List<ShippingRateBasicDto> ShippingRates { get; set; } = new List<ShippingRateBasicDto>();
    }

    public class ShippingRateBasicDto
    {
        public int Id { get; set; }
        public string SourceCityCode { get; set; } = string.Empty;
        public string DestinationCityCode { get; set; } = string.Empty;
        public decimal MinWeight { get; set; }
        public decimal MaxWeight { get; set; }
        public decimal Rate { get; set; }
        public string Currency { get; set; } = "NPR";
        public bool IsActive { get; set; } = true;
    }

    public class VendorCreateAuthDto
    {
        [Required(AllowEmptyStrings = false)]
        public string Username { get; set; } = null!;
        [Required(AllowEmptyStrings = false)]
        public string Password { get; set; } = null!;
        [Required(AllowEmptyStrings = false)]
        public string ConfirmPassword { get; set; } = null!;
        public List<IdentityRole> Roles { get; set; } = new List<IdentityRole>();
    }

    public class CreateVendorDto
    {
        [Required(ErrorMessage = "Vendor name is required.")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 200 characters.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(500, ErrorMessage = "Address cannot exceed 500 characters.")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Contact number is required.")]
        [StringLength(20, ErrorMessage = "Contact number cannot exceed 20 characters.")]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        public string ContactNo { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirm password is required.")]
        [Compare("Password", ErrorMessage = "Password and confirm password do not match.")]
        public string ConfirmPassword { get; set; }
    }

    public class UpdateVendorDto
    {
        [Required(ErrorMessage = "Vendor name is required.")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 200 characters.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(500, ErrorMessage = "Address cannot exceed 500 characters.")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Contact number is required.")]
        [StringLength(20, ErrorMessage = "Contact number cannot exceed 20 characters.")]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        public string ContactNo { get; set; }
    }
}