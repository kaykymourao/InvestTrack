using InvestTrack.Api.DTOs.Assets;

namespace InvestTrack.Api.Services.Assets {
    public interface IAssetService {
        Task<List<AssetResponseDto>> GetAllAsync();
        Task<AssetResponseDto?> GetByIdAsync(int id);
        Task<AssetResponseDto?> CreateAsync(CreateAssetRequestDto request);
        Task<bool> UpdatePriceAsync(int id, UpdateAssetPriceRequestDto request);
    }
}