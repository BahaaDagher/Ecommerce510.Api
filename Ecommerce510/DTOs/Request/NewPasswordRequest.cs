using System.ComponentModel.DataAnnotations;

namespace Ecommerce510.Api.DTOs.Request
{
    public class NewPasswordRequest
    {
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [DataType(DataType.Password) , Compare(nameof(Password))]
        public string ConfirmPassword { get; set; }
        public string UserId { get; set; }

    }
}
