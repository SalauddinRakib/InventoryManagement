using Microsoft.AspNetCore.Mvc;
using SupplyChain.Models.Entities;
using SupplyChain.Services.Interfaces;

namespace SupplyChain.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesMastersController : ControllerBase
    {
        private readonly ISalesMasterService _service;
        public SalesMastersController(ISalesMasterService service) { _service = service; }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllSalesAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var sale = await _service.GetSaleByIdAsync(id);
            if (sale == null) return NotFound();
            return Ok(sale);
        }

        [HttpPost]
        public async Task<IActionResult> Create(SalesMaster sale)
        {
            try
            {
                await _service.CreateSaleAsync(sale);
                return Ok(sale);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message); // Handles Stock Shortage errors
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, SalesMaster sale)
        {
            try
            {
                if (id != sale.Id) return BadRequest("ID mismatch");
                await _service.UpdateSaleAsync(sale);
                return Ok(sale);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _service.DeleteSaleAsync(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}