using InvestTrack.Api.DTOs.Auth;

namespace InvestTrack.Api.Services.Auth {
    public interface IAuthService {
        Task<AuthResponseDto?> RegisterAsync(RegisterRequestDto request);
        Task<AuthResponseDto?> LoginAsync(LoginRequestDto request);
    }
}