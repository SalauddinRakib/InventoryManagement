using SupplyChain.Models.Entities;

namespace SupplyChain.Services.Interfaces
{
    public interface ILotService
    {
        Task<IEnumerable<Lot>> GetAllLotsAsync();
        Task<Lot?> GetLotByIdAsync(int id);
        Task<Lot?> GetLotByQRCodeAsync(string qrCode);

        Task<IEnumerable<Lot>> GetLotsByProductAsync(int productId);
        Task<IEnumerable<Lot>> GetExpiringLotsAsync(int daysThreshold); // Look ahead X days

        Task CreateLotAsync(Lot lot);
        Task UpdateLotAsync(Lot lot);
        Task DeleteLotAsync(int id);
    }
}