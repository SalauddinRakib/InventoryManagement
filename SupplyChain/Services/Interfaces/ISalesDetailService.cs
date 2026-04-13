using SupplyChain.Models.Entities;

namespace SupplyChain.Services.Interfaces
{
    public interface ISalesDetailService
    {
        Task<IEnumerable<SalesDetail>> GetAllDetailsAsync();
        Task<SalesDetail?> GetDetailByIdAsync(int id);
        Task<IEnumerable<SalesDetail>> GetDetailsBySalesIdAsync(int salesMasterId);

        Task CreateDetailAsync(SalesDetail detail);
        Task UpdateDetailAsync(SalesDetail detail);
        Task DeleteDetailAsync(int id);
    }
}