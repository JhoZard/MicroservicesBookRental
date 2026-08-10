using Microservices.Backend.CouponAPI.Models.Dto;
using Microservices.Backend_AuthAPI.Models.Dto;
using Microservices.Backend_AuthAPI.Services.IServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Microservices.Backend_AuthAPI.Controllers
{
    public class AuthAPIController : ControllerBase
    {
        private readonly IAuthService _aurhService;
        protected ResponseDto _responseDto;

        public AuthAPIController(IAuthService authServices)
        {
            _aurhService = authServices;
            _responseDto = new ResponseDto();
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegistrationRequestDto registrationRequestDto)
        {
            var errorMessage = await _aurhService.Register(registrationRequestDto);
            if (!string.IsNullOrEmpty(errorMessage))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = errorMessage;
                return BadRequest(_responseDto);
            }

            _responseDto.IsSuccess = true;
            return Ok(_responseDto);

        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequestDto)
        {
            var loginResponse = await _aurhService.Login(loginRequestDto);
            if (loginResponse.User == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Usuario o contraseña incorrecta";
                return BadRequest(_responseDto);
            }

            _responseDto.Result = loginResponse;
            return Ok(_responseDto);

        }

        [HttpPost("assignRole")]
        public async Task<IActionResult> AssignRole([FromBody] RegistrationRequestDto registrationRequestDto)
        {
            var assignRoleSuccess = await _aurhService.AssignRole(registrationRequestDto.Email, registrationRequestDto.Role);
            if (!assignRoleSuccess)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Error al asignar rol";
                return BadRequest(_responseDto);
            }

            _responseDto.IsSuccess = true;
            return Ok(_responseDto);
        }
    }
}
