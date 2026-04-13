using Microsoft.EntityFrameworkCore;
using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public class SalesDetailRepository : ISalesDetailRepository
    {
        private readonly ApplicationDbContext _context;

        public SalesDetailRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SalesDetail>> GetAllAsync()
        {
            return await _context.SalesDetails
                                 .Include(sd => sd.SalesMaster)
                                 .Include(sd => sd.Stock) 
                                                         
                                 .ToListAsync();
        }

        public async Task<SalesDetail?> GetByIdAsync(int id)
        {
            return await _context.SalesDetails
                                 .Include(sd => sd.SalesMaster)
                                 .Include(sd => sd.Stock)
                                 .FirstOrDefaultAsync(sd => sd.Id == id);
        }

        public async Task<IEnumerable<SalesDetail>> GetBySalesMasterIdAsync(int salesMasterId)
        {
            return await _context.SalesDetails
                                 .Where(sd => sd.SalesMasterId == salesMasterId)
                                 .Include(sd => sd.Stock)
                                 // .Include(sd => sd.Product) 
                                 .ToListAsync();
        }

        public async Task<IEnumerable<SalesDetail>> GetByProductIdAsync(int productId)
        {
            return await _context.SalesDetails
                                 .Where(sd => sd.ProductId == productId)
                                 .Include(sd => sd.SalesMaster) // Include Master to see Date/Customer
                                 .OrderByDescending(sd => sd.SalesMaster.SaleDate) // Newest first
                                 .ToListAsync();
        }

        public async Task AddAsync(SalesDetail salesDetail)
        {
            await _context.SalesDetails.AddAsync(salesDetail);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(SalesDetail salesDetail)
        {
            _context.SalesDetails.Update(salesDetail);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var detail = await _context.SalesDetails.FindAsync(id);
            if (detail != null)
            {
                _context.SalesDetails.Remove(detail);
                await _context.SaveChangesAsync();
            }
        }
    }
}