using SmartClinic.Domain.Common;

namespace SmartClinic.Domain.Entities
{
    public class Diagnosis : BaseEntity
    {
        public string? Description { get; set; }

        public string? Notes { get; set; }

        
        public int?  AppointmentId { get; set; }

        public Appointment? Appointment { get; set; }
    }
}