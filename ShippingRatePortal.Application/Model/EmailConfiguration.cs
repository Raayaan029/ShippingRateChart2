namespace ShippingRatePortal.Application.Model
{


    public class EmailConfiguration
    {
        public string MailServerName { get; set; } = null!;
        public int ServerPort { get; set; }
        public string EmailAddress { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string FromUserName { get; set; } = null!;
        public bool UseSsl { get; set; }
        //public string PopServer { get; set; }
        //public int PopPort { get; set; }
        //public bool UseSSl { get; set; }



    }
}