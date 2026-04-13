using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public interface IPurchaseReturnRepository
    {
        Task<IEnumerable<PurchaseReturn>> GetAllAsync();
        Task<PurchaseReturn?> GetByIdAsync(int id);

        // Find returns for a specific purchase line item
        Task<IEnumerable<PurchaseReturn>> GetByPurchaseDetailIdAsync(int purchaseDetailId);

        // Report: What did we return this month?
        Task<IEnumerable<PurchaseReturn>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);

        Task AddAsync(PurchaseReturn purchaseReturn);
        Task UpdateAsync(PurchaseReturn purchaseReturn);
        Task DeleteAsync(int id);
    }
}