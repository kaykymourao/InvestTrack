using InvestTrack.Api.Data;
using InvestTrack.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace InvestTrack.Api.Repositories.Assets {
    public class AssetRepository : IAssetRepository {
        private readonly AppDbContext _context;

        public AssetRepository(AppDbContext context) {
            _context = context;
        }

        public async Task<List<Asset>> GetAllAsync() {
            return await _context.Assets
                .OrderBy(a => a.Ticker)
                .ToListAsync();
        }

        public async Task<Asset?> GetByIdAsync(int id) {
            return await _context.Assets
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Asset?> GetByTickerAsync(string ticker) {
            return await _context.Assets
                .FirstOrDefaultAsync(a => a.Ticker == ticker);
        }

        public async Task<Asset> CreateAsync(Asset asset) {
            _context.Assets.Add(asset);
            await _context.SaveChangesAsync();
            return asset;
        }

        public async Task UpdateAsync(Asset asset) {
            _context.Assets.Update(asset);
            await _context.SaveChangesAsync();
        }
    }
}