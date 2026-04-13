using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public interface IPaymentTransactionRepository
    {
        Task<IEnumerable<PaymentTransaction>> GetAllAsync();


        Task<PaymentTransaction?> GetByIdAsync(int id);
        Task<PaymentTransaction?> GetByTrxIdAsync(string trxId);

        Task<IEnumerable<PaymentTransaction>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<PaymentTransaction>> GetByCustomerIdAsync(int customerId);
        Task<IEnumerable<PaymentTransaction>> GetBySupplierIdAsync(int supplierId);
        Task<IEnumerable<PaymentTransaction>> GetByPurchaseMasterIdAsync(int purchaseId);


        Task AddAsync(PaymentTransaction transaction);

     
        Task UpdateAsync(PaymentTransaction transaction);

        Task DeleteAsync(int id);
    }
}