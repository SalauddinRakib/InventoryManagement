using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public interface ISalesReturnRepository
    {
        Task<IEnumerable<SalesReturn>> GetAllAsync();
        Task<SalesReturn?> GetByIdAsync(int id);

        // Find returns for a specific sale line item
        Task<IEnumerable<SalesReturn>> GetBySalesDetailIdAsync(int salesDetailId);

        // Report: Total returns in a specific month
        Task<IEnumerable<SalesReturn>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);

        Task AddAsync(SalesReturn salesReturn);
        Task UpdateAsync(SalesReturn salesReturn);
        Task DeleteAsync(int id);
    }
}