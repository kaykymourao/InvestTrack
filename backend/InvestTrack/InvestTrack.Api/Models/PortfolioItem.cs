namespace InvestTrack.Api.Models {
    public class PortfolioItem {
        public int Id { get; set; }

        public int UserId { get; set; }
        public int AssetId { get; set; }

        public decimal Quantity { get; set; }
        public decimal AveragePrice { get; set; }
        public decimal InvestedAmount { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public User? User { get; set; }
        public Asset? Asset { get; set; }
    }
}