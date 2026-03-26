using ClinicApp.API.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BillingController(IBillingService service) : Controller
    {
        private readonly IBillingService _service = service;

        // GET: api/billing
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var invoices = await _service.GetAllAsync();
            return Ok(invoices);
        }

        // POST: api/billing/generate
        [HttpPost("generate")]
        public async Task<IActionResult> Generate(int appointmentId, decimal amount)
        {
            var invoice = await _service.GenerateAsync(appointmentId, amount);
            return Ok(invoice);
        }
    }
}
