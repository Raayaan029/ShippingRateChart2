using Microsoft.EntityFrameworkCore;
using ShippingRatePortal.Data.Entities;
using ShippingRatePortal.Data.Repository.Interface;

namespace ShippingRatePortal.Data.Repository
{
    public class CityMappingRepository : ICityMappingRepository
    {
        private readonly AppDbContext _context;

        public CityMappingRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CityMapping>> GetAllCityMappingsAsync()
        {
            return await _context.CityMappings
                .OrderBy(c => c.Country)
                .ThenBy(c => c.CityName)
                .ToListAsync();
        }

        public async Task<CityMapping?> GetCityMappingByIdAsync(int id)
        {
            return await _context.CityMappings
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<CityMapping?> GetCityMappingByCodeAsync(string cityCode)
        {
            return await _context.CityMappings
                .FirstOrDefaultAsync(c => c.CityCode == cityCode);
        }

        public async Task<IEnumerable<CityMapping>> GetCityMappingsByCountryAsync(string country)
        {
            return await _context.CityMappings
                .Where(c => c.Country == country)
                .OrderBy(c => c.CityName)
                .ToListAsync();
        }

        public async Task<IEnumerable<CityMapping>> SearchCityMappingsAsync(string? cityCode, string? cityName, string? country)
        {
            var query = _context.CityMappings.AsQueryable();

            if (!string.IsNullOrWhiteSpace(cityCode))
            {
                query = query.Where(c => c.CityCode.Contains(cityCode));
            }

            if (!string.IsNullOrWhiteSpace(cityName))
            {
                query = query.Where(c => c.CityName.Contains(cityName));
            }

            if (!string.IsNullOrWhiteSpace(country))
            {
                query = query.Where(c => c.Country.Contains(country));
            }

            return await query
                .OrderBy(c => c.Country)
                .ThenBy(c => c.CityName)
                .ToListAsync();
        }

        public async Task<IEnumerable<CityMapping>> GetActiveCityMappingsAsync()
        {
            return await _context.CityMappings
                .Where(c => c.IsActive && !c.IsDeleted)
                .OrderBy(c => c.Country)
                .ThenBy(c => c.CityName)
                .ToListAsync();
        }

        public async Task<CityMapping> CreateCityMappingAsync(CityMapping cityMapping)
        {
            cityMapping.IsDeleted = false;
            cityMapping.CreatedDate = DateTime.Now;
            cityMapping.CreatedBy = "Admin";
            _context.CityMappings.Add(cityMapping);
            await _context.SaveChangesAsync();
            return cityMapping;
        }

        public async Task<CityMapping> UpdateCityMappingAsync(CityMapping cityMapping)
        {
            _context.CityMappings.Update(cityMapping);
            await _context.SaveChangesAsync();
            return cityMapping;
        }

        public async Task<bool> DeleteCityMappingAsync(int id)
        {
            var cityMapping = await _context.CityMappings.FindAsync(id);
            if (cityMapping == null || cityMapping.IsDeleted)
            {
                return false;
            }

            _context.CityMappings.Remove(cityMapping);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RestoreCityMappingAsync(int id)
        {
            var cityMapping = await _context.CityMappings
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(c => c.Id == id && c.IsDeleted);

            if (cityMapping == null)
            {
                return false;
            }

            cityMapping.IsDeleted = false;
            cityMapping.DeletedDate = null;
            cityMapping.DeletedBy = null;

            _context.CityMappings.Update(cityMapping);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> HardDeleteCityMappingAsync(int id)
        {
            var cityMapping = await _context.CityMappings
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cityMapping == null)
            {
                return false;
            }

            _context.CityMappings.Remove(cityMapping);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CityMappingExistsAsync(int id)
        {
            return await _context.CityMappings.AnyAsync(c => c.Id == id);
        }

        public async Task<bool> CityCodeExistsAsync(string cityCode, int? excludeCityMappingId = null)
        {
            var query = _context.CityMappings.Where(c => c.CityCode == cityCode && !c.IsDeleted);

            if (excludeCityMappingId.HasValue)
            {
                query = query.Where(c => c.Id != excludeCityMappingId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<bool> ToggleCityMappingStatusAsync(int id, bool isActive)
        {
            var cityMapping = await _context.CityMappings.FindAsync(id);
            if (cityMapping == null || cityMapping.IsDeleted)
            {
                return false;
            }

            cityMapping.IsActive = isActive;
            _context.CityMappings.Update(cityMapping);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}