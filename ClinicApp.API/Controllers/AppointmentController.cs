using ClinicApp.API.Models;
using ClinicApp.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentController(IAppointmentService service) : Controller
    {
        private readonly IAppointmentService _service = service;

        // GET: api/appointment
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var appointments = await _service.GetAllAsync();
            return Ok(appointments);
        }

        // POST: api/appointment
        [HttpPost]
        public async Task<IActionResult> Book(Appointment appointment)
        {
            var result = await _service.BookAsync(appointment);
            return Ok(result);
        }
    }
}
