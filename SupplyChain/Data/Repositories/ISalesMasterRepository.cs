using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public interface ISalesMasterRepository
    {
        Task<IEnumerable<SalesMaster>> GetAllAsync();
        Task<SalesMaster?> GetByIdAsync(int id);

        // Find invoice by number 
        Task<SalesMaster?> GetByInvoiceNoAsync(string invoiceNo);

        // Report: Daily/Monthly Sales
        Task<IEnumerable<SalesMaster>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);

        // Customer History
        Task<IEnumerable<SalesMaster>> GetByCustomerIdAsync(int customerId);

        Task AddAsync(SalesMaster salesMaster);
        Task UpdateAsync(SalesMaster salesMaster);
        Task DeleteAsync(int id);
    }
}