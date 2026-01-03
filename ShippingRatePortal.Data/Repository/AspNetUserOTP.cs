using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShippingRatePortal.Data.Entities;

namespace ShippingRatePortal.Data.Entities
{
    public class AspNetUserOTP : DateTimeEntity
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string OTP { get; set; }
        public DateTime ExiryDate { get; set; }
        public bool IsAlreadyUsed { get; set; }
    }
}
