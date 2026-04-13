using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public interface IStockRepository
    {
        Task<IEnumerable<Stock>> GetAllAsync();
        Task<Stock?> GetByIdAsync(int id);

        // Find stock record for a specific Batch/Lot
        Task<Stock?> GetByLotIdAsync(int lotId);

        // Find all stock batches for a specific Product (e.g. to calculate Total Inventory)
        Task<IEnumerable<Stock>> GetByProductIdAsync(int productId);

        // Critical for Sales: Find batches that actually have items left
        // This helps in FIFO (selling old stock first)
        Task<IEnumerable<Stock>> GetAvailableStockForProductAsync(int productId);

        Task AddAsync(Stock stock);
        Task UpdateAsync(Stock stock);
        Task DeleteAsync(int id);
    }
}