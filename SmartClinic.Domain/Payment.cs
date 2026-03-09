using SmartClinic.Domain.Common;

namespace SmartClinic.Domain.Entities
{
    public class Payment : BaseEntity
    {
        public decimal? Amount { get; set; }

        public DateTime? PaymentDate { get; set; } = DateTime.UtcNow;

        public string? PaymentMethod { get; set; } 
        public bool?     IsPaid { get; set; }

        
        public int? AppointmentId { get; set; }

      
        public Appointment? Appointment { get; set; }
    }
}