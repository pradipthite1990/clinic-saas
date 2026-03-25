using ClinicApp.API.Data;
using ClinicApp.API.Models;
using ClinicApp.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicApp.API.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly ClinicDbContext _context;

        public AppointmentService(ClinicDbContext context)
        {
            _context = context;
        }

        public async Task<List<Appointment>> GetAllAsync()
        {
            return await _context.Appointments.ToListAsync();
        }

        public async Task<Appointment> BookAsync(Appointment appointment)
        {
            // 1. Validate Patient exists
            var patientExists = await _context.Patients
                .AnyAsync(p => p.Id == appointment.PatientId);

            if (!patientExists)
                throw new Exception("Patient not found");

            // 2. Validate Doctor exists
            var doctorExists = await _context.Doctors
                .AnyAsync(d => d.Id == appointment.DoctorId);

            if (!doctorExists)
                throw new Exception("Doctor not found");

            // 3. Validate future date
            if (appointment.AppointmentDate <= DateTime.UtcNow)
                throw new Exception("Appointment must be in the future");

            // 4. Prevent double booking
            var isBooked = await _context.Appointments.AnyAsync(a =>
                a.DoctorId == appointment.DoctorId &&
                a.AppointmentDate == appointment.AppointmentDate);

            if (isBooked)
                throw new Exception("Doctor already has an appointment at this time");

            // 5. Save appointment
            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return appointment;
        }
    }
}
