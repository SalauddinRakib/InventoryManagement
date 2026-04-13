using SupplyChain.Models.Entities;

namespace SupplyChain.Services.Interfaces
{
    public interface ISalesMasterService
    {
        Task<IEnumerable<SalesMaster>> GetAllSalesAsync();
        Task<SalesMaster?> GetSaleByIdAsync(int id);
        Task<SalesMaster?> GetSaleByInvoiceNoAsync(string invoiceNo);

        Task<IEnumerable<SalesMaster>> GetSalesByDateAsync(DateTime start, DateTime end);
        Task<IEnumerable<SalesMaster>> GetCustomerSalesHistoryAsync(int customerId);

        Task CreateSaleAsync(SalesMaster salesMaster);
        Task UpdateSaleAsync(SalesMaster salesMaster);
        Task DeleteSaleAsync(int id);
    }
}