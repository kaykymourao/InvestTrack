using InvestTrack.Api.DTOs.Portfolio;

namespace InvestTrack.Api.Services.Portfolio {
    public interface IPortfolioService {
        Task<List<PortfolioItemResponseDto>> GetByUserIdAsync(int userId);
    }
}