using Microsoft.EntityFrameworkCore;
using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public class SalesPriceConfigRepository : ISalesPriceConfigRepository
    {
        private readonly ApplicationDbContext _context;

        public SalesPriceConfigRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SalesPriceConfig>> GetAllAsync()
        {
            return await _context.SalesPriceConfigs.ToListAsync();
        }

        public async Task<SalesPriceConfig?> GetByIdAsync(int id)
        {
            return await _context.SalesPriceConfigs.FindAsync(id);
        }

        public async Task AddAsync(SalesPriceConfig config)
        {
            await _context.SalesPriceConfigs.AddAsync(config);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(SalesPriceConfig config)
        {
            _context.SalesPriceConfigs.Update(config);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var config = await _context.SalesPriceConfigs.FindAsync(id);
            if (config != null)
            {
                _context.SalesPriceConfigs.Remove(config);
                await _context.SaveChangesAsync();
            }
        }
    }
}