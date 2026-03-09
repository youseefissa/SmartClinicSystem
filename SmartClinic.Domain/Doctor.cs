using SmartClinic.Domain.Common;

namespace SmartClinic.Domain.Entities
{
    public class Doctor : BaseEntity
    {
        public string? FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public int SpecialtyId { get; set; }
        public Specialty? Specialty { get; set; }
        public ICollection<Appointment>? Appointments { get; set; }
    }
}