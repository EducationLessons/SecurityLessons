using Microsoft.AspNetCore.Identity;

namespace SecurityApp.API.Models
{
    public class AppUser : IdentityUser<Guid>
    {
        public int Gender { get; set; }
        public string? City { get; set; }

        public UserDetail UserDetail { get; set; }
    }
}
