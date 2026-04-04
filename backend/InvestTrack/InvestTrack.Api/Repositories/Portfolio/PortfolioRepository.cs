using InvestTrack.Api.Data;
using InvestTrack.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace InvestTrack.Api.Repositories.Portfolio {
    public class PortfolioRepository : IPortfolioRepository {
        private readonly AppDbContext _context;

        public PortfolioRepository(AppDbContext context) {
            _context = context;
        }

        public async Task<List<PortfolioItem>> GetByUserIdAsync(int userId) {
            return await _context.PortfolioItems
                .Include(p => p.Asset)
                .Where(p => p.UserId == userId)
                .OrderBy(p => p.Asset!.Ticker)
                .ToListAsync();
        }

        public async Task<PortfolioItem?> GetByUserIdAndAssetIdAsync(int userId, int assetId) {
            return await _context.PortfolioItems
                .Include(p => p.Asset)
                .FirstOrDefaultAsync(p => p.UserId == userId && p.AssetId == assetId);
        }

        public async Task<PortfolioItem> CreateAsync(PortfolioItem portfolioItem) {
            _context.PortfolioItems.Add(portfolioItem);
            await _context.SaveChangesAsync();
            return portfolioItem;
        }

        public async Task UpdateAsync(PortfolioItem portfolioItem) {
            _context.PortfolioItems.Update(portfolioItem);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(PortfolioItem portfolioItem) {
            _context.PortfolioItems.Remove(portfolioItem);
            await _context.SaveChangesAsync();
        }
    }
}