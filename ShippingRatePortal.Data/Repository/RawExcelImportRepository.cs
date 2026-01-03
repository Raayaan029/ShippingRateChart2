using Microsoft.EntityFrameworkCore;
using ShippingRatePortal.Data.Entities;
using ShippingRatePortal.Data.Repository.Interface;

namespace ShippingRatePortal.Data.Repository
{
    public class RawExcelImportRepository : IRawExcelImportRepository
    {
        private readonly AppDbContext _context;

        public RawExcelImportRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<RawExcelImport>> GetAllImportsAsync()
        {
            return await _context.RawExcelImports
                .OrderByDescending(i => i.CreatedDate)
                .ToListAsync();
        }

        public async Task<RawExcelImport?> GetImportByIdAsync(int id)
        {
            return await _context.RawExcelImports
                .Include(i => i.RawCityMappings)
                .Include(i => i.RawShippingRates)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<RawExcelImport> CreateImportAsync(RawExcelImport import)
        {
            _context.RawExcelImports.Add(import);
            await _context.SaveChangesAsync();
            return import;
        }

        public async Task<RawExcelImport> UpdateImportAsync(RawExcelImport import)
        {
            _context.RawExcelImports.Update(import);
            await _context.SaveChangesAsync();
            return import;
        }

        public async Task<bool> DeleteImportAsync(int id)
        {
            var import = await _context.RawExcelImports.FindAsync(id);
            if (import == null || import.IsDeleted)
                return false;

            _context.RawExcelImports.Remove(import);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<RawExcelImport>> GetPendingImportsAsync()
        {
            return await _context.RawExcelImports
                .Where(i => i.ImportStatus == "Pending" || i.ImportStatus == "Processing")
                .OrderBy(i => i.CreatedDate)
                .ToListAsync();
        }
    }
}