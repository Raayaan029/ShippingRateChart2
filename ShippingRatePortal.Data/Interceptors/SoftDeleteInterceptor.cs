using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using ShippingRatePortal.Data.Entities;

namespace ShippingRatePortal.Data.Interceptors
{
    public class SoftDeleteInterceptor : SaveChangesInterceptor
    {
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            if (eventData.Context is null)
            {
                return base.SavingChangesAsync(eventData, result, cancellationToken);
            }

            var softDeleteEntries = eventData.Context.ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Deleted && e.Entity is Vendor);

            foreach (var entry in softDeleteEntries)
            {
                entry.State = EntityState.Modified;
                var vendor = (Vendor)entry.Entity;
                vendor.IsDeleted = true;
                vendor.DeletedDate = DateTime.UtcNow;
                vendor.DeletedBy = "System"; // You can set current user here
            }

            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }
    }
}