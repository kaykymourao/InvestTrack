namespace InvestTrack.Api.DTOs.Assets {
    public class AssetResponseDto {
        public int Id { get; set; }
        public string Ticker { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal CurrentPrice { get; set; }
        public decimal? Pl { get; set; }
        public decimal? Dy { get; set; }
    }
}