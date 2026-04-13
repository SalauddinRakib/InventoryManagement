using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public interface ILotRepository
    {
        Task<IEnumerable<Lot>> GetAllAsync();
        Task<Lot?> GetByIdAsync(int id);

        // Find a specific lot by its unique text number (e.g. "LOT-2023-A1")
        Task<Lot?> GetByLotNumberAsync(string lotNumber);

        // Critical for scanning functionality
        Task<Lot?> GetByQRCodeAsync(string qrCode);

        // Get all lots for a specific product (e.g., all batches of "Paracetamol")
        Task<IEnumerable<Lot>> GetByProductIdAsync(int productId);

        // Get items expiring before a certain date
        Task<IEnumerable<Lot>> GetExpiringSoonAsync(DateTime expiryThreshold);

        Task AddAsync(Lot lot);
        Task UpdateAsync(Lot lot);
        Task DeleteAsync(int id);
    }
}