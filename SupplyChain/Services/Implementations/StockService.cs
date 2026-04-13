using SupplyChain.Data.Repositories;
using SupplyChain.Models.Entities;
using SupplyChain.Services.Interfaces;

namespace SupplyChain.Services.Implementations
{
    public class StockService : IStockService
    {
        private readonly IStockRepository _repository;

        public StockService(IStockRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Stock>> GetAllStocksAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Stock?> GetStockByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Stock>> GetStocksByProductAsync(int productId)
        {
            return await _repository.GetByProductIdAsync(productId);
        }

        public async Task InitializeStockFromPurchaseAsync(int lotId, int productId, decimal quantity)
        {
            var stock = new Stock
            {
                LotId = lotId,
                ProductId = productId,
                InitialQty = quantity,
                AvailableQty = quantity, // Initially available = initial
                IsStockOut = false
            };
            await _repository.AddAsync(stock);
        }

        public async Task RegisterSaleAsync(int stockId, decimal quantitySold)
        {
            var stock = await _repository.GetByIdAsync(stockId);
            if (stock == null) throw new Exception("Stock not found");

            if (stock.AvailableQty < quantitySold)
            {
                throw new Exception($"Insufficient stock. Available: {stock.AvailableQty}, Requested: {quantitySold}");
            }

            stock.SoldQty += quantitySold;
            RecalculateStatus(stock);

            await _repository.UpdateAsync(stock);
        }

        public async Task RegisterDamageAsync(int stockId, decimal quantityDamaged)
        {
            var stock = await _repository.GetByIdAsync(stockId);
            if (stock == null) throw new Exception("Stock not found");

            stock.DamagedQty += quantityDamaged;
            RecalculateStatus(stock);

            await _repository.UpdateAsync(stock);
        }

        public async Task UpdateStockAsync(Stock stock)
        {
            // Always ensure the math is correct before saving
            RecalculateStatus(stock);
            await _repository.UpdateAsync(stock);
        }

       
        //  formula: (Initial + SalesReturn) - (Sold + PurchaseReturn + Damaged + Wastage)
        private void RecalculateStatus(Stock stock)
        {
            decimal totalOut = stock.SoldQty + stock.PurchaseReturnQty + stock.DamagedQty + stock.WastageQty;
            decimal totalIn = stock.InitialQty + stock.SalesReturnQty;

            stock.AvailableQty = totalIn - totalOut;

            // Auto-update the boolean flag
            if (stock.AvailableQty <= 0)
            {
                stock.AvailableQty = 0; // Prevent negative numbers just in case
                stock.IsStockOut = true;
            }
            else
            {
                stock.IsStockOut = false;
            }
        }
    }
}