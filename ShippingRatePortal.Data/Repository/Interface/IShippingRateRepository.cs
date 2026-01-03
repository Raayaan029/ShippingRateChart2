using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShippingRatePortal.Data.Entities;

namespace ShippingRatePortal.Data.Repository.Interface
{
    public interface IShippingRateRepository
    {
        Task<IEnumerable<ShippingRate>> GetAllShippingRatesAsync();
        Task<ShippingRate?> GetShippingRateByIdAsync(int id);
        Task<IEnumerable<ShippingRate>> GetShippingRatesByVendorAsync(int vendorId);
        Task<IEnumerable<ShippingRate>> GetShippingRatesByCityCodesAsync(string sourceCityCode, string destinationCityCode);
        Task<IEnumerable<ShippingRate>> SearchShippingRatesAsync(int? vendorId, string? sourceCityCode, string? destinationCityCode, decimal? weight);
        Task<IEnumerable<ShippingRate>> GetActiveShippingRatesAsync();
        Task<ShippingRate> CreateShippingRateAsync(ShippingRate shippingRate);
        Task<ShippingRate> UpdateShippingRateAsync(ShippingRate shippingRate);
        Task<bool> DeleteShippingRateAsync(int id);
        Task<bool> RestoreShippingRateAsync(int id);
        Task<bool> HardDeleteShippingRateAsync(int id);
        Task<bool> ShippingRateExistsAsync(int id);
        Task<bool> ShippingRateConflictExistsAsync(int vendorId, string sourceCityCode, string destinationCityCode, decimal minWeight, decimal maxWeight, int? excludeShippingRateId = null);
        Task<bool> ToggleShippingRateStatusAsync(int id, bool isActive);
        Task<IEnumerable<ShippingRate>> GetApplicableShippingRatesAsync(string sourceCityCode, string destinationCityCode, decimal weight);
    }
}