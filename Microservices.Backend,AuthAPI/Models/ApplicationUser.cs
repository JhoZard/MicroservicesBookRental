using Microsoft.AspNetCore.Identity;

namespace Microservices.Backend_AuthAPI.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Name { get; set; }
    }
}
