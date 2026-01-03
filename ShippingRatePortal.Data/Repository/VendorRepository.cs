using Microsoft.EntityFrameworkCore;
using ShippingRatePortal.Data.Entities;
using ShippingRatePortal.Data.Repository.Interface;

namespace ShippingRatePortal.Data.Repository
{
    public class VendorRepository : IVendorRepository
    {
        private readonly AppDbContext _context;

        public VendorRepository(AppDbContext context)
        {
            _context = context;
        }

        // All your existing GET methods will automatically exclude soft-deleted vendors
        // due to the global query filter

        public async Task<IEnumerable<Vendor>> GetAllVendorsAsync()
        {
            return await _context.Vendors
                .Include(v => v.ShippingRates)
                .Include(v => v.ApplicationUser)
                .ToListAsync();
        }

        public async Task<Vendor?> GetVendorByIdAsync(int id)
        {
            return await _context.Vendors
                .Include(v => v.ShippingRates)
                .Include(v => v.ApplicationUser)
                .FirstOrDefaultAsync(v => v.id == id);
        }

        // Add method to include soft-deleted vendors when needed
        public async Task<Vendor?> GetVendorByIdIncludeDeletedAsync(int id)
        {
            return await _context.Vendors
                .IgnoreQueryFilters() // This bypasses the soft delete filter
                .Include(v => v.ShippingRates)
                .Include(v => v.ApplicationUser)
                .FirstOrDefaultAsync(v => v.id == id);
        }

        public async Task<IEnumerable<Vendor>> GetAllVendorsIncludeDeletedAsync()
        {
            return await _context.Vendors
                .IgnoreQueryFilters()
                .Include(v => v.ShippingRates)
                .Include(v => v.ApplicationUser)
                .ToListAsync();
        }

        // Your other existing methods remain the same...
        public async Task<Vendor?> GetVendorByUserIdAsync(string userId)
        {
            return await _context.Vendors
                .Include(v => v.ShippingRates)
                .Include(v => v.ApplicationUser)
                .FirstOrDefaultAsync(v => v.ApplicationUser != null && v.ApplicationUser.Id == userId);
        }

        public async Task<Vendor?> GetVendorByContactNoAsync(string contactNo)
        {
            return await _context.Vendors
                .FirstOrDefaultAsync(v => v.contactNo == contactNo);
        }

        public async Task<IEnumerable<Vendor>> SearchVendorsAsync(string? name, string? contactNo)
        {
            var query = _context.Vendors.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(v => v.name.Contains(name));
            }

            if (!string.IsNullOrWhiteSpace(contactNo))
            {
                query = query.Where(v => v.contactNo.Contains(contactNo));
            }

            return await query
                .Include(v => v.ShippingRates)
                .Include(v => v.ApplicationUser)
                .ToListAsync();
        }

        public async Task<Vendor> CreateVendorAsync(Vendor vendor)
        {
            vendor.IsDeleted = false; // Ensure new vendors are not deleted
            vendor.CreatedDate = DateTime.Now;
            vendor.CreatedBy = "Admin";
            _context.Vendors.Add(vendor);
            await _context.SaveChangesAsync();
            return vendor;
        }

        public async Task<Vendor> UpdateVendorAsync(Vendor vendor)
        {
            _context.Vendors.Update(vendor);
            await _context.SaveChangesAsync();
            return vendor;
        }

        // UPDATED: Soft delete implementation
        public async Task<bool> DeleteVendorAsync(int id)
        {
            var vendor = await _context.Vendors.FindAsync(id);
            if (vendor == null || vendor.IsDeleted)
            {
                return false;
            }

            // The interceptor will handle the soft delete automatically
            _context.Vendors.Remove(vendor);
            await _context.SaveChangesAsync();
            return true;
        }

        // NEW: Method to permanently delete a vendor (hard delete)
        public async Task<bool> HardDeleteVendorAsync(int id)
        {
            var vendor = await _context.Vendors
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(v => v.id == id);

            if (vendor == null)
            {
                return false;
            }

            _context.Vendors.Remove(vendor);
            await _context.SaveChangesAsync();
            return true;
        }

        // NEW: Method to restore a soft-deleted vendor
        public async Task<bool> RestoreVendorAsync(int id)
        {
            var vendor = await _context.Vendors
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(v => v.id == id && v.IsDeleted);

            if (vendor == null)
            {
                return false;
            }

            vendor.IsDeleted = false;
            vendor.DeletedDate = null;
            vendor.DeletedBy = null;

            _context.Vendors.Update(vendor);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> VendorExistsAsync(int id)
        {
            return await _context.Vendors.AnyAsync(v => v.id == id);
        }

        // Update contact number check to exclude soft-deleted vendors
        public async Task<bool> ContactNoExistsAsync(string contactNo, int? excludeVendorId = null)
        {
            var query = _context.Vendors.Where(v => v.contactNo == contactNo && !v.IsDeleted);

            if (excludeVendorId.HasValue)
            {
                query = query.Where(v => v.id != excludeVendorId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<int> GetShippingRateCountAsync(int vendorId)
        {
            return await _context.ShippingRates.CountAsync(sr => sr.VendorId == vendorId);
        }

        public async Task<IEnumerable<ShippingRate>> GetVendorShippingRatesAsync(int vendorId)
        {
            return await _context.ShippingRates
                .Where(sr => sr.VendorId == vendorId)
                .ToListAsync();
        }
    }
}