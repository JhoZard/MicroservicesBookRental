using Microservices.FrontEnd.Web.Models;
using Microservices.FrontEnd.Web.Models.AuthDto;

namespace Microservices.FrontEnd.Web.Service.IService
{
    public interface IAuthService
    {
        Task<ResponseDto?> LoginAsync(LoginRequestDto requestDto);
        Task<ResponseDto?> RegisterAsync(RegistrationRequestDto registrationRequestDto);
        Task<ResponseDto?> AssignRoleAsync(RegistrationRequestDto registrationRequestDto);
    }
}
