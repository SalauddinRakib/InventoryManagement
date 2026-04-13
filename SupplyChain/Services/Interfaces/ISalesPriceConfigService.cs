using SupplyChain.Models.Entities;

namespace SupplyChain.Services.Interfaces
{
    public interface ISalesPriceConfigService
    {
        Task<IEnumerable<SalesPriceConfig>> GetAllConfigsAsync();
        Task<SalesPriceConfig?> GetConfigByIdAsync(int id);

        Task CreateConfigAsync(SalesPriceConfig config);
        Task UpdateConfigAsync(SalesPriceConfig config);
        Task DeleteConfigAsync(int id);
    }
}