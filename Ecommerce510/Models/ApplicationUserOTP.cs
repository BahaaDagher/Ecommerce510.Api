using static System.Net.WebRequestMethods;

namespace Ecommerce510.Api.Models
{
    public class ApplicationUserOTP
    {
        public string Id { get; set; }
        public string ApplicationUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }
        public string OTP { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsValid { get; set; }
        public DateTime ValidTo { get; set; }
        public ApplicationUserOTP()
        {
        }
        public ApplicationUserOTP(string ApplicationUserId , string OTP)
        {
            Id = Guid.NewGuid().ToString();
            CreatedAt = DateTime.UtcNow;
            IsValid = true;
            ValidTo = DateTime.UtcNow.AddMinutes(30);
            this.ApplicationUserId = ApplicationUserId;
            this.OTP = OTP;
        }

    }
}
