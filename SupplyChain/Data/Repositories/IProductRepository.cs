using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);

        // Critical for Barcode Scanners
        Task<Product?> GetByCodeAsync(string code);

        // Filter by Category (e.g., Show all "Electronics")
        Task<IEnumerable<Product>> GetByCategoryIdAsync(int categoryId);

        // Search products by name or code with optional category filter
        Task<IEnumerable<Product>> SearchProductsAsync(string? searchTerm, int? categoryId);

        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
    }
}