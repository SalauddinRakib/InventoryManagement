using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public interface IPurchaseMasterRepository
    {
        Task<IEnumerable<PurchaseMaster>> GetAllAsync();
        Task<PurchaseMaster?> GetByIdAsync(int id);

        // Find by Invoice Number (e.g., INV-2023-001)
        Task<PurchaseMaster?> GetByInvoiceNoAsync(string invoiceNo);

        // Reports: Get all purchases from a specific Supplier
        Task<IEnumerable<PurchaseMaster>> GetBySupplierIdAsync(int supplierId);

        // Reports: Get purchases between two dates
        Task<IEnumerable<PurchaseMaster>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);

        Task AddAsync(PurchaseMaster purchaseMaster);
        Task UpdateAsync(PurchaseMaster purchaseMaster);
        Task DeleteAsync(int id);
    }
}