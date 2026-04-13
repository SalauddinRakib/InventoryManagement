using Microsoft.AspNetCore.Mvc;
using SupplyChain.Models.Entities;
using SupplyChain.Services.Interfaces;

namespace SupplyChain.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseReturnsController : ControllerBase
    {
        private readonly IPurchaseReturnService _service;
        public PurchaseReturnsController(IPurchaseReturnService service) { _service = service; }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllReturnsAsync());

        [HttpPost]
        public async Task<IActionResult> Create(PurchaseReturn purchaseReturn)
        {
            await _service.CreateReturnAsync(purchaseReturn);
            return Ok(purchaseReturn);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var ret = await _service.GetReturnByIdAsync(id);
            if (ret == null) return NotFound();
            return Ok(ret);
        }
    }
}