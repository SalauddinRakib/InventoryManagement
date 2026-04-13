using SupplyChain.Models.Entities;

namespace SupplyChain.Services.Interfaces
{
    public interface IPaymentTransactionService
    {
        Task<IEnumerable<PaymentTransaction>> GetAllTransactionsAsync();
        Task<PaymentTransaction?> GetTransactionByIdAsync(int id);

        Task<IEnumerable<PaymentTransaction>> GetTransactionsByDateAsync(DateTime start, DateTime end);
        Task<IEnumerable<PaymentTransaction>> GetCustomerHistoryAsync(int customerId);

        Task CreateTransactionAsync(PaymentTransaction transaction);
        Task UpdateTransactionAsync(PaymentTransaction transaction);
        Task DeleteTransactionAsync(int id);
    }
}