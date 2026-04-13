using Microsoft.EntityFrameworkCore;
using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public class SalesMasterRepository : ISalesMasterRepository
    {
        private readonly ApplicationDbContext _context;

        public SalesMasterRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SalesMaster>> GetAllAsync()
        {
            return await _context.SalesMasters
                                 .Include(s => s.Customer)
                                 .Include(s => s.SalesDetails)
                                 .OrderByDescending(s => s.SaleDate) // Newest first
                                 .ToListAsync();
        }

        public async Task<SalesMaster?> GetByIdAsync(int id)
        {
            return await _context.SalesMasters
                                 .Include(s => s.Customer)
                                 .Include(s => s.SalesDetails)
                                     .ThenInclude(sd => sd.Stock)
                                     .ThenInclude(s => s.Lot)
                                 .Include(s => s.SalesDetails)
                                     .ThenInclude(sd => sd.Product)
                                 .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<SalesMaster?> GetByInvoiceNoAsync(string invoiceNo)
        {
            return await _context.SalesMasters
                                 .Include(s => s.Customer)
                                 .Include(s => s.SalesDetails)
                                 .FirstOrDefaultAsync(s => s.InvoiceNo == invoiceNo);
        }

        public async Task<IEnumerable<SalesMaster>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.SalesMasters
                                 .Where(s => s.SaleDate >= startDate && s.SaleDate <= endDate)
                                 .Include(s => s.Customer)
                                 .OrderByDescending(s => s.SaleDate)
                                 .ToListAsync();
        }

        public async Task<IEnumerable<SalesMaster>> GetByCustomerIdAsync(int customerId)
        {
            return await _context.SalesMasters
                                 .Where(s => s.CustomerId == customerId)
                                 .Include(s => s.SalesDetails)
                                 .OrderByDescending(s => s.SaleDate)
                                 .ToListAsync();
        }

        public async Task AddAsync(SalesMaster salesMaster)
        {
            await _context.SalesMasters.AddAsync(salesMaster);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(SalesMaster salesMaster)
        {
            _context.SalesMasters.Update(salesMaster);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var sale = await _context.SalesMasters.FindAsync(id);
            if (sale != null)
            {
                _context.SalesMasters.Remove(sale);
                await _context.SaveChangesAsync();
            }
        }
    }
}