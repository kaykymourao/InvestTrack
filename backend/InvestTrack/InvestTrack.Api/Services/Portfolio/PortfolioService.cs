using InvestTrack.Api.DTOs.Portfolio;
using InvestTrack.Api.Repositories.Portfolio;

namespace InvestTrack.Api.Services.Portfolio {
    public class PortfolioService : IPortfolioService {
        private readonly IPortfolioRepository _portfolioRepository;

        public PortfolioService(IPortfolioRepository portfolioRepository) {
            _portfolioRepository = portfolioRepository;
        }

        public async Task<List<PortfolioItemResponseDto>> GetByUserIdAsync(int userId) {
            var items = await _portfolioRepository.GetByUserIdAsync(userId);

            return items.Select(item => {
                var currentPrice = item.Asset?.CurrentPrice ?? 0;
                var currentValue = item.Quantity * currentPrice;
                var investedAmount = item.InvestedAmount;

                decimal profitabilityPercentage = 0;

                if (investedAmount > 0) {
                    profitabilityPercentage = ((currentValue - investedAmount) / investedAmount) * 100;
                }

                return new PortfolioItemResponseDto {
                    AssetId = item.AssetId,
                    Ticker = item.Asset?.Ticker ?? string.Empty,
                    AssetName = item.Asset?.Name ?? string.Empty,
                    Quantity = item.Quantity,
                    AveragePrice = item.AveragePrice,
                    CurrentPrice = currentPrice,
                    InvestedAmount = investedAmount,
                    CurrentValue = currentValue,
                    ProfitabilityPercentage = Math.Round(profitabilityPercentage, 2),
                    Pl = item.Asset?.Pl,
                    Dy = item.Asset?.Dy
                };
            }).ToList();
        }
    }
}