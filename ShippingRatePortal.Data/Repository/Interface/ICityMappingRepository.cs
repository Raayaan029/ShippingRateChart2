using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShippingRatePortal.Data.Entities;

namespace ShippingRatePortal.Data.Repository.Interface
{
    public interface ICityMappingRepository
    {
        Task<IEnumerable<CityMapping>> GetAllCityMappingsAsync();
        Task<CityMapping?> GetCityMappingByIdAsync(int id);
        Task<CityMapping?> GetCityMappingByCodeAsync(string cityCode);
        Task<IEnumerable<CityMapping>> GetCityMappingsByCountryAsync(string country);
        Task<IEnumerable<CityMapping>> SearchCityMappingsAsync(string? cityCode, string? cityName, string? country);
        Task<IEnumerable<CityMapping>> GetActiveCityMappingsAsync();
        Task<CityMapping> CreateCityMappingAsync(CityMapping cityMapping);
        Task<CityMapping> UpdateCityMappingAsync(CityMapping cityMapping);
        Task<bool> DeleteCityMappingAsync(int id);
        Task<bool> RestoreCityMappingAsync(int id);
        Task<bool> HardDeleteCityMappingAsync(int id);
        Task<bool> CityMappingExistsAsync(int id);
        Task<bool> CityCodeExistsAsync(string cityCode, int? excludeCityMappingId = null);
        Task<bool> ToggleCityMappingStatusAsync(int id, bool isActive);
    }
}