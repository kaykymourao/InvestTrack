namespace InvestTrack.Api.DTOs.Operations {
    public class OperationResponseDto {
        public int Id { get; set; }
        public string Ticker { get; set; } = string.Empty;
        public string AssetName { get; set; } = string.Empty;
        public string OperationType { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OperationDate { get; set; }
    }
}