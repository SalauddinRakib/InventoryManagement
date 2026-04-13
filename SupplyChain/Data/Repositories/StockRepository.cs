using Microsoft.EntityFrameworkCore;
using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public class StockRepository : IStockRepository
    {
        private readonly ApplicationDbContext _context;

        public StockRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Stock>> GetAllAsync()
        {
            return await _context.Stocks
                                 .Include(s => s.Product)
                                 .Include(s => s.Lot)
                                 .ToListAsync();
        }

        public async Task<Stock?> GetByIdAsync(int id)
        {
            return await _context.Stocks
                                 .Include(s => s.Product)
                                 .Include(s => s.Lot)
                                 .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Stock?> GetByLotIdAsync(int lotId)
        {
            return await _context.Stocks
                                 .Include(s => s.Product)
                                 .Include(s => s.Lot)
                                 .FirstOrDefaultAsync(s => s.LotId == lotId);
        }

        public async Task<IEnumerable<Stock>> GetByProductIdAsync(int productId)
        {
            return await _context.Stocks
                                 .Where(s => s.ProductId == productId)
                                 .Include(s => s.Lot)
                                 .ToListAsync();
        }

        public async Task<IEnumerable<Stock>> GetAvailableStockForProductAsync(int productId)
        {
            return await _context.Stocks
                                 .Where(s => s.ProductId == productId && s.AvailableQty > 0 && !s.IsStockOut)
                                 .Include(s => s.Lot)
                                 .OrderBy(s => s.Lot.ExpiryDate)
                                 .ToListAsync();
        }

        public async Task AddAsync(Stock stock)
        {
            await _context.Stocks.AddAsync(stock);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Stock stock)
        {
            _context.Stocks.Update(stock);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var stock = await _context.Stocks.FindAsync(id);
            if (stock != null)
            {
                _context.Stocks.Remove(stock);
                await _context.SaveChangesAsync();
            }
        }
    }
}