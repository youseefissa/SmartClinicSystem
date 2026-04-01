namespace SmartClinic.Web.Models
{
    public class DoctorViewModel
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public int SpecialtyId { get; set; }
    }
}