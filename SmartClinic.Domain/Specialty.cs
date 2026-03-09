using SmartClinic.Domain.Common;

namespace SmartClinic.Domain.Entities
{
    public class Specialty : BaseEntity
    {
        public string? Name { get; set; }
        public ICollection<Doctor>? Doctors { get; set; }
    }
}

