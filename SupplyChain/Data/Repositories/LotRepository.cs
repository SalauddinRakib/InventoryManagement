using Microsoft.EntityFrameworkCore;
using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public class LotRepository : ILotRepository
    {
        private readonly ApplicationDbContext _context;

        public LotRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Lot>> GetAllAsync()
        {
            return await _context.Lots
                                 .Include(l => l.Product)       // Load Product Name
                                 .Include(l => l.PurchaseDetail)// Load Traceability info
                                 .OrderBy(l => l.ExpiryDate)    // Show expiring items first
                                 .ToListAsync();
        }

        public async Task<Lot?> GetByIdAsync(int id)
        {
            return await _context.Lots
                                 .Include(l => l.Product)
                                 .Include(l => l.PurchaseDetail)
                                 .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<Lot?> GetByLotNumberAsync(string lotNumber)
        {
            return await _context.Lots
                                 .Include(l => l.Product)
                                 .FirstOrDefaultAsync(l => l.LotNumber == lotNumber);
        }

        public async Task<Lot?> GetByQRCodeAsync(string qrCode)
        {
            return await _context.Lots
                                 .Include(l => l.Product)
                                 .FirstOrDefaultAsync(l => l.QRCodeData == qrCode);
        }

        public async Task<IEnumerable<Lot>> GetByProductIdAsync(int productId)
        {
            return await _context.Lots
                                 .Where(l => l.ProductId == productId)
                                 .OrderBy(l => l.ExpiryDate) // FEFO (First Expired First Out)
                                 .ToListAsync();
        }

        public async Task<IEnumerable<Lot>> GetExpiringSoonAsync(DateTime expiryThreshold)
        {
            return await _context.Lots
                                 .Where(l => l.ExpiryDate != null && l.ExpiryDate <= expiryThreshold)
                                 .Include(l => l.Product)
                                 .ToListAsync();
        }

        public async Task AddAsync(Lot lot)
        {
            await _context.Lots.AddAsync(lot);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Lot lot)
        {
            _context.Lots.Update(lot);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var lot = await _context.Lots.FindAsync(id);
            if (lot != null)
            {
                _context.Lots.Remove(lot);
                await _context.SaveChangesAsync();
            }
        }
    }
}