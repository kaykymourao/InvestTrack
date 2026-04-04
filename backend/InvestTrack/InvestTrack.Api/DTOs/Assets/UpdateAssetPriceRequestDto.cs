using System.ComponentModel.DataAnnotations;

namespace InvestTrack.Api.DTOs.Assets {
    public class UpdateAssetPriceRequestDto {
        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal CurrentPrice { get; set; }
    }
}