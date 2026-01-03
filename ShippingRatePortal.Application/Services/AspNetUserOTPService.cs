using AutoMapper;
using BaseAppSettings;
using ShippingRatePortal.Data.Entities;
using ShippingRatePortal.Data.Repository;

namespace ShippingRatePortal.Application.Services
{
    public class AspNetUserOTPService
    {

        public IAspNetUserOTPRepository _aspNetUserOTPRepository;
        public IHttpContextAccessor _contextAccessor;
        private readonly IMapper _mapper;
        public AspNetUserOTPService(
            IAspNetUserOTPRepository aspNetUserOTPRepository,
            IHttpContextAccessor contextAccessor,
            IMapper mapper)
        {
            _aspNetUserOTPRepository = aspNetUserOTPRepository;
            _contextAccessor = contextAccessor;
            _mapper = mapper;
        }

        public static string GenerateOTP()
        {
            Random random = new Random();
            int otp = random.Next(100000, 999999);
            return otp.ToString();
        }
        /*public async Task Create(Customer data)
        {
            try
            {
                var OTP = GenerateOTP();

                var newUserOTP = new AspNetUserOTP
                {
                    UserName = data.FirstName,
                    Email = data.AccountEmailAddress,
                    OTP = OTP,
                    CreatedBy = "admin",
                    CreatedDate = DateTime.Now,
                    IsAlreadyUsed = false,
                    ExiryDate = DateTime.UtcNow.AddMinutes(5)
                };
                await _aspNetUserOTPRepository.Add(newUserOTP);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }

        }*/

        public async Task<string> GetOTPByUserEmail(string email)
        {
            return _aspNetUserOTPRepository.GetByUserEmail(email).ToList().Select(x => x.OTP).ToString();
        }

    }
}
