using SmartClinic.Domain.Common;

namespace SmartClinic.Domain.Entities
{
    public class Patient : BaseEntity
    {
        public string? FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public ICollection<Appointment>? Appointments { get; set; }

    }

    }
