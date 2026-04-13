using SupplyChain.Data.Repositories;
using SupplyChain.Models.Entities;
using SupplyChain.Services.Interfaces;

namespace SupplyChain.Services.Implementations
{
    public class PurchaseDetailService : IPurchaseDetailService
    {
        private readonly IPurchaseDetailRepository _repository;

        public PurchaseDetailService(IPurchaseDetailRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<PurchaseDetail>> GetAllDetailsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<PurchaseDetail?> GetDetailByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<PurchaseDetail>> GetDetailsByPurchaseIdAsync(int purchaseMasterId)
        {
            return await _repository.GetByPurchaseMasterIdAsync(purchaseMasterId);
        }

        public async Task CreateDetailAsync(PurchaseDetail detail)
        {
            // Business Logic: Prevent zero quantity
            if (detail.Quantity <= 0)
            {
                throw new ArgumentException("Quantity must be greater than zero.");
            }
            // Business Logic: Prevent negative cost
            if (detail.UnitCost < 0)
            {
                throw new ArgumentException("Unit Cost cannot be negative.");
            }

            await _repository.AddAsync(detail);
        }

        public async Task UpdateDetailAsync(PurchaseDetail detail)
        {
            await _repository.UpdateAsync(detail);
        }

        public async Task DeleteDetailAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}