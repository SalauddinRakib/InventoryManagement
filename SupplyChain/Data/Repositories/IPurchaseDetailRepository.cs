using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public interface IPurchaseDetailRepository
    {
        Task<IEnumerable<PurchaseDetail>> GetAllAsync();
        Task<PurchaseDetail?> GetByIdAsync(int id);

        // Critical: Get all items for a specific Invoice/Purchase Order
        Task<IEnumerable<PurchaseDetail>> GetByPurchaseMasterIdAsync(int purchaseMasterId);

        // Useful: See purchase history of a specific product
        Task<IEnumerable<PurchaseDetail>> GetByProductIdAsync(int productId);

        Task AddAsync(PurchaseDetail purchaseDetail);
        Task UpdateAsync(PurchaseDetail purchaseDetail);
        Task DeleteAsync(int id);
    }
}