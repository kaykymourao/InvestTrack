namespace InvestTrack.Api.DTOs.Portfolio {
    public class PortfolioItemResponseDto {
        public int AssetId { get; set; }
        public string Ticker { get; set; } = string.Empty;
        public string AssetName { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal AveragePrice { get; set; }
        public decimal CurrentPrice { get; set; }
        public decimal InvestedAmount { get; set; }
        public decimal CurrentValue { get; set; }
        public decimal ProfitabilityPercentage { get; set; }
        public decimal? Pl { get; set; }
        public decimal? Dy { get; set; }
    }
}