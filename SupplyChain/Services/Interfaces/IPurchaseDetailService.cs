using SupplyChain.Models.Entities;

namespace SupplyChain.Services.Interfaces
{
    public interface IPurchaseDetailService
    {
        Task<IEnumerable<PurchaseDetail>> GetAllDetailsAsync();
        Task<PurchaseDetail?> GetDetailByIdAsync(int id);

        Task<IEnumerable<PurchaseDetail>> GetDetailsByPurchaseIdAsync(int purchaseMasterId);

        Task CreateDetailAsync(PurchaseDetail detail);
        Task UpdateDetailAsync(PurchaseDetail detail);
        Task DeleteDetailAsync(int id);
    }
}