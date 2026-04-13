using Microsoft.AspNetCore.Mvc;
using SupplyChain.Data.Repositories;
using System;
using System.Threading.Tasks;

namespace SupplyChain.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly IReportRepository _repository;

        public ReportsController(IReportRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("dashboard")]
        public async Task<ActionResult<DashboardStatsDto>> GetDashboardStats(DateTime? startDate, DateTime? endDate)
        {
            return Ok(await _repository.GetDashboardStatsAsync(startDate, endDate));
        }

        [HttpGet("top-products")]
        public async Task<IActionResult> GetTopProducts(int count = 5, DateTime? startDate = null, DateTime? endDate = null)
        {
            return Ok(await _repository.GetTopSellingProductsAsync(count, startDate, endDate));
        }

        [HttpGet("least-products")]
        public async Task<IActionResult> GetLeastProducts(int count = 5, DateTime? startDate = null, DateTime? endDate = null)
        {
            return Ok(await _repository.GetLeastSellingProductsAsync(count, startDate, endDate));
        }

        [HttpGet("monthly")]
        public async Task<IActionResult> GetMonthlyReport(int month, int year)
        {
            var data = await _repository.GetMonthlySalesReportAsync(month, year);
            return Ok(data);
        }

        [HttpGet("date-wise")]
        public async Task<IActionResult> GetDateWiseReport(DateTime startDate, DateTime endDate)
        {
            return Ok(await _repository.GetDateWiseReportAsync(startDate, endDate));
        }

        [HttpGet("stock")]
        public async Task<IActionResult> GetStockReport()
        {
            return Ok(await _repository.GetStockReportAsync());
        }

        [HttpGet("low-stock")]
        public async Task<IActionResult> GetLowStockReport(decimal threshold = 10)
        {
            return Ok(await _repository.GetLowStockReportAsync(threshold));
        }

        [HttpGet("top-profitable")]
        public async Task<IActionResult> GetTopProfitable(int count = 10, DateTime? startDate = null, DateTime? endDate = null)
        {
            return Ok(await _repository.GetTopProfitableProductsAsync(count, startDate, endDate));
        }
    }
}
