using ShippingRatePortal.Application.Dto;

namespace ShippingRatePortal.Application.Services.Interface
{
    public interface ICityMappingService
    {
        Task<ServiceResponse<IEnumerable<CityMappingDto>>> GetAllCityMappingsAsync();
        Task<ServiceResponse<CityMappingDetailDto>> GetCityMappingByIdAsync(int id);
        Task<ServiceResponse<CityMappingDto>> GetCityMappingByCodeAsync(string cityCode);
        Task<ServiceResponse<IEnumerable<CityMappingDto>>> GetCityMappingsByCountryAsync(string country);
        Task<ServiceResponse<IEnumerable<CityMappingDto>>> SearchCityMappingsAsync(string? cityCode, string? cityName, string? country);
        Task<ServiceResponse<IEnumerable<CityMappingDto>>> GetActiveCityMappingsAsync();
        Task<ServiceResponse<CityMappingDto>> CreateCityMappingAsync(CreateCityMappingDto createCityMappingDto);
        Task<ServiceResponse<CityMappingDto>> UpdateCityMappingAsync(int id, UpdateCityMappingDto updateCityMappingDto);
        Task<ServiceResponse<bool>> DeleteCityMappingAsync(int id);
        Task<ServiceResponse<bool>> RestoreCityMappingAsync(int id);
        Task<ServiceResponse<bool>> ToggleCityMappingStatusAsync(int id, bool isActive);
    }
}