using SupplyChain.Data.Repositories;
using SupplyChain.Models.Entities;
using SupplyChain.Services.Interfaces;

namespace SupplyChain.Services.Implementations
{
    public class SalesPriceConfigService : ISalesPriceConfigService
    {
        private readonly ISalesPriceConfigRepository _repository;

        public SalesPriceConfigService(ISalesPriceConfigRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<SalesPriceConfig>> GetAllConfigsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<SalesPriceConfig?> GetConfigByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task CreateConfigAsync(SalesPriceConfig config)
        {
            ValidateConfig(config);
            await _repository.AddAsync(config);
        }

        public async Task UpdateConfigAsync(SalesPriceConfig config)
        {
            ValidateConfig(config);
            await _repository.UpdateAsync(config);
        }

        public async Task DeleteConfigAsync(int id)
        {
            // If Products are using this Config, deleting it will crash the app.
            // In a real app, you should check for dependent products first.
            await _repository.DeleteAsync(id);
        }

        // Helper function to keep validation clean
        private void ValidateConfig(SalesPriceConfig config)
        {
            if (config.VatPercentage < 0)
                throw new ArgumentException("VAT cannot be negative.");

            if (config.SalesCommission < 0)
                throw new ArgumentException("Sales Commission cannot be negative.");

            if (config.SpecialCommission < 0)
                throw new ArgumentException("Special Commission cannot be negative.");
        }
    }
}