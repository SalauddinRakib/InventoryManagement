using SupplyChain.Data.Repositories;
using SupplyChain.Models.Entities;
using SupplyChain.Services.Interfaces;

namespace SupplyChain.Services.Implementations
{
    public class PaymentTransactionService : IPaymentTransactionService
    {
        private readonly IPaymentTransactionRepository _repository;

        public PaymentTransactionService(IPaymentTransactionRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<PaymentTransaction>> GetAllTransactionsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<PaymentTransaction?> GetTransactionByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<PaymentTransaction>> GetTransactionsByDateAsync(DateTime start, DateTime end)
        {
            return await _repository.GetByDateRangeAsync(start, end);
        }

        public async Task<IEnumerable<PaymentTransaction>> GetCustomerHistoryAsync(int customerId)
        {
            return await _repository.GetByCustomerIdAsync(customerId);
        }

        public async Task CreateTransactionAsync(PaymentTransaction transaction)
        {
            // Business Logic: Auto-Generate TrxId if missing
            if (string.IsNullOrEmpty(transaction.TrxId))
            {
                
                transaction.TrxId = $"TRX-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 4).ToUpper()}";
            }

            // Ensure Date is set
            if (transaction.PaymentDate == default)
            {
                transaction.PaymentDate = DateTime.Now;
            }

            await _repository.AddAsync(transaction);
        }

        public async Task UpdateTransactionAsync(PaymentTransaction transaction)
        {
            await _repository.UpdateAsync(transaction);
        }

        public async Task DeleteTransactionAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}