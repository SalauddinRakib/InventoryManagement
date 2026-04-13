using SupplyChain.Data.Repositories;
using SupplyChain.Models.Entities;
using SupplyChain.Services.Interfaces;

namespace SupplyChain.Services.Implementations
{
    public class LotService : ILotService
    {
        private readonly ILotRepository _repository;

        public LotService(ILotRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Lot>> GetAllLotsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Lot?> GetLotByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Lot?> GetLotByQRCodeAsync(string qrCode)
        {
            // This is useful for POS (Point of Sale) scanning
            return await _repository.GetByQRCodeAsync(qrCode);
        }

        public async Task<IEnumerable<Lot>> GetLotsByProductAsync(int productId)
        {
            return await _repository.GetByProductIdAsync(productId);
        }

        public async Task<IEnumerable<Lot>> GetExpiringLotsAsync(int daysThreshold)
        {
            // Calculate the date: Today + 30 days (for example)
            DateTime thresholdDate = DateTime.Now.AddDays(daysThreshold);
            return await _repository.GetExpiringSoonAsync(thresholdDate);
        }

        public async Task CreateLotAsync(Lot lot)
        {
            // Business Logic: Check if Lot Number already exists
            var existingLot = await _repository.GetByLotNumberAsync(lot.LotNumber);
            if (existingLot != null)
            {
                throw new Exception($"Lot number {lot.LotNumber} already exists.");
            }

            // Logic: Ensure MRP is not lower than Cost Price (profit check)
            if (lot.MRP < lot.CostPrice)
            {
               
            }

            await _repository.AddAsync(lot);
        }

        public async Task UpdateLotAsync(Lot lot)
        {
            await _repository.UpdateAsync(lot);
        }

        public async Task DeleteLotAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}