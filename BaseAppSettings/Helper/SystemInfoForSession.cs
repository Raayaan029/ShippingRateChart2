using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BaseAppSettings.Utility.Enum;

namespace BaseAppSettings.Helper
{
    public class SystemInfoForSession
    {
        public string UserCode { get; set; }
        public string? FullName { get; set; }
        public string? ProfilePic { get; set; }
        public int? VendorId { get; set; }
        public EnumUserType UserType { get; set; }
        public DateTime SysDateEng => DateTime.Now;
        public bool IsSuperAdmin => UserType == EnumUserType.SuperAdmin;
        public bool IsVendor => UserType == EnumUserType.Vendor;
        public bool IsGeneralUser => UserType == EnumUserType.GeneralUser;
        public SystemInfoForSession()
        {

        }
    }

}