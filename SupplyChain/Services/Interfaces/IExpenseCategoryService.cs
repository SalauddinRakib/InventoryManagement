using SupplyChain.Models.Entities;

namespace SupplyChain.Services.Interfaces
{
    public interface IExpenseCategoryService
    {
        Task<IEnumerable<ExpenseCategory>> GetAllCategoriesAsync();
        Task<ExpenseCategory?> GetCategoryByIdAsync(int id);
        Task CreateCategoryAsync(ExpenseCategory category);
        Task UpdateCategoryAsync(ExpenseCategory category);
        Task DeleteCategoryAsync(int id);
    }
}