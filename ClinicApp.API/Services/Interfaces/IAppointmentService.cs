using ClinicApp.API.Models;

namespace ClinicApp.API.Services.Interfaces
{
    public interface IAppointmentService
    {
        Task<List<Appointment>> GetAllAsync();
        Task<Appointment> BookAsync(Appointment appointment);
    }
}
