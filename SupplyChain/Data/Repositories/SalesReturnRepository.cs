using Microsoft.EntityFrameworkCore;
using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public class SalesReturnRepository : ISalesReturnRepository
    {
        private readonly ApplicationDbContext _context;

        public SalesReturnRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SalesReturn>> GetAllAsync()
        {
            return await _context.SalesReturns
                              
                                 .OrderByDescending(sr => sr.ReturnDate)
                                 .ToListAsync();
        }

        public async Task<SalesReturn?> GetByIdAsync(int id)
        {
            return await _context.SalesReturns
                                
                                 .FirstOrDefaultAsync(sr => sr.Id == id);
        }

        public async Task<IEnumerable<SalesReturn>> GetBySalesDetailIdAsync(int salesDetailId)
        {
            return await _context.SalesReturns
                                 .Where(sr => sr.SalesDetailId == salesDetailId)
                                 .ToListAsync();
        }

        public async Task<IEnumerable<SalesReturn>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.SalesReturns
                                 .Where(sr => sr.ReturnDate >= startDate && sr.ReturnDate <= endDate)
                                 .OrderByDescending(sr => sr.ReturnDate)
                                 .ToListAsync();
        }

        public async Task AddAsync(SalesReturn salesReturn)
        {
            await _context.SalesReturns.AddAsync(salesReturn);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(SalesReturn salesReturn)
        {
            _context.SalesReturns.Update(salesReturn);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var ret = await _context.SalesReturns.FindAsync(id);
            if (ret != null)
            {
                _context.SalesReturns.Remove(ret);
                await _context.SaveChangesAsync();
            }
        }
    }
}