using SupplyChain.Models.Entities;

namespace SupplyChain.Services.Interfaces
{
    public interface IStockService
    {
        Task<IEnumerable<Stock>> GetAllStocksAsync();
        Task<Stock?> GetStockByIdAsync(int id);
        Task<IEnumerable<Stock>> GetStocksByProductAsync(int productId);

        // This is called when a Purchase is made
        Task InitializeStockFromPurchaseAsync(int lotId, int productId, decimal quantity);

        // This is called when a Sale is made
        Task RegisterSaleAsync(int stockId, decimal quantitySold);

        // This is called when Items are Damaged
        Task RegisterDamageAsync(int stockId, decimal quantityDamaged);

        Task UpdateStockAsync(Stock stock);
    }
}