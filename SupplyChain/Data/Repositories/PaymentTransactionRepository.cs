using Microsoft.EntityFrameworkCore;
using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public class PaymentTransactionRepository : IPaymentTransactionRepository
    {
        private readonly ApplicationDbContext _context;

        public PaymentTransactionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PaymentTransaction>> GetAllAsync()
        {
            return await _context.PaymentTransactions
                                 .Include(pt => pt.Customer)
                                 .Include(pt => pt.Supplier)
                                 .OrderByDescending(pt => pt.PaymentDate)
                                 .ToListAsync();
        }

        
        public async Task<PaymentTransaction?> GetByIdAsync(int id)
        {
            return await _context.PaymentTransactions
                                 .Include(pt => pt.Customer)
                                 .Include(pt => pt.Supplier)
                                 .FirstOrDefaultAsync(pt => pt.Id == id);
        }

        public async Task<PaymentTransaction?> GetByTrxIdAsync(string trxId)
        {
            return await _context.PaymentTransactions
                                 .FirstOrDefaultAsync(pt => pt.TrxId == trxId);
        }

        public async Task<IEnumerable<PaymentTransaction>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.PaymentTransactions
                                 .Where(pt => pt.PaymentDate >= startDate && pt.PaymentDate <= endDate)
                                 .Include(pt => pt.Customer)
                                 .Include(pt => pt.Supplier)
                                 .OrderByDescending(pt => pt.PaymentDate)
                                 .ToListAsync();
        }

        public async Task<IEnumerable<PaymentTransaction>> GetByCustomerIdAsync(int customerId)
        {
            return await _context.PaymentTransactions
                                 .Where(pt => pt.CustomerId == customerId)
                                 .OrderByDescending(pt => pt.PaymentDate)
                                 .ToListAsync();
        }

        public async Task<IEnumerable<PaymentTransaction>> GetBySupplierIdAsync(int supplierId)
        {
            return await _context.PaymentTransactions
                                 .Where(pt => pt.SupplierId == supplierId)
                                 .OrderByDescending(pt => pt.PaymentDate)
                                 .ToListAsync();
        }

        public async Task<IEnumerable<PaymentTransaction>> GetByPurchaseMasterIdAsync(int purchaseId)
        {
            return await _context.PaymentTransactions
                                 .Where(pt => pt.PurchaseMasterId == purchaseId)
                                 .OrderByDescending(pt => pt.PaymentDate)
                                 .ToListAsync();
        }

        public async Task AddAsync(PaymentTransaction transaction)
        {
            await _context.PaymentTransactions.AddAsync(transaction);
            await _context.SaveChangesAsync();
        }

        
        public async Task UpdateAsync(PaymentTransaction transaction)
        {
            _context.PaymentTransactions.Update(transaction);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var trx = await _context.PaymentTransactions.FindAsync(id);
            if (trx != null)
            {
                _context.PaymentTransactions.Remove(trx);
                await _context.SaveChangesAsync();
            }
        }
    }
}