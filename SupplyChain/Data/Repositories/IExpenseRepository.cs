using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public interface IExpenseRepository
    {
        Task<IEnumerable<Expense>> GetAllAsync();
        Task<Expense?> GetByIdAsync(int id);

        // Specific for Expenses: Filter by Date Range
        Task<IEnumerable<Expense>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);

        // Specific for Expenses: Filter by Category
        Task<IEnumerable<Expense>> GetByCategoryIdAsync(int categoryId);

        Task AddAsync(Expense expense);
        Task UpdateAsync(Expense expense);
        Task DeleteAsync(int id);
    }
}