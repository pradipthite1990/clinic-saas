using ClinicApp.API.Models;

namespace ClinicApp.API.Services.Interfaces
{
    public interface IDoctorService
    {
        Task<List<Doctor>> GetAllAsync();
        Task<Doctor> AddAsync(Doctor doctor);
    }
}
