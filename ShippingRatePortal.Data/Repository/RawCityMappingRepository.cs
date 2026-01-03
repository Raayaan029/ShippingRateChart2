using Microsoft.EntityFrameworkCore;
using ShippingRatePortal.Data.Entities;
using ShippingRatePortal.Data.Repository.Interface;

namespace ShippingRatePortal.Data.Repository
{
    public class RawCityMappingRepository : IRawCityMappingRepository
    {
        private readonly AppDbContext _context;

        public RawCityMappingRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<RawCityMapping>> GetByImportIdAsync(int importId)
        {
            return await _context.RawCityMappings
                .Where(r => r.RawExcelImportId == importId)
                .OrderBy(r => r.Id)
                .ToListAsync();
        }

        public async Task<RawCityMapping> CreateAsync(RawCityMapping rawCityMapping)
        {
            _context.RawCityMappings.Add(rawCityMapping);
            await _context.SaveChangesAsync();
            return rawCityMapping;
        }

        public async Task<IEnumerable<RawCityMapping>> CreateBulkAsync(IEnumerable<RawCityMapping> rawCityMappings)
        {
            _context.RawCityMappings.AddRange(rawCityMappings);
            await _context.SaveChangesAsync();
            return rawCityMappings;
        }

        public async Task<RawCityMapping> UpdateAsync(RawCityMapping rawCityMapping)
        {
            _context.RawCityMappings.Update(rawCityMapping);
            await _context.SaveChangesAsync();
            return rawCityMapping;
        }

        public async Task<bool> MarkAsProcessedAsync(int id)
        {
            var rawMapping = await _context.RawCityMappings.FindAsync(id);
            if (rawMapping == null)
                return false;

            rawMapping.IsProcessed = true;
            _context.RawCityMappings.Update(rawMapping);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<RawCityMapping>> GetUnprocessedByImportIdAsync(int importId)
        {
            return await _context.RawCityMappings
                .Where(r => r.RawExcelImportId == importId && !r.IsProcessed && !r.HasError)
                .ToListAsync();
        }

        public async Task<bool> HasDuplicatesAsync(int importId)
        {
            var duplicates = await _context.RawCityMappings
                .Where(r => r.RawExcelImportId == importId && !r.IsProcessed)
                .GroupBy(r => r.CityCode)
                .Where(g => g.Count() > 1)
                .AnyAsync();

            return duplicates;
        }

        public async Task<IEnumerable<RawCityMapping>> GetDuplicatesAsync(int importId)
        {
            var cityCodesWithDuplicates = await _context.RawCityMappings
                .Where(r => r.RawExcelImportId == importId && !r.IsProcessed)
                .GroupBy(r => r.CityCode)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToListAsync();

            return await _context.RawCityMappings
                .Where(r => r.RawExcelImportId == importId &&
                           cityCodesWithDuplicates.Contains(r.CityCode) &&
                           !r.IsProcessed)
                .ToListAsync();
        }
    }
}