using InvestTrack.Api.DTOs.Assets;
using InvestTrack.Api.Models;
using InvestTrack.Api.Repositories.Assets;

namespace InvestTrack.Api.Services.Assets {
    public class AssetService : IAssetService {
        private readonly IAssetRepository _assetRepository;

        public AssetService(IAssetRepository assetRepository) {
            _assetRepository = assetRepository;
        }

        public async Task<List<AssetResponseDto>> GetAllAsync() {
            var assets = await _assetRepository.GetAllAsync();

            return assets.Select(MapToResponseDto).ToList();
        }

        public async Task<AssetResponseDto?> GetByIdAsync(int id) {
            var asset = await _assetRepository.GetByIdAsync(id);

            if (asset == null) {
                return null;
            }

            return MapToResponseDto(asset);
        }

        public async Task<AssetResponseDto?> CreateAsync(CreateAssetRequestDto request) {
            var existingAsset = await _assetRepository.GetByTickerAsync(request.Ticker.Trim().ToUpper());

            if (existingAsset != null) {
                return null;
            }

            var asset = new Asset {
                Ticker = request.Ticker.Trim().ToUpper(),
                Name = request.Name.Trim(),
                CurrentPrice = request.CurrentPrice,
                Pl = request.Pl,
                Dy = request.Dy,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var createdAsset = await _assetRepository.CreateAsync(asset);

            return MapToResponseDto(createdAsset);
        }

        public async Task<bool> UpdatePriceAsync(int id, UpdateAssetPriceRequestDto request) {
            var asset = await _assetRepository.GetByIdAsync(id);

            if (asset == null) {
                return false;
            }

            asset.CurrentPrice = request.CurrentPrice;
            asset.UpdatedAt = DateTime.UtcNow;

            await _assetRepository.UpdateAsync(asset);

            return true;
        }

        private static AssetResponseDto MapToResponseDto(Asset asset) {
            return new AssetResponseDto {
                Id = asset.Id,
                Ticker = asset.Ticker,
                Name = asset.Name,
                CurrentPrice = asset.CurrentPrice,
                Pl = asset.Pl,
                Dy = asset.Dy
            };
        }
    }
}