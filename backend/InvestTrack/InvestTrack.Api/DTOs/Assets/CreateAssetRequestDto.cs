using System.ComponentModel.DataAnnotations;

namespace InvestTrack.Api.DTOs.Assets {
    public class CreateAssetRequestDto {
        [Required]
        [MaxLength(20)]
        public string Ticker { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal CurrentPrice { get; set; }

        public decimal? Pl { get; set; }
        public decimal? Dy { get; set; }
    }
}