namespace SmartClinic.Application.DTOs.Diagnosis
{
    public class DiagnosisDto
    {
        public int Id { get; set; }
        public string? Description { get; set; }
        public int AppointmentId { get; set; }
    }
}