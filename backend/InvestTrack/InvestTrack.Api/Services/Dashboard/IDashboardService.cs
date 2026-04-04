using InvestTrack.Api.DTOs.Dashboard;

namespace InvestTrack.Api.Services.Dashboard {
    public interface IDashboardService {
        Task<PortfolioSummaryResponseDto> GetPortfolioSummaryAsync(int userId);
    }
}