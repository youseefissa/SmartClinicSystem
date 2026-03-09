using Microsoft.AspNetCore.Identity;

namespace SmartClinic.Domain.Entities
{
    public class AppUser : IdentityUser
    {
        public string? FullName { get; set; }
    }
}