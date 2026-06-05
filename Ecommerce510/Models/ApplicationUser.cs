using Microsoft.AspNetCore.Identity;

namespace Ecommerce510.Api.Models
{
    public class ApplicationUser :IdentityUser
    {
        public string Name { get; set; } = string.Empty;    
        public string? Address { get; set; }
    }
}
