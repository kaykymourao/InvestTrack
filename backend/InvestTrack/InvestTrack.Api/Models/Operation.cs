namespace InvestTrack.Api.Models {
    public class Operation {
        public int Id { get; set; }

        public int UserId { get; set; }
        public int AssetId { get; set; }

        public string OperationType { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OperationDate { get; set; }
        public DateTime CreatedAt { get; set; }

        public User? User { get; set; }
        public Asset? Asset { get; set; }
    }
}