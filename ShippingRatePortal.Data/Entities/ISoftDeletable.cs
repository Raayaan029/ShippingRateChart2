namespace ShippingRatePortal.Data.Entities
{
    public interface ISoftDeletable
    {
        bool IsDeleted { get; set; }
    }
}