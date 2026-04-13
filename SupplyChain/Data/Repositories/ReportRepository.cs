using Microsoft.EntityFrameworkCore;
using SupplyChain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SupplyChain.Data.Repositories
{
    public class ReportRepository : IReportRepository
    {
        private readonly ApplicationDbContext _context;

        public ReportRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardStatsDto> GetDashboardStatsAsync(DateTime? startDate, DateTime? endDate)
        {
            var query = _context.SalesMasters.AsQueryable();

            if (startDate.HasValue)
                query = query.Where(s => s.SaleDate >= startDate.Value);
            
            if (endDate.HasValue)
                query = query.Where(s => s.SaleDate <= endDate.Value);

            var sales = await query
                .Include(s => s.SalesDetails)
                .ThenInclude(sd => sd.Stock)
                .ThenInclude(st => st.Lot)
                .ToListAsync();

            decimal totalRevenue = sales.Sum(s => s.NetPayable);
            decimal totalDue = sales.Sum(s => s.DueAmount);
            int totalInvoices = sales.Count;

            decimal totalProfit = 0;
            foreach (var sale in sales)
            {
                if (sale.SalesDetails != null)
                {
                    foreach (var detail in sale.SalesDetails)
                    {
                       
                        decimal costPrice = detail.Stock?.Lot?.CostPrice ?? 0;
                        decimal revenue = detail.UnitPrice * detail.Quantity;
                        decimal cost = costPrice * detail.Quantity;
                        
                        totalProfit += (revenue - cost);
                    }
                }
            }

          

            return new DashboardStatsDto
            {
                TotalRevenue = totalRevenue,
                TotalProfit = totalProfit,
                TotalDue = totalDue,
                TotalInvoices = totalInvoices
            };
        }

        public async Task<List<ProductSalesStatsDto>> GetLeastSellingProductsAsync(int count, DateTime? startDate, DateTime? endDate)
        {
            var query = _context.SalesDetails.Include(sd => sd.Product).AsQueryable();

            if (startDate.HasValue)
                query = query.Where(sd => sd.SalesMaster.SaleDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(sd => sd.SalesMaster.SaleDate <= endDate.Value);

            var stats = await query
                .GroupBy(sd => new { sd.ProductId, sd.Product.Name })
                .Select(g => new ProductSalesStatsDto
                {
                    ProductId = g.Key.ProductId,
                    ProductName = g.Key.Name,
                    TotalQuantitySold = g.Sum(sd => sd.Quantity),
                    TotalRevenue = g.Sum(sd => sd.Quantity * sd.UnitPrice)
                })
                .OrderBy(x => x.TotalQuantitySold)
                .Take(count)
                .ToListAsync();

            return stats;
        }

        public async Task<List<SalesMaster>> GetMonthlySalesReportAsync(int month, int year)
        {
            return await _context.SalesMasters
                .Include(s => s.Customer)
                .Include(s => s.SalesDetails)
                .ThenInclude(sd => sd.Product)
                .Where(s => s.SaleDate.Month == month && s.SaleDate.Year == year)
                .OrderByDescending(s => s.SaleDate)
                .ToListAsync();
        }

        public async Task<List<ProductSalesStatsDto>> GetTopSellingProductsAsync(int count, DateTime? startDate, DateTime? endDate)
        {
            var query = _context.SalesDetails.Include(sd => sd.Product).AsQueryable();

            if (startDate.HasValue)
                query = query.Where(sd => sd.SalesMaster.SaleDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(sd => sd.SalesMaster.SaleDate <= endDate.Value);

            var stats = await query
                .GroupBy(sd => new { sd.ProductId, sd.Product.Name })
                .Select(g => new ProductSalesStatsDto
                {
                    ProductId = g.Key.ProductId,
                    ProductName = g.Key.Name,
                    TotalQuantitySold = g.Sum(sd => sd.Quantity),
                    TotalRevenue = g.Sum(sd => sd.Quantity * sd.UnitPrice)
                })
                .OrderByDescending(x => x.TotalQuantitySold)
                .Take(count)
                .ToListAsync();

            return stats;
        }

        public async Task<DateWiseReportDto> GetDateWiseReportAsync(DateTime startDate, DateTime endDate)
        {
            var sales = await _context.SalesMasters
                .Include(s => s.Customer)
                .Include(s => s.SalesDetails)
                .ThenInclude(sd => sd.Product)
                .Where(s => s.SaleDate >= startDate && s.SaleDate <= endDate)
                .OrderByDescending(s => s.SaleDate)
                .ToListAsync();

            var purchases = await _context.PurchaseMasters
                .Include(p => p.Supplier)
                .Include(p => p.PurchaseDetails)
                .ThenInclude(pd => pd.Product)
                .Where(p => p.PurchaseDate >= startDate && p.PurchaseDate <= endDate)
                .OrderByDescending(p => p.PurchaseDate)
                .ToListAsync();

            return new DateWiseReportDto
            {
                Sales = sales,
                Purchases = purchases,
                TotalSalesAmount = sales.Sum(s => s.NetPayable),
                TotalPurchaseAmount = purchases.Sum(p => p.TotalAmount)
            };
        }

        public async Task<List<StockReportDto>> GetStockReportAsync()
        {
            return await _context.Stocks
                .Include(s => s.Product)
                .ThenInclude(p => p.Category)
                .GroupBy(s => new { s.ProductId, s.Product.Name, s.Product.Code, CategoryName = s.Product.Category.Name })
                .Select(g => new StockReportDto
                {
                    ProductId = g.Key.ProductId,
                    ProductName = g.Key.Name,
                    ProductCode = g.Key.Code,
                    CategoryName = g.Key.CategoryName,
                    AvailableQty = g.Sum(s => s.AvailableQty),
                    InitialQty = g.Sum(s => s.InitialQty),
                    SoldQty = g.Sum(s => s.SoldQty)
                })
                .OrderBy(x => x.ProductName)
                .ToListAsync();
        }

        public async Task<List<StockReportDto>> GetLowStockReportAsync(decimal threshold)
        {
            var stocks = await GetStockReportAsync();
            return stocks.Where(s => s.AvailableQty <= threshold).ToList();
        }

        public async Task<List<ProductProfitStatsDto>> GetTopProfitableProductsAsync(int count, DateTime? startDate, DateTime? endDate)
        {
            var query = _context.SalesDetails
                .Include(sd => sd.Product)
                .Include(sd => sd.Stock)
                .ThenInclude(st => st.Lot)
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(sd => sd.SalesMaster.SaleDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(sd => sd.SalesMaster.SaleDate <= endDate.Value);

            var items = await query.ToListAsync();

            var stats = items
                .GroupBy(sd => new { sd.ProductId, sd.Product.Name })
                .Select(g => new ProductProfitStatsDto
                {
                    ProductId = g.Key.ProductId,
                    ProductName = g.Key.Name,
                    TotalRevenue = g.Sum(sd => sd.Quantity * sd.UnitPrice),
                    TotalProfit = g.Sum(sd => (sd.UnitPrice - (sd.Stock?.Lot?.CostPrice ?? 0)) * sd.Quantity)
                })
                .OrderByDescending(x => x.TotalProfit)
                .Take(count)
                .ToList();

            return stats;
        }
    }
}
