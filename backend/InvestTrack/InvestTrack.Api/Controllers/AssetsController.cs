using InvestTrack.Api.DTOs.Assets;
using InvestTrack.Api.Services.Assets;
using Microsoft.AspNetCore.Mvc;

namespace InvestTrack.Api.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    public class AssetsController : ControllerBase {
        private readonly IAssetService _assetService;

        public AssetsController(IAssetService assetService) {
            _assetService = assetService;
        }

        [HttpGet]
        public async Task<ActionResult<List<AssetResponseDto>>> GetAll() {
            var assets = await _assetService.GetAllAsync();
            return Ok(assets);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<AssetResponseDto>> GetById(int id) {
            var asset = await _assetService.GetByIdAsync(id);

            if (asset == null) {
                return NotFound(new { message = "Ativo não encontrado." });
            }

            return Ok(asset);
        }

        [HttpPost]
        public async Task<ActionResult<AssetResponseDto>> Create([FromBody] CreateAssetRequestDto request) {
            var createdAsset = await _assetService.CreateAsync(request);

            if (createdAsset == null) {
                return BadRequest(new { message = "Já existe um ativo cadastrado com esse ticker." });
            }

            return CreatedAtAction(nameof(GetById), new { id = createdAsset.Id }, createdAsset);
        }

        [HttpPut("{id:int}/price")]
        public async Task<IActionResult> UpdatePrice(int id, [FromBody] UpdateAssetPriceRequestDto request) {
            var updated = await _assetService.UpdatePriceAsync(id, request);

            if (!updated) {
                return NotFound(new { message = "Ativo não encontrado." });
            }

            return NoContent();
        }
    }
}