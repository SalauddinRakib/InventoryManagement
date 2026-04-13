using Microsoft.AspNetCore.Mvc;
using SupplyChain.Models.Entities;
using SupplyChain.Services.Interfaces;

namespace SupplyChain.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseMastersController : ControllerBase
    {
        private readonly IPurchaseMasterService _service;
        public PurchaseMastersController(IPurchaseMasterService service) { _service = service; }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllPurchasesAsync());

        [HttpPost]
        public async Task<IActionResult> Create(PurchaseMaster purchase)
        {
            // Note: This expects 'PurchaseDetails' list inside the JSON
            await _service.CreatePurchaseAsync(purchase);
            return Ok(purchase);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var purchase = await _service.GetPurchaseByIdAsync(id);
            if (purchase == null)
                return NotFound();

            return Ok(purchase);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, PurchaseMaster purchase)
        {
            if (id != purchase.Id)
                return BadRequest("ID mismatch");

            try 
            {
                await _service.UpdatePurchaseAsync(purchase);
                return Ok(purchase);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _service.DeletePurchaseAsync(id);
                return Ok();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}