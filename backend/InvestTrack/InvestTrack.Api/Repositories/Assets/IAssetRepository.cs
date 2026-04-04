using InvestTrack.Api.Models;

namespace InvestTrack.Api.Repositories.Assets {
    public interface IAssetRepository {
        Task<List<Asset>> GetAllAsync();
        Task<Asset?> GetByIdAsync(int id);
        Task<Asset?> GetByTickerAsync(string ticker);
        Task<Asset> CreateAsync(Asset asset);
        Task UpdateAsync(Asset asset);
    }
}