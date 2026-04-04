using InvestTrack.Api.Models;

namespace InvestTrack.Api.Repositories.Operations {
    public interface IOperationRepository {
        Task<Operation> CreateAsync(Operation operation);
        Task<List<Operation>> GetByUserIdAsync(int userId);
    }
}