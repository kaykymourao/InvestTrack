using InvestTrack.Api.DTOs.Operations;

namespace InvestTrack.Api.Services.Operations {
    public interface IOperationService {
        Task<OperationResponseDto?> BuyAsync(CreateOperationRequestDto request);
        Task<OperationResponseDto?> SellAsync(CreateOperationRequestDto request);
        Task<List<OperationResponseDto>> GetHistoryAsync(int userId);
    }
}