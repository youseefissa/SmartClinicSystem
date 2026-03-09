namespace SmartClinic.Application.DTOs.Doctor
{
    public class UpdateDoctorDto
    {
        public string? FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public int? SpecialtyId { get; set; }
    }
}