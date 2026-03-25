using ClinicApp.API.Models;
using ClinicApp.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController : Controller
    {
        private readonly IDoctorService _service;

        public DoctorController(IDoctorService service)
        {
            _service = service;
        }

        // GET: api/doctor
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var doctors = await _service.GetAllAsync();
            return Ok(doctors);
        }

        // POST: api/doctor
        [HttpPost]
        public async Task<IActionResult> Add(Doctor doctor)
        {
            var created = await _service.AddAsync(doctor);
            return Ok(created);
        }
    }
}
