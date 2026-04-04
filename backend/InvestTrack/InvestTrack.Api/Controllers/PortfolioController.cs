using InvestTrack.Api.DTOs.Portfolio;
using InvestTrack.Api.Services.Portfolio;
using Microsoft.AspNetCore.Mvc;

namespace InvestTrack.Api.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    public class PortfolioController : ControllerBase {
        private readonly IPortfolioService _portfolioService;

        public PortfolioController(IPortfolioService portfolioService) {
            _portfolioService = portfolioService;
        }

        [HttpGet("user/{userId:int}")]
        public async Task<ActionResult<List<PortfolioItemResponseDto>>> GetByUserId(int userId) {
            var result = await _portfolioService.GetByUserIdAsync(userId);
            return Ok(result);
        }
    }
}