using InvestTrack.Api.Models;

namespace InvestTrack.Api.Repositories.Portfolio {
    public interface IPortfolioRepository {
        Task<List<PortfolioItem>> GetByUserIdAsync(int userId);
        Task<PortfolioItem?> GetByUserIdAndAssetIdAsync(int userId, int assetId);
        Task<PortfolioItem> CreateAsync(PortfolioItem portfolioItem);
        Task UpdateAsync(PortfolioItem portfolioItem);
        Task DeleteAsync(PortfolioItem portfolioItem);
    }
}