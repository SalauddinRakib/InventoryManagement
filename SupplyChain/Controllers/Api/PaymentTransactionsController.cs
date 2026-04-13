using Microsoft.AspNetCore.Mvc;
using SupplyChain.Models.Entities;
using SupplyChain.Services.Interfaces;

namespace SupplyChain.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentTransactionsController : ControllerBase
    {
        private readonly IPaymentTransactionService _service;
        public PaymentTransactionsController(IPaymentTransactionService service) { _service = service; }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllTransactionsAsync());

        [HttpPost]
        public async Task<IActionResult> Create(PaymentTransaction transaction)
        {
            await _service.CreateTransactionAsync(transaction);
            return Ok(transaction);
        }
    }
}