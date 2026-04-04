using InvestTrack.Api.Data;
using InvestTrack.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace InvestTrack.Api.Repositories.Operations {
    public class OperationRepository : IOperationRepository {
        private readonly AppDbContext _context;

        public OperationRepository(AppDbContext context) {
            _context = context;
        }

        public async Task<Operation> CreateAsync(Operation operation) {
            _context.Operations.Add(operation);
            await _context.SaveChangesAsync();
            return operation;
        }

        public async Task<List<Operation>> GetByUserIdAsync(int userId) {
            return await _context.Operations
                .Include(o => o.Asset)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OperationDate)
                .ToListAsync();
        }
    }
}