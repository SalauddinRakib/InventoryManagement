using Microsoft.EntityFrameworkCore;
using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public class PurchaseMasterRepository : IPurchaseMasterRepository
    {
        private readonly ApplicationDbContext _context;

        public PurchaseMasterRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PurchaseMaster>> GetAllAsync()
        {
            return await _context.PurchaseMasters
                                 .Include(p => p.Supplier)
                                 .Include(p => p.PurchaseDetails)
                                     .ThenInclude(d => d.Product)
                                 .Include(p => p.PurchaseDetails)
                                     .ThenInclude(d => d.Lot)
                                         .ThenInclude(l => l.Stock)
                                 .OrderByDescending(p => p.PurchaseDate)
                                 .ToListAsync();
        }

        public async Task<PurchaseMaster?> GetByIdAsync(int id)
        {
            return await _context.PurchaseMasters
                                 .Include(p => p.Supplier)
                                 .Include(p => p.PurchaseDetails)
                                     .ThenInclude(d => d.Product) 
                                 .Include(p => p.PurchaseDetails)
                                     .ThenInclude(d => d.Lot)
                                         .ThenInclude(l => l.Stock)
                                 .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<PurchaseMaster?> GetByInvoiceNoAsync(string invoiceNo)
        {
            return await _context.PurchaseMasters
                                 .Include(p => p.Supplier)
                                 .Include(p => p.PurchaseDetails)
                                     .ThenInclude(d => d.Product)
                                 .Include(p => p.PurchaseDetails)
                                     .ThenInclude(d => d.Lot)
                                         .ThenInclude(l => l.Stock)
                                 .FirstOrDefaultAsync(p => p.InvoiceNo == invoiceNo);
        }

        public async Task<IEnumerable<PurchaseMaster>> GetBySupplierIdAsync(int supplierId)
        {
            return await _context.PurchaseMasters
                                 .Where(p => p.SupplierId == supplierId)
                                 .Include(p => p.PurchaseDetails)
                                     .ThenInclude(d => d.Product)
                                 .Include(p => p.PurchaseDetails)
                                     .ThenInclude(d => d.Lot)
                                         .ThenInclude(l => l.Stock)
                                 .OrderByDescending(p => p.PurchaseDate)
                                 .ToListAsync();
        }

        public async Task<IEnumerable<PurchaseMaster>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.PurchaseMasters
                                 .Where(p => p.PurchaseDate >= startDate && p.PurchaseDate <= endDate)
                                 .Include(p => p.Supplier)
                                 .OrderByDescending(p => p.PurchaseDate)
                                 .ToListAsync();
        }

        public async Task AddAsync(PurchaseMaster purchaseMaster)
        {
            await _context.PurchaseMasters.AddAsync(purchaseMaster);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(PurchaseMaster purchaseMaster)
        {
            _context.PurchaseMasters.Update(purchaseMaster);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var master = await _context.PurchaseMasters.FindAsync(id);
            if (master != null)
            {
                _context.PurchaseMasters.Remove(master);
                await _context.SaveChangesAsync();
            }
        }
    }
}