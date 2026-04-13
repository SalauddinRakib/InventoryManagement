using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public interface ISalesPriceConfigRepository
    {
        Task<IEnumerable<SalesPriceConfig>> GetAllAsync();
        Task<SalesPriceConfig?> GetByIdAsync(int id);

        Task AddAsync(SalesPriceConfig config);
        Task UpdateAsync(SalesPriceConfig config);
        Task DeleteAsync(int id);
    }
}