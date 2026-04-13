using SupplyChain.Data.Repositories;
using SupplyChain.Models.Entities;
using SupplyChain.Services.Interfaces;

namespace SupplyChain.Services.Implementations
{
    public class SalesReturnService : ISalesReturnService
    {
        private readonly ISalesReturnRepository _repository;

        public SalesReturnService(ISalesReturnRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<SalesReturn>> GetAllReturnsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<SalesReturn?> GetReturnByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<SalesReturn>> GetReturnsByDateAsync(DateTime start, DateTime end)
        {
            return await _repository.GetByDateRangeAsync(start, end);
        }

        public async Task CreateReturnAsync(SalesReturn salesReturn)
        {
            // Business Logic: Input Validation
            if (salesReturn.ReturnQty <= 0)
            {
                throw new ArgumentException("Return quantity must be greater than zero.");
            }

           

            await _repository.AddAsync(salesReturn);
        }

        public async Task UpdateReturnAsync(SalesReturn salesReturn)
        {
            await _repository.UpdateAsync(salesReturn);
        }

        public async Task DeleteReturnAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}