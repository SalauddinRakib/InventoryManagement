using SupplyChain.Data.Repositories;
using SupplyChain.Models.Entities;
using SupplyChain.Services.Interfaces;

namespace SupplyChain.Services.Implementations
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repository;

        public CustomerService(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Customer?> GetCustomerByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Customer?> GetCustomerByPhoneAsync(string phone)
        {
            return await _repository.GetByPhoneAsync(phone);
        }

        public async Task CreateCustomerAsync(Customer customer)
        {
            if (!string.IsNullOrEmpty(customer.Phone))
            {
                var existing = await _repository.GetByPhoneAsync(customer.Phone);
                if (existing != null)
                {
                    throw new Exception($"A customer with phone {customer.Phone} already exists.");
                }
            }
            await _repository.AddAsync(customer);
        }

        public async Task UpdateCustomerAsync(Customer customer)
        {
            if (!string.IsNullOrEmpty(customer.Phone))
            {
                var existing = await _repository.GetByPhoneAsync(customer.Phone);
                if (existing != null && existing.Id != customer.Id)
                {
                    throw new Exception($"A customer with phone {customer.Phone} already exists.");
                }
            }
            await _repository.UpdateAsync(customer);
        }

        public async Task DeleteCustomerAsync(int id)
        {
            
            await _repository.DeleteAsync(id);
        }
    }
}