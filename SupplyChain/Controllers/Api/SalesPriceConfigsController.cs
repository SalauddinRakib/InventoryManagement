using Microsoft.AspNetCore.Mvc;
using SupplyChain.Models.Entities;
using SupplyChain.Services.Interfaces;

namespace SupplyChain.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesPriceConfigsController : ControllerBase
    {
        private readonly ISalesPriceConfigService _service;
        public SalesPriceConfigsController(ISalesPriceConfigService service) { _service = service; }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllConfigsAsync());

        [HttpPost]
        public async Task<IActionResult> Create(SalesPriceConfig config)
        {
            await _service.CreateConfigAsync(config);
            return Ok(config);
        }
    }
}