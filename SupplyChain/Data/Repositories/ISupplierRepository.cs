using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public interface ISupplierRepository
    {
        Task<IEnumerable<Supplier>> GetAllAsync();

        // Useful for dropdowns (don't show deleted suppliers)
        Task<IEnumerable<Supplier>> GetAllActiveAsync();

        Task<Supplier?> GetByIdAsync(int id);

        // Avoid creating duplicate suppliers
        Task<Supplier?> GetByPhoneAsync(string phone);

        Task AddAsync(Supplier supplier);
        Task UpdateAsync(Supplier supplier);
        Task DeleteAsync(int id);
    }
}