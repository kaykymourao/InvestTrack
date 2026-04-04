using InvestTrack.Api.DTOs.Dashboard;
using InvestTrack.Api.Services.Dashboard;
using Microsoft.AspNetCore.Mvc;

namespace InvestTrack.Api.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService) {
            _dashboardService = dashboardService;
        }

        [HttpGet("user/{userId:int}/summary")]
        public async Task<ActionResult<PortfolioSummaryResponseDto>> GetSummary(int userId) {
            var result = await _dashboardService.GetPortfolioSummaryAsync(userId);
            return Ok(result);
        }
    }
}