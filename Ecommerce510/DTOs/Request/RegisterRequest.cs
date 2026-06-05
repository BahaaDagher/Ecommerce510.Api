using System.ComponentModel.DataAnnotations;

namespace Ecommerce510.Api.DTOs.Request
{
    public class RegisterRequest
    {
        public string Name { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
        [DataType(DataType.Password) , Compare(nameof(Password))]
        public string ConfirmPassword { get; set; } = string.Empty;
        public string? Address{ get; set; }

    }
}
