using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public interface IUnitRepository
    {
        Task<IEnumerable<Unit>> GetAllAsync();
        Task<Unit?> GetByIdAsync(int id);

        // Validation: Check if "KG" already exists
        Task<Unit?> GetByNameAsync(string name);

        Task AddAsync(Unit unit);
        Task UpdateAsync(Unit unit);
        Task DeleteAsync(int id);
    }
}