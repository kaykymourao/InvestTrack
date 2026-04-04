using InvestTrack.Api.DTOs.Auth;
using InvestTrack.Api.Helpers;
using InvestTrack.Api.Models;
using InvestTrack.Api.Repositories.Users;

namespace InvestTrack.Api.Services.Auth {
    public class AuthService : IAuthService {
        private readonly IUserRepository _userRepository;

        public AuthService(IUserRepository userRepository) {
            _userRepository = userRepository;
        }

        public async Task<AuthResponseDto?> RegisterAsync(RegisterRequestDto request) {
            var normalizedEmail = request.Email.Trim().ToLower();

            var existingUser = await _userRepository.GetByEmailAsync(normalizedEmail);

            if (existingUser != null) {
                return null;
            }

            var user = new User {
                Name = request.Name.Trim(),
                Email = normalizedEmail,
                PasswordHash = PasswordHasher.Hash(request.Password),
                CreatedAt = DateTime.UtcNow
            };

            var createdUser = await _userRepository.CreateAsync(user);

            return new AuthResponseDto {
                Id = createdUser.Id,
                Name = createdUser.Name,
                Email = createdUser.Email
            };
        }

        public async Task<AuthResponseDto?> LoginAsync(LoginRequestDto request) {
            var normalizedEmail = request.Email.Trim().ToLower();

            var user = await _userRepository.GetByEmailAsync(normalizedEmail);

            if (user == null) {
                return null;
            }

            var isPasswordValid = PasswordHasher.Verify(request.Password, user.PasswordHash);

            if (!isPasswordValid) {
                return null;
            }

            return new AuthResponseDto {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
            };
        }
    }
}