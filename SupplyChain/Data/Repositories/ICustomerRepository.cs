using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public interface ICustomerRepository
    {
        Task<IEnumerable<Customer>> GetAllAsync();
        Task<Customer?> GetByIdAsync(int id);

        // Bonus: It's very useful to look up customers by Phone
        Task<Customer?> GetByPhoneAsync(string phone);

        Task AddAsync(Customer customer);
        Task UpdateAsync(Customer customer);
        Task DeleteAsync(int id);
    }
}