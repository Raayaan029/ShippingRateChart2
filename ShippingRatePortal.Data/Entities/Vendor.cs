using ShippingRatePortal.Data.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShippingRatePortal.Data.Entities
{
    public class Vendor : DateTimeEntity, ISoftDeletable
    {
        public Vendor()
        {
            ShippingRates = new HashSet<ShippingRate>();
        }
        [Key]
        public int id { get; set; }
        public string name { get; set; }
        public string address { get; set; }
        public string contactNo { get; set; }
        public bool IsDeleted { get; set; } = false;
        public virtual ICollection<ShippingRate>? ShippingRates { get; set; }
        public virtual ApplicationUser ApplicationUser { get; set; }
    }
}