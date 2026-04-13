using SupplyChain.Models.Entities;

namespace SupplyChain.Services.Interfaces
{
    public interface IPurchaseMasterService
    {
        Task<IEnumerable<PurchaseMaster>> GetAllPurchasesAsync();
        Task<PurchaseMaster?> GetPurchaseByIdAsync(int id);
        Task<PurchaseMaster?> GetPurchaseByInvoiceNoAsync(string invoiceNo);

        Task<IEnumerable<PurchaseMaster>> GetPurchasesBySupplierAsync(int supplierId);
        Task<IEnumerable<PurchaseMaster>> GetPurchasesByDateAsync(DateTime start, DateTime end);

        Task CreatePurchaseAsync(PurchaseMaster purchaseMaster);
        Task UpdatePurchaseAsync(PurchaseMaster purchaseMaster);
        Task DeletePurchaseAsync(int id);
    }
}