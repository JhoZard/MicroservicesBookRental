using Microservices.Backend_AuthAPI.Models;

namespace Microservices.Backend_AuthAPI.Services.IServices
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(ApplicationUser applicationuser, IEnumerable<string> roles);
    }
}
