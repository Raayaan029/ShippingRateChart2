using Microsoft.EntityFrameworkCore;
using ShippingRatePortal.Data.Entities;
using ShippingRatePortal.Data.Repository.Interface;

namespace ShippingRatePortal.Data.Repository
{
    public class ShippingRateRepository : IShippingRateRepository
    {
        private readonly AppDbContext _context;

        public ShippingRateRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ShippingRate>> GetAllShippingRatesAsync()
        {
            return await _context.ShippingRates
                .Include(sr => sr.Vendor)
                .OrderBy(sr => sr.Vendor.name)
                .ThenBy(sr => sr.SourceCityCode)
                .ThenBy(sr => sr.DestinationCityCode)
                .ThenBy(sr => sr.MinWeight)
                .ToListAsync();
        }

        public async Task<ShippingRate?> GetShippingRateByIdAsync(int id)
        {
            return await _context.ShippingRates
                .Include(sr => sr.Vendor)
                .FirstOrDefaultAsync(sr => sr.Id == id);
        }

        public async Task<IEnumerable<ShippingRate>> GetShippingRatesByVendorAsync(int vendorId)
        {
            return await _context.ShippingRates
                .Include(sr => sr.Vendor)
                .Where(sr => sr.VendorId == vendorId)
                .OrderBy(sr => sr.SourceCityCode)
                .ThenBy(sr => sr.DestinationCityCode)
                .ThenBy(sr => sr.MinWeight)
                .ToListAsync();
        }

        public async Task<IEnumerable<ShippingRate>> GetShippingRatesByCityCodesAsync(string sourceCityCode, string destinationCityCode)
        {
            return await _context.ShippingRates
                .Include(sr => sr.Vendor)
                .Where(sr => sr.SourceCityCode == sourceCityCode && sr.DestinationCityCode == destinationCityCode)
                .OrderBy(sr => sr.Vendor.name)
                .ThenBy(sr => sr.MinWeight)
                .ToListAsync();
        }

        public async Task<IEnumerable<ShippingRate>> SearchShippingRatesAsync(int? vendorId, string? sourceCityCode, string? destinationCityCode, decimal? weight)
        {
            var query = _context.ShippingRates
                .Include(sr => sr.Vendor)
                .AsQueryable();

            if (vendorId.HasValue)
            {
                query = query.Where(sr => sr.VendorId == vendorId.Value);
            }

            if (!string.IsNullOrWhiteSpace(sourceCityCode))
            {
                query = query.Where(sr => sr.SourceCityCode.Contains(sourceCityCode));
            }

            if (!string.IsNullOrWhiteSpace(destinationCityCode))
            {
                query = query.Where(sr => sr.DestinationCityCode.Contains(destinationCityCode));
            }

            if (weight.HasValue)
            {
                query = query.Where(sr => sr.MinWeight <= weight.Value && sr.MaxWeight >= weight.Value);
            }

            return await query
                .OrderBy(sr => sr.Vendor.name)
                .ThenBy(sr => sr.SourceCityCode)
                .ThenBy(sr => sr.DestinationCityCode)
                .ThenBy(sr => sr.MinWeight)
                .ToListAsync();
        }

        public async Task<IEnumerable<ShippingRate>> GetActiveShippingRatesAsync()
        {
            return await _context.ShippingRates
                .Include(sr => sr.Vendor)
                .Where(sr => sr.IsActive && !sr.IsDeleted)
                .OrderBy(sr => sr.Vendor.name)
                .ThenBy(sr => sr.SourceCityCode)
                .ThenBy(sr => sr.DestinationCityCode)
                .ThenBy(sr => sr.MinWeight)
                .ToListAsync();
        }

        public async Task<IEnumerable<ShippingRate>> GetApplicableShippingRatesAsync(string sourceCityCode, string destinationCityCode, decimal weight)
        {
            return await _context.ShippingRates
                .Include(sr => sr.Vendor)
                .Where(sr => sr.IsActive &&
                            !sr.IsDeleted &&
                            sr.SourceCityCode == sourceCityCode &&
                            sr.DestinationCityCode == destinationCityCode &&
                            sr.MinWeight <= weight &&
                            sr.MaxWeight >= weight)
                .OrderBy(sr => sr.Rate)
                .ToListAsync();
        }

        public async Task<ShippingRate> CreateShippingRateAsync(ShippingRate shippingRate)
        {
            shippingRate.IsDeleted = false;
            _context.ShippingRates.Add(shippingRate);
            await _context.SaveChangesAsync();
            return shippingRate;
        }

        public async Task<ShippingRate> UpdateShippingRateAsync(ShippingRate shippingRate)
        {
            _context.ShippingRates.Update(shippingRate);
            await _context.SaveChangesAsync();
            return shippingRate;
        }

        public async Task<bool> DeleteShippingRateAsync(int id)
        {
            var shippingRate = await _context.ShippingRates.FindAsync(id);
            if (shippingRate == null || shippingRate.IsDeleted)
            {
                return false;
            }

            _context.ShippingRates.Remove(shippingRate);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RestoreShippingRateAsync(int id)
        {
            var shippingRate = await _context.ShippingRates
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(sr => sr.Id == id && sr.IsDeleted);

            if (shippingRate == null)
            {
                return false;
            }

            shippingRate.IsDeleted = false;
            shippingRate.DeletedDate = null;
            shippingRate.DeletedBy = null;

            _context.ShippingRates.Update(shippingRate);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> HardDeleteShippingRateAsync(int id)
        {
            var shippingRate = await _context.ShippingRates
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(sr => sr.Id == id);

            if (shippingRate == null)
            {
                return false;
            }

            _context.ShippingRates.Remove(shippingRate);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ShippingRateExistsAsync(int id)
        {
            return await _context.ShippingRates.AnyAsync(sr => sr.Id == id);
        }

        public async Task<bool> ShippingRateConflictExistsAsync(int vendorId, string sourceCityCode, string destinationCityCode, decimal minWeight, decimal maxWeight, int? excludeShippingRateId = null)
        {
            var query = _context.ShippingRates
                .Where(sr => sr.VendorId == vendorId &&
                            sr.SourceCityCode == sourceCityCode &&
                            sr.DestinationCityCode == destinationCityCode &&
                            !sr.IsDeleted &&
                            ((sr.MinWeight >= minWeight && sr.MinWeight <= maxWeight) ||
                             (sr.MaxWeight >= minWeight && sr.MaxWeight <= maxWeight) ||
                             (sr.MinWeight <= minWeight && sr.MaxWeight >= maxWeight)));

            if (excludeShippingRateId.HasValue)
            {
                query = query.Where(sr => sr.Id != excludeShippingRateId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<bool> ToggleShippingRateStatusAsync(int id, bool isActive)
        {
            var shippingRate = await _context.ShippingRates.FindAsync(id);
            if (shippingRate == null || shippingRate.IsDeleted)
            {
                return false;
            }

            shippingRate.IsActive = isActive;
            _context.ShippingRates.Update(shippingRate);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}