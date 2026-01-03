using ShippingRatePortal.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShippingRatePortal.Data.Repository.Interface
{
    public interface IRawShippingRateRepository
    {
        Task<IEnumerable<RawShippingRate>> GetByImportIdAsync(int importId);
        Task<RawShippingRate> CreateAsync(RawShippingRate rawShippingRate);
        Task<IEnumerable<RawShippingRate>> CreateBulkAsync(IEnumerable<RawShippingRate> rawShippingRates);
        Task<RawShippingRate> UpdateAsync(RawShippingRate rawShippingRate);
        Task<bool> MarkAsProcessedAsync(int id);
        Task<IEnumerable<RawShippingRate>> GetUnprocessedByImportIdAsync(int importId);
        Task<bool> HasDuplicatesAsync(int importId);
        Task<IEnumerable<RawShippingRate>> GetDuplicatesAsync(int importId);
        Task<bool> HasWeightConflictsAsync(int importId);
    }
}
