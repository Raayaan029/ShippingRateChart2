using ShippingRatePortal.Application.Dto;

namespace ShippingRatePortal.Application.Services.Interface
{
    public interface IVendorService
    {
        Task<ServiceResponse<IEnumerable<VendorDto>>> GetAllVendorsAsync();
        Task<ServiceResponse<VendorDetailDto>> GetVendorByIdAsync(int id);
        Task<ServiceResponse<VendorDetailDto>> GetVendorByUserIdAsync(string userId);
        Task<ServiceResponse<IEnumerable<VendorDto>>> SearchVendorsAsync(string? name, string? contactNo);
        Task<ServiceResponse<VendorDto>> CreateVendorAsync(CreateVendorDto createVendorDto);
        Task<ServiceResponse<VendorDto>> UpdateVendorAsync(int id, UpdateVendorDto updateVendorDto);
        Task<ServiceResponse<bool>> DeleteVendorAsync(int id);
        Task<ServiceResponse<IEnumerable<ShippingRateBasicDto>>> GetVendorShippingRatesAsync(int id);
    }
}