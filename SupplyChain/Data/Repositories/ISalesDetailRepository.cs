using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public interface ISalesDetailRepository
    {
        Task<IEnumerable<SalesDetail>> GetAllAsync();
        Task<SalesDetail?> GetByIdAsync(int id);

        // Critical: Get all items for a specific Invoice (SalesMaster)
        Task<IEnumerable<SalesDetail>> GetBySalesMasterIdAsync(int salesMasterId);

        // Report: Sales history of a specific product
        Task<IEnumerable<SalesDetail>> GetByProductIdAsync(int productId);

        Task AddAsync(SalesDetail salesDetail);
        Task UpdateAsync(SalesDetail salesDetail);
        Task DeleteAsync(int id);
    }
}