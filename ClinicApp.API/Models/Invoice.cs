namespace ClinicApp.API.Models
{
    public class Invoice
    {
        public int Id { get; set; }

        public int? AppointmentId { get; set; }

        public decimal? Amount { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
