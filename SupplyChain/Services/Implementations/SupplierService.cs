using SupplyChain.Data.Repositories;
using SupplyChain.Models.Entities;
using SupplyChain.Services.Interfaces;

namespace SupplyChain.Services.Implementations
{
    public class SupplierService : ISupplierService
    {
        private readonly ISupplierRepository _repository;

        public SupplierService(ISupplierRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Supplier>> GetAllSuppliersAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<IEnumerable<Supplier>> GetActiveSuppliersAsync()
        {
            return await _repository.GetAllActiveAsync();
        }

        public async Task<Supplier?> GetSupplierByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task CreateSupplierAsync(Supplier supplier)
        {
            // Business Logic: Check if Phone number already exists
            if (!string.IsNullOrEmpty(supplier.Phone))
            {
                var existing = await _repository.GetByPhoneAsync(supplier.Phone);
                if (existing != null)
                {
                    throw new Exception($"A supplier with phone {supplier.Phone} already exists.");
                }
            }

            // Ensure IsActive is true by default
            supplier.IsActive = true;

            await _repository.AddAsync(supplier);
        }

        public async Task UpdateSupplierAsync(Supplier supplier)
        {
            // Business Logic: Check if Phone number already exists for another supplier
            if (!string.IsNullOrEmpty(supplier.Phone))
            {
                var existing = await _repository.GetByPhoneAsync(supplier.Phone);
                if (existing != null && existing.Id != supplier.Id)
                {
                    throw new Exception($"A supplier with phone {supplier.Phone} already exists.");
                }
            }

            await _repository.UpdateAsync(supplier);
        }

        public async Task DeleteSupplierAsync(int id)
        {
          
            await _repository.DeleteAsync(id);
        }
    }
}