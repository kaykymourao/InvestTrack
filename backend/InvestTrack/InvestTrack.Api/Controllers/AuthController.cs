using InvestTrack.Api.DTOs.Auth;
using InvestTrack.Api.Services.Auth;
using Microsoft.AspNetCore.Mvc;

namespace InvestTrack.Api.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService) {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterRequestDto request) {
            var result = await _authService.RegisterAsync(request);

            if (result == null) {
                return BadRequest(new { message = "Já existe um usuário cadastrado com esse e-mail." });
            }

            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginRequestDto request) {
            var result = await _authService.LoginAsync(request);

            if (result == null) {
                return Unauthorized(new { message = "E-mail ou senha inválidos." });
            }

            return Ok(result);
        }
    }
}