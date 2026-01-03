using ShippingRatePortal.Data.Entities;

namespace ShippingRatePortal.Data.Repository.Interface
{


    public interface IRawCityMappingRepository
    {
        Task<IEnumerable<RawCityMapping>> GetByImportIdAsync(int importId);
        Task<RawCityMapping> CreateAsync(RawCityMapping rawCityMapping);
        Task<IEnumerable<RawCityMapping>> CreateBulkAsync(IEnumerable<RawCityMapping> rawCityMappings);
        Task<RawCityMapping> UpdateAsync(RawCityMapping rawCityMapping);
        Task<bool> MarkAsProcessedAsync(int id);
        Task<IEnumerable<RawCityMapping>> GetUnprocessedByImportIdAsync(int importId);
        Task<bool> HasDuplicatesAsync(int importId);
        Task<IEnumerable<RawCityMapping>> GetDuplicatesAsync(int importId);
    }

    
}