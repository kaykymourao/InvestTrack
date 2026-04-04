using System.ComponentModel.DataAnnotations;

namespace InvestTrack.Api.DTOs.Operations {
    public class CreateOperationRequestDto {
        [Required]
        public int UserId { get; set; }

        [Required]
        public int AssetId { get; set; }

        [Required]
        [Range(0.0001, double.MaxValue)]
        public decimal Quantity { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal UnitPrice { get; set; }

        [Required]
        public DateTime OperationDate { get; set; }
    }
}