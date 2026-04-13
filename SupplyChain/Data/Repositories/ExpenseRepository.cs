using Microsoft.EntityFrameworkCore;
using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public class ExpenseRepository : IExpenseRepository
    {
        private readonly ApplicationDbContext _context;

        public ExpenseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Expense>> GetAllAsync()
        {
            return await _context.Expenses
                                 .Include(e => e.ExpenseCategory)
                                 .Include(e => e.ExpenseDetails)
                                 .OrderByDescending(e => e.Date)
                                 .ToListAsync();
        }

        public async Task<Expense?> GetByIdAsync(int id)
        {
            return await _context.Expenses
                                 .Include(e => e.ExpenseCategory)
                                 .Include(e => e.ExpenseDetails)
                                 .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<IEnumerable<Expense>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.Expenses
                                 .Include(e => e.ExpenseCategory)
                                 .Include(e => e.ExpenseDetails)
                                 .Where(e => e.Date >= startDate && e.Date <= endDate)
                                 .OrderByDescending(e => e.Date)
                                 .ToListAsync();
        }

        public async Task<IEnumerable<Expense>> GetByCategoryIdAsync(int categoryId)
        {
            return await _context.Expenses
                                 .Include(e => e.ExpenseCategory)
                                 .Include(e => e.ExpenseDetails)
                                 .Where(e => e.ExpenseCategoryId == categoryId)
                                 .OrderByDescending(e => e.Date)
                                 .ToListAsync();
        }

        public async Task AddAsync(Expense expense)
        {
            await _context.Expenses.AddAsync(expense);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Expense expense)
        {
            _context.Expenses.Update(expense);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var expense = await _context.Expenses.FindAsync(id);
            if (expense != null)
            {
                _context.Expenses.Remove(expense);
                await _context.SaveChangesAsync();
            }
        }
    }
}