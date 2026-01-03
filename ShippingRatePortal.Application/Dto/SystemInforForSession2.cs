namespace ShippingRatePortal.Application.Dto
{
    public class SystemInfoForSession2
    {
        public string UserCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string ProfilePic { get; set; } = string.Empty;
        public int? VendorId { get; set; }
        public string UserType { get; set; } = string.Empty;
        public bool IsSuperAdmin { get; set; }
        public bool IsVendor { get; set; }
        public bool IsGeneralUser { get; set; }
        public string UserName { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new List<string>();
    }
}