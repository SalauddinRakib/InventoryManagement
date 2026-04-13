using SupplyChain.Models.Entities;

namespace SupplyChain.Services.Interfaces
{
    public interface IPurchaseReturnService
    {
        Task<IEnumerable<PurchaseReturn>> GetAllReturnsAsync();
        Task<PurchaseReturn?> GetReturnByIdAsync(int id);

        Task<IEnumerable<PurchaseReturn>> GetReturnsByDateAsync(DateTime start, DateTime end);

        Task CreateReturnAsync(PurchaseReturn purchaseReturn);

        Task UpdateReturnAsync(PurchaseReturn purchaseReturn);
        Task DeleteReturnAsync(int id);
    }
}