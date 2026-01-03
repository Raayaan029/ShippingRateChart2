using ShippingRatePortal.Application.Dto;

namespace ShippingRatePortal.Application.Services.Interface
{
    public interface IShippingRateService
    {
        Task<ServiceResponse<IEnumerable<ShippingRateDto>>> GetAllShippingRatesAsync();
        Task<ServiceResponse<ShippingRateDetailDto>> GetShippingRateByIdAsync(int id);
        Task<ServiceResponse<IEnumerable<ShippingRateDto>>> GetShippingRatesByVendorAsync(int vendorId);
        Task<ServiceResponse<IEnumerable<ShippingRateDto>>> GetShippingRatesByCityCodesAsync(string sourceCityCode, string destinationCityCode);
        Task<ServiceResponse<IEnumerable<ShippingRateDto>>> SearchShippingRatesAsync(int? vendorId, string? sourceCityCode, string? destinationCityCode, decimal? weight);
        Task<ServiceResponse<IEnumerable<ShippingRateDto>>> GetActiveShippingRatesAsync();
        Task<ServiceResponse<IEnumerable<ShippingRateQuoteDto>>> GetApplicableShippingRatesAsync(ShippingRateQueryDto queryDto);
        Task<ServiceResponse<ShippingRateDto>> CreateShippingRateAsync(CreateShippingRateDto createShippingRateDto);
        Task<ServiceResponse<ShippingRateDto>> UpdateShippingRateAsync(int id, UpdateShippingRateDto updateShippingRateDto);
        Task<ServiceResponse<bool>> DeleteShippingRateAsync(int id);
        Task<ServiceResponse<bool>> RestoreShippingRateAsync(int id);
        Task<ServiceResponse<bool>> ToggleShippingRateStatusAsync(int id, bool isActive);
    }
}