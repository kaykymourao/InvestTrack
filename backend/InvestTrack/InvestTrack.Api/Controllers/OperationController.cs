using InvestTrack.Api.DTOs.Operations;
using InvestTrack.Api.Services.Operations;
using Microsoft.AspNetCore.Mvc;

namespace InvestTrack.Api.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    public class OperationsController : ControllerBase {
        private readonly IOperationService _operationService;

        public OperationsController(IOperationService operationService) {
            _operationService = operationService;
        }

        [HttpPost("buy")]
        public async Task<ActionResult<OperationResponseDto>> Buy([FromBody] CreateOperationRequestDto request) {
            var result = await _operationService.BuyAsync(request);

            if (result == null) {
                return BadRequest(new { message = "Não foi possível registrar a compra." });
            }

            return Ok(result);
        }

        [HttpPost("sell")]
        public async Task<ActionResult<OperationResponseDto>> Sell([FromBody] CreateOperationRequestDto request) {
            var result = await _operationService.SellAsync(request);

            if (result == null) {
                return BadRequest(new { message = "Não foi possível registrar a venda. Verifique se o usuário possui quantidade suficiente." });
            }

            return Ok(result);
        }

        [HttpGet("user/{userId:int}")]
        public async Task<ActionResult<List<OperationResponseDto>>> GetHistory(int userId) {
            var result = await _operationService.GetHistoryAsync(userId);
            return Ok(result);
        }
    }
}