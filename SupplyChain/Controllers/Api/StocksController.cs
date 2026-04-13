using Microsoft.AspNetCore.Mvc;
using SupplyChain.Models.Entities;
using SupplyChain.Services.Interfaces;

namespace SupplyChain.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class StocksController : ControllerBase
    {
        private readonly IStockService _service;

        public StocksController(IStockService service)
        {
            _service = service;
        }

        // GET: api/Stocks
        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllStocksAsync());

        // GET: api/Stocks/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var stock = await _service.GetStockByIdAsync(id);
            if (stock == null)
                return NotFound();

            return Ok(stock);
        }

        // GET: api/Stocks/product/1
        [HttpGet("product/{productId}")]
        public async Task<IActionResult> GetByProduct(int productId)
            => Ok(await _service.GetStocksByProductAsync(productId));

        // GET: api/Stocks/available/1 (Frontend needs this)
        [HttpGet("available/{productId}")]
        public async Task<IActionResult> GetAvailableStocks(int productId)
        {
            var stocks = await _service.GetStocksByProductAsync(productId);
            return Ok(stocks);
        }

        // PUT: api/Stocks/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStock(int id, [FromBody] Stock stock)
        {
            if (id != stock.Id)
                return BadRequest("ID mismatch");

            try
            {
                await _service.UpdateStockAsync(stock);
                return Ok(stock);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}