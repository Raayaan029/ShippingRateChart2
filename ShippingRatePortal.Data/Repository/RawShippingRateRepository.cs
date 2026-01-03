using Microsoft.EntityFrameworkCore;
using ShippingRatePortal.Data.Entities;
using ShippingRatePortal.Data.Repository.Interface;

namespace ShippingRatePortal.Data.Repository
{
    public class RawShippingRateRepository : IRawShippingRateRepository
    {
        private readonly AppDbContext _context;

        public RawShippingRateRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<RawShippingRate>> GetByImportIdAsync(int importId)
        {
            return await _context.RawShippingRates
                .Include(r => r.Vendor)
                .Where(r => r.RawExcelImportId == importId)
                .OrderBy(r => r.Id)
                .ToListAsync();
        }

        public async Task<RawShippingRate> CreateAsync(RawShippingRate rawShippingRate)
        {
            _context.RawShippingRates.Add(rawShippingRate);
            await _context.SaveChangesAsync();
            return rawShippingRate;
        }

        public async Task<IEnumerable<RawShippingRate>> CreateBulkAsync(IEnumerable<RawShippingRate> rawShippingRates)
        {
            _context.RawShippingRates.AddRange(rawShippingRates);
            await _context.SaveChangesAsync();
            return rawShippingRates;
        }

        public async Task<RawShippingRate> UpdateAsync(RawShippingRate rawShippingRate)
        {
            _context.RawShippingRates.Update(rawShippingRate);
            await _context.SaveChangesAsync();
            return rawShippingRate;
        }

        public async Task<bool> MarkAsProcessedAsync(int id)
        {
            var rawRate = await _context.RawShippingRates.FindAsync(id);
            if (rawRate == null)
                return false;

            rawRate.IsProcessed = true;
            _context.RawShippingRates.Update(rawRate);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<RawShippingRate>> GetUnprocessedByImportIdAsync(int importId)
        {
            return await _context.RawShippingRates
                .Where(r => r.RawExcelImportId == importId && !r.IsProcessed && !r.HasError)
                .ToListAsync();
        }

        public async Task<bool> HasDuplicatesAsync(int importId)
        {
            var duplicates = await _context.RawShippingRates
                .Where(r => r.RawExcelImportId == importId && !r.IsProcessed)
                .GroupBy(r => new { r.VendorId, r.SourceCityCode, r.DestinationCityCode, r.MinWeight, r.MaxWeight })
                .Where(g => g.Count() > 1)
                .AnyAsync();

            return duplicates;
        }

        public async Task<IEnumerable<RawShippingRate>> GetDuplicatesAsync(int importId)
        {
            var duplicateKeys = await _context.RawShippingRates
                .Where(r => r.RawExcelImportId == importId && !r.IsProcessed)
                .GroupBy(r => new { r.VendorId, r.SourceCityCode, r.DestinationCityCode, r.MinWeight, r.MaxWeight })
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToListAsync();

            return await _context.RawShippingRates
                .Where(r => r.RawExcelImportId == importId &&
                           duplicateKeys.Contains(new { r.VendorId, r.SourceCityCode, r.DestinationCityCode, r.MinWeight, r.MaxWeight }) &&
                           !r.IsProcessed)
                .ToListAsync();
        }

        public async Task<bool> HasWeightConflictsAsync(int importId)
        {
            var rawRates = await _context.RawShippingRates
                .Where(r => r.RawExcelImportId == importId && !r.IsProcessed)
                .ToListAsync();

            // Check for overlapping weight ranges for same vendor and route
            var conflicts = rawRates
                .GroupBy(r => new { r.VendorId, r.SourceCityCode, r.DestinationCityCode })
                .Any(g => g.Any(r1 =>
                    g.Any(r2 => r1.Id != r2.Id &&
                               ((r1.MinWeight >= r2.MinWeight && r1.MinWeight <= r2.MaxWeight) ||
                                (r1.MaxWeight >= r2.MinWeight && r1.MaxWeight <= r2.MaxWeight) ||
                                (r1.MinWeight <= r2.MinWeight && r1.MaxWeight >= r2.MaxWeight)))));

            return conflicts;
        }
    }
}