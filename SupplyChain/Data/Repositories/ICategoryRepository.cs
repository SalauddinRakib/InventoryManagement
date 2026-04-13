using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int id);
        Task AddAsync(Category category);
        Task UpdateAsync(Category category);
        Task DeleteAsync(int id);

        // Bonus: Specific method for your Parent/Child relationship
        Task<IEnumerable<Category>> GetSubCategoriesAsync(int parentId);
    }
}