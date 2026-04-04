using InvestTrack.Api.DTOs.Operations;
using InvestTrack.Api.Models;
using InvestTrack.Api.Repositories.Assets;
using InvestTrack.Api.Repositories.Operations;
using InvestTrack.Api.Repositories.Portfolio;
using InvestTrack.Api.Repositories.Users;

namespace InvestTrack.Api.Services.Operations {
    public class OperationService : IOperationService {
        private readonly IUserRepository _userRepository;
        private readonly IAssetRepository _assetRepository;
        private readonly IPortfolioRepository _portfolioRepository;
        private readonly IOperationRepository _operationRepository;

        public OperationService(
            IUserRepository userRepository,
            IAssetRepository assetRepository,
            IPortfolioRepository portfolioRepository,
            IOperationRepository operationRepository) {
            _userRepository = userRepository;
            _assetRepository = assetRepository;
            _portfolioRepository = portfolioRepository;
            _operationRepository = operationRepository;
        }

        public async Task<OperationResponseDto?> BuyAsync(CreateOperationRequestDto request) {
            var user = await _userRepository.GetByIdAsync(request.UserId);
            if (user == null) {
                return null;
            }

            var asset = await _assetRepository.GetByIdAsync(request.AssetId);
            if (asset == null) {
                return null;
            }

            var totalAmount = request.Quantity * request.UnitPrice;

            var operation = new Operation {
                UserId = request.UserId,
                AssetId = request.AssetId,
                OperationType = "BUY",
                Quantity = request.Quantity,
                UnitPrice = request.UnitPrice,
                TotalAmount = totalAmount,
                OperationDate = request.OperationDate,
                CreatedAt = DateTime.UtcNow
            };

            var portfolioItem = await _portfolioRepository.GetByUserIdAndAssetIdAsync(request.UserId, request.AssetId);

            if (portfolioItem == null) {
                portfolioItem = new PortfolioItem {
                    UserId = request.UserId,
                    AssetId = request.AssetId,
                    Quantity = request.Quantity,
                    AveragePrice = request.UnitPrice,
                    InvestedAmount = totalAmount,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                await _portfolioRepository.CreateAsync(portfolioItem);
            }
            else {
                var currentTotalInvested = portfolioItem.Quantity * portfolioItem.AveragePrice;
                var newTotalInvested = currentTotalInvested + totalAmount;
                var newQuantity = portfolioItem.Quantity + request.Quantity;
                var newAveragePrice = newTotalInvested / newQuantity;

                portfolioItem.Quantity = newQuantity;
                portfolioItem.AveragePrice = newAveragePrice;
                portfolioItem.InvestedAmount = newTotalInvested;
                portfolioItem.UpdatedAt = DateTime.UtcNow;

                await _portfolioRepository.UpdateAsync(portfolioItem);
            }

            var createdOperation = await _operationRepository.CreateAsync(operation);

            return new OperationResponseDto {
                Id = createdOperation.Id,
                Ticker = asset.Ticker,
                AssetName = asset.Name,
                OperationType = createdOperation.OperationType,
                Quantity = createdOperation.Quantity,
                UnitPrice = createdOperation.UnitPrice,
                TotalAmount = createdOperation.TotalAmount,
                OperationDate = createdOperation.OperationDate
            };
        }

        public async Task<OperationResponseDto?> SellAsync(CreateOperationRequestDto request) {
            var user = await _userRepository.GetByIdAsync(request.UserId);
            if (user == null) {
                return null;
            }

            var asset = await _assetRepository.GetByIdAsync(request.AssetId);
            if (asset == null) {
                return null;
            }

            var portfolioItem = await _portfolioRepository.GetByUserIdAndAssetIdAsync(request.UserId, request.AssetId);

            if (portfolioItem == null) {
                return null;
            }

            if (request.Quantity > portfolioItem.Quantity) {
                return null;
            }

            var totalAmount = request.Quantity * request.UnitPrice;

            var operation = new Operation {
                UserId = request.UserId,
                AssetId = request.AssetId,
                OperationType = "SELL",
                Quantity = request.Quantity,
                UnitPrice = request.UnitPrice,
                TotalAmount = totalAmount,
                OperationDate = request.OperationDate,
                CreatedAt = DateTime.UtcNow
            };

            var remainingQuantity = portfolioItem.Quantity - request.Quantity;

            if (remainingQuantity == 0) {
                await _portfolioRepository.DeleteAsync(portfolioItem);
            }
            else {
                portfolioItem.Quantity = remainingQuantity;
                portfolioItem.InvestedAmount = remainingQuantity * portfolioItem.AveragePrice;
                portfolioItem.UpdatedAt = DateTime.UtcNow;

                await _portfolioRepository.UpdateAsync(portfolioItem);
            }

            var createdOperation = await _operationRepository.CreateAsync(operation);

            return new OperationResponseDto {
                Id = createdOperation.Id,
                Ticker = asset.Ticker,
                AssetName = asset.Name,
                OperationType = createdOperation.OperationType,
                Quantity = createdOperation.Quantity,
                UnitPrice = createdOperation.UnitPrice,
                TotalAmount = createdOperation.TotalAmount,
                OperationDate = createdOperation.OperationDate
            };
        }

        public async Task<List<OperationResponseDto>> GetHistoryAsync(int userId) {
            var operations = await _operationRepository.GetByUserIdAsync(userId);

            return operations.Select(o => new OperationResponseDto {
                Id = o.Id,
                Ticker = o.Asset?.Ticker ?? string.Empty,
                AssetName = o.Asset?.Name ?? string.Empty,
                OperationType = o.OperationType,
                Quantity = o.Quantity,
                UnitPrice = o.UnitPrice,
                TotalAmount = o.TotalAmount,
                OperationDate = o.OperationDate
            }).ToList();
        }
    }
}