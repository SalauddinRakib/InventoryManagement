using SupplyChain.Models.Entities;

namespace SupplyChain.Services.Interfaces
{
    public interface ISalesReturnService
    {
        Task<IEnumerable<SalesReturn>> GetAllReturnsAsync();
        Task<SalesReturn?> GetReturnByIdAsync(int id);
        Task<IEnumerable<SalesReturn>> GetReturnsByDateAsync(DateTime start, DateTime end);

        Task CreateReturnAsync(SalesReturn salesReturn);
        Task UpdateReturnAsync(SalesReturn salesReturn);
        Task DeleteReturnAsync(int id);
    }
}