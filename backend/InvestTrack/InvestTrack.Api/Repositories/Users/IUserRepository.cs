using InvestTrack.Api.Models;

namespace InvestTrack.Api.Repositories.Users {
    public interface IUserRepository {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdAsync(int id);
        Task<User> CreateAsync(User user);
    }
}