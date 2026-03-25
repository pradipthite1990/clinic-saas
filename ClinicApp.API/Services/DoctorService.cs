using ClinicApp.API.Data;
using ClinicApp.API.Models;
using ClinicApp.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicApp.API.Services
{
    public class DoctorService(ClinicDbContext context) : IDoctorService
    {
        private readonly ClinicDbContext _context = context;

        public async Task<List<Doctor>> GetAllAsync()
        {
            return await _context.Doctors.ToListAsync();
        }

        public async Task<Doctor> AddAsync(Doctor doctor)
        {
            // Basic validation (you can expand later)
            if (string.IsNullOrWhiteSpace(doctor.Name))
                throw new Exception("Doctor name is required");

            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();

            return doctor;
        }
    }
}
