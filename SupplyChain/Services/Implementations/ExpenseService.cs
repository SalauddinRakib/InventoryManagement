using SupplyChain.Data.Repositories;
using SupplyChain.Models.Entities;
using SupplyChain.Services.Interfaces;

namespace SupplyChain.Services.Implementations
{
    public class ExpenseService : IExpenseService
    {
        private readonly IExpenseRepository _repository;

        public ExpenseService(IExpenseRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Expense>> GetAllExpensesAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Expense?> GetExpenseByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Expense>> GetExpensesByDateAsync(DateTime start, DateTime end)
        {
            // Business Logic: Ensure start date is not after end date
            if (start > end)
            {
                // Swap them or handle error. Here we just swap for safety.
                (start, end) = (end, start);
            }
            return await _repository.GetByDateRangeAsync(start, end);
        }

        public async Task<IEnumerable<Expense>> GetExpensesByCategoryAsync(int categoryId)
        {
            return await _repository.GetByCategoryIdAsync(categoryId);
        }

        public async Task CreateExpenseAsync(Expense expense)
        {
            // Logic: Ensure amount is positive
            if (expense.TotalAmount < 0) throw new ArgumentException("Expense cannot be negative.");

            await _repository.AddAsync(expense);
        }

        public async Task UpdateExpenseAsync(Expense expense)
        {
            await _repository.UpdateAsync(expense);
        }

        public async Task DeleteExpenseAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}