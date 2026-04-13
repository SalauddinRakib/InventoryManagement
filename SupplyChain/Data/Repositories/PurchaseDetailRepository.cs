using Microsoft.EntityFrameworkCore;
using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public class PurchaseDetailRepository : IPurchaseDetailRepository
    {
        private readonly ApplicationDbContext _context;

        public PurchaseDetailRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PurchaseDetail>> GetAllAsync()
        {
            return await _context.PurchaseDetails
                                 .Include(pd => pd.Product)
                                 .Include(pd => pd.PurchaseMaster)
                                 .Include(pd => pd.Lot) // Include the Lot info
                                 .ToListAsync();
        }

        public async Task<PurchaseDetail?> GetByIdAsync(int id)
        {
            return await _context.PurchaseDetails
                                 .Include(pd => pd.Product)
                                 .Include(pd => pd.PurchaseMaster)
                                 .Include(pd => pd.Lot)
                                 .FirstOrDefaultAsync(pd => pd.Id == id);
        }

        public async Task<IEnumerable<PurchaseDetail>> GetByPurchaseMasterIdAsync(int purchaseMasterId)
        {
            return await _context.PurchaseDetails
                                 .Where(pd => pd.PurchaseMasterId == purchaseMasterId)
                                 .Include(pd => pd.Product)
                                 .Include(pd => pd.Lot)
                                 .ToListAsync();
        }

        public async Task<IEnumerable<PurchaseDetail>> GetByProductIdAsync(int productId)
        {
            return await _context.PurchaseDetails
                                 .Where(pd => pd.ProductId == productId)
                                 .Include(pd => pd.PurchaseMaster) // Include Master to see Date/Supplier
                                 .OrderByDescending(pd => pd.PurchaseMaster.PurchaseDate) // Newest first
                                 .ToListAsync();
        }

        public async Task AddAsync(PurchaseDetail purchaseDetail)
        {
            await _context.PurchaseDetails.AddAsync(purchaseDetail);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(PurchaseDetail purchaseDetail)
        {
            _context.PurchaseDetails.Update(purchaseDetail);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var detail = await _context.PurchaseDetails.FindAsync(id);
            if (detail != null)
            {
                _context.PurchaseDetails.Remove(detail);
                await _context.SaveChangesAsync();
            }
        }
    }
}