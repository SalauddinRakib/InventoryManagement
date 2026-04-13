using SupplyChain.Models.Entities;

namespace SupplyChain.Services.Interfaces
{
    public interface IExpenseService
    {
        Task<IEnumerable<Expense>> GetAllExpensesAsync();
        Task<Expense?> GetExpenseByIdAsync(int id);

        Task<IEnumerable<Expense>> GetExpensesByDateAsync(DateTime start, DateTime end);
        Task<IEnumerable<Expense>> GetExpensesByCategoryAsync(int categoryId);

        Task CreateExpenseAsync(Expense expense);
        Task UpdateExpenseAsync(Expense expense);
        Task DeleteExpenseAsync(int id);
    }
}