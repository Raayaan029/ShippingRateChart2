using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShippingRatePortal.Data.Entities;

namespace ShippingRatePortal.Data.Repository.Interface
{
    public interface IVendorRepository
    {
        Task<IEnumerable<Vendor>> GetAllVendorsAsync();
        Task<Vendor?> GetVendorByIdAsync(int id);
        Task<Vendor?> GetVendorByUserIdAsync(string userId);
        Task<Vendor?> GetVendorByContactNoAsync(string contactNo);
        Task<IEnumerable<Vendor>> SearchVendorsAsync(string? name, string? contactNo);
        Task<Vendor> CreateVendorAsync(Vendor vendor);
        Task<Vendor> UpdateVendorAsync(Vendor vendor);
        Task<bool> DeleteVendorAsync(int id);
        Task<bool> VendorExistsAsync(int id);
        Task<bool> ContactNoExistsAsync(string contactNo, int? excludeVendorId = null);
        Task<int> GetShippingRateCountAsync(int vendorId);
        Task<IEnumerable<ShippingRate>> GetVendorShippingRatesAsync(int vendorId);
    }
}