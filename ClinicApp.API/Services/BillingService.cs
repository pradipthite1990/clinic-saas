using ClinicApp.API.Data;
using ClinicApp.API.Models;
using ClinicApp.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicApp.API.Services
{
    public class BillingService : IBillingService
    {
        private readonly ClinicDbContext _context;

        public BillingService(ClinicDbContext context)
        {
            _context = context;
        }

        public async Task<List<Invoice>> GetAllAsync()
        {
            return await _context.Invoices.ToListAsync();
        }

        public async Task<Invoice> GenerateAsync(int appointmentId, decimal amount)
        {
            // 1. Validate appointment exists
            var appointmentExists = await _context.Appointments
                .AnyAsync(a => a.Id == appointmentId);

            if (!appointmentExists)
                throw new Exception("Appointment not found");

            // 2. Prevent duplicate invoice
            var alreadyExists = await _context.Invoices
                .AnyAsync(i => i.AppointmentId == appointmentId);

            if (alreadyExists)
                throw new Exception("Invoice already exists for this appointment");

            // 3. Create invoice
            var invoice = new Invoice
            {
                AppointmentId = appointmentId,
                Amount = amount,
                CreatedAt = DateTime.UtcNow
            };

            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();

            return invoice;
        }
    }
}
