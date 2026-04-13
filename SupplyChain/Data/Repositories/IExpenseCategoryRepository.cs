using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public interface IExpenseCategoryRepository
    {
        Task<IEnumerable<ExpenseCategory>> GetAllAsync();
        Task<ExpenseCategory?> GetByIdAsync(int id);
        Task AddAsync(ExpenseCategory expenseCategory);
        Task UpdateAsync(ExpenseCategory expenseCategory);
        Task DeleteAsync(int id);
    }
}