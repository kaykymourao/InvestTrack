using InvestTrack.Api.DTOs.Dashboard;
using InvestTrack.Api.Repositories.Portfolio;

namespace InvestTrack.Api.Services.Dashboard {
    public class DashboardService : IDashboardService {
        private readonly IPortfolioRepository _portfolioRepository;

        public DashboardService(IPortfolioRepository portfolioRepository) {
            _portfolioRepository = portfolioRepository;
        }

        public async Task<PortfolioSummaryResponseDto> GetPortfolioSummaryAsync(int userId) {
            var items = await _portfolioRepository.GetByUserIdAsync(userId);

            if (!items.Any()) {
                return new PortfolioSummaryResponseDto {
                    TotalInvested = 0,
                    TotalCurrentValue = 0,
                    TotalProfitabilityPercentage = 0,
                    TotalAssets = 0,
                    BestPerformerTicker = string.Empty,
                    BestPerformerPercentage = 0,
                    WorstPerformerTicker = string.Empty,
                    WorstPerformerPercentage = 0
                };
            }

            var assetSummaries = items.Select(item => {
                var currentPrice = item.Asset?.CurrentPrice ?? 0;
                var currentValue = item.Quantity * currentPrice;
                var investedAmount = item.InvestedAmount;

                decimal profitabilityPercentage = 0;

                if (investedAmount > 0) {
                    profitabilityPercentage = ((currentValue - investedAmount) / investedAmount) * 100;
                }

                return new {
                    Ticker = item.Asset?.Ticker ?? string.Empty,
                    InvestedAmount = investedAmount,
                    CurrentValue = currentValue,
                    ProfitabilityPercentage = Math.Round(profitabilityPercentage, 2)
                };
            }).ToList();

            var totalInvested = assetSummaries.Sum(x => x.InvestedAmount);
            var totalCurrentValue = assetSummaries.Sum(x => x.CurrentValue);

            decimal totalProfitabilityPercentage = 0;

            if (totalInvested > 0) {
                totalProfitabilityPercentage = ((totalCurrentValue - totalInvested) / totalInvested) * 100;
            }

            var bestPerformer = assetSummaries
                .OrderByDescending(x => x.ProfitabilityPercentage)
                .First();

            var worstPerformer = assetSummaries
                .OrderBy(x => x.ProfitabilityPercentage)
                .First();

            return new PortfolioSummaryResponseDto {
                TotalInvested = Math.Round(totalInvested, 2),
                TotalCurrentValue = Math.Round(totalCurrentValue, 2),
                TotalProfitabilityPercentage = Math.Round(totalProfitabilityPercentage, 2),
                TotalAssets = assetSummaries.Count,
                BestPerformerTicker = bestPerformer.Ticker,
                BestPerformerPercentage = bestPerformer.ProfitabilityPercentage,
                WorstPerformerTicker = worstPerformer.Ticker,
                WorstPerformerPercentage = worstPerformer.ProfitabilityPercentage
            };
        }
    }
}