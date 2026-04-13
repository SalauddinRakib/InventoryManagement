using SupplyChain.Data.Repositories;
using SupplyChain.Models.Entities;
using SupplyChain.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace SupplyChain.Services.Implementations
{
    public class SalesMasterService : ISalesMasterService
    {
        private readonly ISalesMasterRepository _repository;
        private readonly IStockRepository _stockRepository;
        private readonly Data.ApplicationDbContext _context;

        public SalesMasterService(ISalesMasterRepository repository, IStockRepository stockRepository, Data.ApplicationDbContext context)
        {
            _repository = repository;
            _stockRepository = stockRepository;
            _context = context;
        }

        public async Task<IEnumerable<SalesMaster>> GetAllSalesAsync()
        {
            return await _repository.GetAllAsync();
        }

 
        public async Task<SalesMaster?> GetSaleByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        
        public async Task<SalesMaster?> GetSaleByInvoiceNoAsync(string invoiceNo)
        {
            return await _repository.GetByInvoiceNoAsync(invoiceNo);
        }

      
        public async Task<IEnumerable<SalesMaster>> GetSalesByDateAsync(DateTime start, DateTime end)
        {
            return await _repository.GetByDateRangeAsync(start, end);
        }


        public async Task<IEnumerable<SalesMaster>> GetCustomerSalesHistoryAsync(int customerId)
        {
            return await _repository.GetByCustomerIdAsync(customerId);
        }

 
        public async Task CreateSaleAsync(SalesMaster salesMaster)
        {
            //  Business Logic: Auto-calculate Due Amount and Status
            salesMaster.DueAmount = salesMaster.NetPayable - salesMaster.PaidAmount;
            salesMaster.Status = salesMaster.DueAmount > 0 ? "Pending" : "Completed";

            //  STOCK DEDUCTION LOGIC
            if (salesMaster.SalesDetails != null && salesMaster.SalesDetails.Any())
            {
                foreach (var detail in salesMaster.SalesDetails)
                {
                    if (detail.StockId <= 0)
                    {
                        throw new ArgumentException($"Stock ID is required for Product ID: {detail.ProductId}");
                    }

                    var stock = await _stockRepository.GetByIdAsync(detail.StockId);

                    if (stock == null)
                    {
                        throw new Exception($"Stock record not found for Stock ID: {detail.StockId}");
                    }

                    if (stock.AvailableQty < detail.Quantity)
                    {
                        throw new Exception($"Insufficient Stock! Available: {stock.AvailableQty}, Requested: {detail.Quantity}");
                    }

                    // Deduct Stock
                    stock.AvailableQty -= detail.Quantity;
                    stock.SoldQty += detail.Quantity;

                    // Update Stock
                    await _stockRepository.UpdateAsync(stock);
                }
            }

            //  Update Customer Balance
            if (salesMaster.CustomerId.HasValue && salesMaster.CustomerId.Value > 0)
            {
                var customer = await _context.Customers.FindAsync(salesMaster.CustomerId.Value);
                if (customer != null)
                {
                    customer.DueAmount += salesMaster.DueAmount;
                    _context.Customers.Update(customer);
                }
            }

            //  Save Sales Invoice
            await _repository.AddAsync(salesMaster);
        }

       
        public async Task UpdateSaleAsync(SalesMaster salesMaster)
        {
            // Get original sale to see previous due amount
            var oldSale = await _context.SalesMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == salesMaster.Id);

            decimal oldDue = oldSale?.DueAmount ?? 0;

            salesMaster.DueAmount = salesMaster.NetPayable - salesMaster.PaidAmount;
            salesMaster.Status = salesMaster.DueAmount > 0 ? "Pending" : "Completed";

            // Adjust Customer Balance if changed
            if (salesMaster.CustomerId.HasValue && salesMaster.CustomerId.Value > 0)
            {
                var customer = await _context.Customers.FindAsync(salesMaster.CustomerId.Value);
                if (customer != null)
                {
                    customer.DueAmount -= oldDue;
                    customer.DueAmount += salesMaster.DueAmount;
                    _context.Customers.Update(customer);
                }
            }

            await _repository.UpdateAsync(salesMaster);
        }

        public async Task DeleteSaleAsync(int id)
        {
            // Cascade Delete: Must delete in reverse order of foreign key dependencies
            // Order: SalesReturns → SalesDetails → SalesMaster
            
            var sale = await _repository.GetByIdAsync(id);
            if (sale == null)
            {
                throw new Exception($"Sale with ID {id} not found");
            }

            //  Get all SalesDetails for this sale
            var salesDetails = sale.SalesDetails?.ToList() ?? new List<SalesDetail>();

            //  For each SalesDetail, delete related SalesReturns first
            foreach (var detail in salesDetails)
            {
                // Find and delete all SalesReturns that reference this SalesDetail
                var relatedReturns = await _context.SalesReturns
                    .Where(sr => sr.SalesDetailId == detail.Id)
                    .ToListAsync();
                
                if (relatedReturns.Any())
                {
                    _context.SalesReturns.RemoveRange(relatedReturns);
                }
            }

            // Save the deletion of SalesReturns
            await _context.SaveChangesAsync();

            //  Now delete the SalesMaster (EF will cascade delete SalesDetails)
            await _repository.DeleteAsync(id);
        }
    }
}