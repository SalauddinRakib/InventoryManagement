using Microsoft.EntityFrameworkCore;
using SupplyChain.Data;
using SupplyChain.Data.Repositories;
using SupplyChain.Models.Entities;
using SupplyChain.Services.Interfaces;

namespace SupplyChain.Services.Implementations
{
    public class PurchaseReturnService : IPurchaseReturnService
    {
        private readonly IPurchaseReturnRepository _repository;
        private readonly ApplicationDbContext _context;
        private readonly IStockRepository _stockRepository; 
        private readonly ILotRepository _lotRepository; 

       
        public PurchaseReturnService(
            IPurchaseReturnRepository repository,
            ApplicationDbContext context,
            IStockRepository stockRepository, 
            ILotRepository lotRepository) 
        {
            _repository = repository;
            _context = context;
            _stockRepository = stockRepository; 
            _lotRepository = lotRepository; 
        }

        public async Task<IEnumerable<PurchaseReturn>> GetAllReturnsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<PurchaseReturn?> GetReturnByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<PurchaseReturn>> GetReturnsByDateAsync(DateTime start, DateTime end)
        {
            return await _repository.GetByDateRangeAsync(start, end);
        }

        
        public async Task CreateReturnAsync(PurchaseReturn purchaseReturn)
        {
            
            if (purchaseReturn.ReturnQty <= 0)
                throw new ArgumentException("Return quantity must be greater than zero.");

            
            var purchaseDetail = await _context.PurchaseDetails
                .Include(pd => pd.Lot)
                .ThenInclude(l => l.Stock)
                .FirstOrDefaultAsync(pd => pd.Id == purchaseReturn.PurchaseDetailId);

            if (purchaseDetail?.Lot?.Stock == null)
                throw new Exception("Linked stock not found.");

          
            var stock = purchaseDetail.Lot.Stock;
            stock.PurchaseReturnQty += purchaseReturn.ReturnQty;

            
            RecalculateStock(stock);

            // Save stock changes
            await _stockRepository.UpdateAsync(stock);

            // Save purchase return record
            await _repository.AddAsync(purchaseReturn);
        }

        private void RecalculateStock(Stock stock)
        {
            decimal totalOut = stock.SoldQty + stock.PurchaseReturnQty +
                               stock.DamagedQty + stock.WastageQty;
            decimal totalIn = stock.InitialQty + stock.SalesReturnQty;

            stock.AvailableQty = totalIn - totalOut;
            stock.IsStockOut = stock.AvailableQty <= 0;
        }
        public async Task UpdateReturnAsync(PurchaseReturn purchaseReturn)
        {
            await _repository.UpdateAsync(purchaseReturn);
        }

        
        public async Task DeleteReturnAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}