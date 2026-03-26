using ClinicApp.API.Models;

namespace ClinicApp.API.Services.Interfaces
{
    public interface IBillingService
    {
        Task<List<Invoice>> GetAllAsync();

        Task<Invoice> GenerateAsync(int appointmentId, decimal amount);
    }
}
