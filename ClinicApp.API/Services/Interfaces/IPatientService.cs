using ClinicApp.API.Models;

namespace ClinicApp.API.Services.Interfaces
{
    public interface IPatientService
    {
        Task<List<Patient>> GetAllAsync();
        Task<Patient?> GetByIdAsync(int id);
        Task<Patient> AddAsync(Patient patient);
        Task<bool> DeleteAsync(int id);
    }
}
