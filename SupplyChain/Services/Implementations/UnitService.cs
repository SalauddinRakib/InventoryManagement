using SupplyChain.Data.Repositories;
using SupplyChain.Models.Entities;
using SupplyChain.Services.Interfaces;

namespace SupplyChain.Services.Implementations
{
    public class UnitService : IUnitService
    {
        private readonly IUnitRepository _repository;

        public UnitService(IUnitRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Unit>> GetAllUnitsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Unit?> GetUnitByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task CreateUnitAsync(Unit unit)
        {
           
            var existing = await _repository.GetByNameAsync(unit.Name);
            if (existing != null)
            {
                throw new Exception($"Unit '{unit.Name}' or '{unit.ShortName}' already exists.");
            }

            await _repository.AddAsync(unit);
        }

        public async Task UpdateUnitAsync(Unit unit)
        {
            await _repository.UpdateAsync(unit);
        }

        public async Task DeleteUnitAsync(int id)
        {
            
            await _repository.DeleteAsync(id);
        }
    }
}