using SupplyChain.Data.Repositories;
using SupplyChain.Models.Entities;
using SupplyChain.Services.Interfaces;

namespace SupplyChain.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Product?> GetProductByCodeAsync(string code)
        {
            return await _repository.GetByCodeAsync(code);
        }

        public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId)
        {
            return await _repository.GetByCategoryIdAsync(categoryId);
        }

        public async Task<IEnumerable<Product>> SearchProductsAsync(string? searchTerm, int? categoryId)
        {
            return await _repository.SearchProductsAsync(searchTerm, categoryId);
        }

        public async Task CreateProductAsync(Product product)
        {
            // Business Rule: Product Code must be unique
            var existingProduct = await _repository.GetByCodeAsync(product.Code);
            if (existingProduct != null)
            {
                throw new Exception($"Product code '{product.Code}' already exists.");
            }

            await _repository.AddAsync(product);
        }

        public async Task UpdateProductAsync(Product product)
        {
            await _repository.UpdateAsync(product);
        }

        public async Task DeleteProductAsync(int id)
        {
            
            await _repository.DeleteAsync(id);
        }
    }
}