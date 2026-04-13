using Microsoft.EntityFrameworkCore;
using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public class PurchaseReturnRepository : IPurchaseReturnRepository
    {
        private readonly ApplicationDbContext _context;

        public PurchaseReturnRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PurchaseReturn>> GetAllAsync()
        {
            return await _context.PurchaseReturns
                                 .Include(pr => pr.PurchaseDetail).ThenInclude(pd => pd.Product)
                                 .OrderByDescending(pr => pr.ReturnDate)
                                 .ToListAsync();
        }

        public async Task<PurchaseReturn?> GetByIdAsync(int id)
        {
            return await _context.PurchaseReturns
                                 .Include(pr => pr.PurchaseDetail).ThenInclude(pd => pd.Product)
                                 .Include(pr => pr.PurchaseDetail).ThenInclude(pd => pd.PurchaseMaster)
                                 .FirstOrDefaultAsync(pr => pr.Id == id);
        }

        public async Task<IEnumerable<PurchaseReturn>> GetByPurchaseDetailIdAsync(int purchaseDetailId)
        {
            return await _context.PurchaseReturns
                                 .Where(pr => pr.PurchaseDetailId == purchaseDetailId)
                                 .ToListAsync();
        }

        public async Task<IEnumerable<PurchaseReturn>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.PurchaseReturns
                                 .Where(pr => pr.ReturnDate >= startDate && pr.ReturnDate <= endDate)
                                 .OrderByDescending(pr => pr.ReturnDate)
                                 .ToListAsync();
        }

        public async Task AddAsync(PurchaseReturn purchaseReturn)
        {
            await _context.PurchaseReturns.AddAsync(purchaseReturn);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(PurchaseReturn purchaseReturn)
        {
            _context.PurchaseReturns.Update(purchaseReturn);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var ret = await _context.PurchaseReturns.FindAsync(id);
            if (ret != null)
            {
                _context.PurchaseReturns.Remove(ret);
                await _context.SaveChangesAsync();
            }
        }
    }
}