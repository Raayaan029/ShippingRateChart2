using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShippingRatePortal.Data.Entities
{
    public class EmailLog
    {
        public int Id { get; set; }
        public string subject { get; set; }
        public string from { get; set; }
        public string to { get; set; }
        public string message { get; set; }
        public DateTime date { get; set; }
        public bool? emailSend { get; set; }
    }
}