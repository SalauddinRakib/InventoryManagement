using SupplyChain.Data.Repositories;
using SupplyChain.Models.Entities;
using SupplyChain.Services.Interfaces;

namespace SupplyChain.Services.Implementations
{
    public class SalesDetailService : ISalesDetailService
    {
        private readonly ISalesDetailRepository _repository;

        public SalesDetailService(ISalesDetailRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<SalesDetail>> GetAllDetailsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<SalesDetail?> GetDetailByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<SalesDetail>> GetDetailsBySalesIdAsync(int salesMasterId)
        {
            return await _repository.GetBySalesMasterIdAsync(salesMasterId);
        }

        public async Task CreateDetailAsync(SalesDetail detail)
        {
            // Business Logic: Quantity Check
            if (detail.Quantity <= 0)
            {
                throw new ArgumentException("Sales quantity must be greater than zero.");
            }

            // Business Logic: Price Check
            if (detail.UnitPrice < 0)
            {
                throw new ArgumentException("Unit Price cannot be negative.");
            }

            await _repository.AddAsync(detail);
        }

        public async Task UpdateDetailAsync(SalesDetail detail)
        {
            await _repository.UpdateAsync(detail);
        }

        public async Task DeleteDetailAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}