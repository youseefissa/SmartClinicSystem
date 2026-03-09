using SmartClinic.Domain.Common;

namespace SmartClinic.Domain.Entities
{
    public class Prescription : BaseEntity
    {
        public string? MedicationName { get; set; } 

        public string? Dosage { get; set; }

        public string? Instructions { get; set; }           
        
        public int? AppointmentId { get; set; }

        
        public Appointment? Appointment { get; set; }
    }
}