using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SupplyChain.Models.Entities;

namespace SupplyChain.Data.Repositories
{
    public interface IReportRepository
    {
        Task<DashboardStatsDto> GetDashboardStatsAsync(DateTime? startDate, DateTime? endDate);
        Task<List<ProductSalesStatsDto>> GetTopSellingProductsAsync(int count, DateTime? startDate, DateTime? endDate);
        Task<List<ProductSalesStatsDto>> GetLeastSellingProductsAsync(int count, DateTime? startDate, DateTime? endDate);
        Task<List<SalesMaster>> GetMonthlySalesReportAsync(int month, int year);
        
        // New Reports
        Task<DateWiseReportDto> GetDateWiseReportAsync(DateTime startDate, DateTime endDate);
        Task<List<StockReportDto>> GetStockReportAsync();
        Task<List<StockReportDto>> GetLowStockReportAsync(decimal threshold);
        Task<List<ProductProfitStatsDto>> GetTopProfitableProductsAsync(int count, DateTime? startDate, DateTime? endDate);
    }

    public class DashboardStatsDto
    {
        public decimal TotalRevenue { get; set; }
        public decimal TotalProfit { get; set; }
        public decimal TotalDue { get; set; }
        public int TotalInvoices { get; set; }
    }

    public class ProductSalesStatsDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal TotalQuantitySold { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class ProductProfitStatsDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal TotalProfit { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class DateWiseReportDto
    {
        public List<SalesMaster> Sales { get; set; }
        public List<PurchaseMaster> Purchases { get; set; }
        public decimal TotalSalesAmount { get; set; }
        public decimal TotalPurchaseAmount { get; set; }
    }

    public class StockReportDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductCode { get; set; }
        public string CategoryName { get; set; }
        public decimal AvailableQty { get; set; }
        public decimal InitialQty { get; set; }
        public decimal SoldQty { get; set; }
    }
}
