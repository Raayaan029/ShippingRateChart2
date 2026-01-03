using ShippingRatePortal.Data.Entities;

namespace ShippingRatePortal.Data.Repository.Interface
{
    public interface IRawExcelImportRepository
    {
        Task<IEnumerable<RawExcelImport>> GetAllImportsAsync();
        Task<RawExcelImport?> GetImportByIdAsync(int id);
        Task<RawExcelImport> CreateImportAsync(RawExcelImport import);
        Task<RawExcelImport> UpdateImportAsync(RawExcelImport import);
        Task<bool> DeleteImportAsync(int id);
        Task<IEnumerable<RawExcelImport>> GetPendingImportsAsync();
    }
}