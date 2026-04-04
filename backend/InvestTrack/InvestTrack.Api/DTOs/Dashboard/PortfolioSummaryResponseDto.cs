namespace InvestTrack.Api.DTOs.Dashboard {
    public class PortfolioSummaryResponseDto {
        public decimal TotalInvested { get; set; }
        public decimal TotalCurrentValue { get; set; }
        public decimal TotalProfitabilityPercentage { get; set; }
        public int TotalAssets { get; set; }
        public string BestPerformerTicker { get; set; } = string.Empty;
        public decimal BestPerformerPercentage { get; set; }
        public string WorstPerformerTicker { get; set; } = string.Empty;
        public decimal WorstPerformerPercentage { get; set; }
    }
}