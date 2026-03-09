namespace SmartClinic.Application.DTOs.Diagnosis
{
    public class CreateDiagnosisDto
    {
        public string? Description { get; set; }
        public int AppointmentId { get; set; }
    }
}