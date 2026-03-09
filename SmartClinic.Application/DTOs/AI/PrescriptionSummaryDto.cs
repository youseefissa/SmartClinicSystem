namespace SmartClinic.Application.DTOs.AI
{
  
    public class PrescriptionSummaryDto
    {
        public int AppointmentId { get; set; }
        public string? PatientName { get; set; }
        public string? DoctorName { get; set; }
        public DateTime? AppointmentDate { get; set; }
        public string? DiagnosisDescription { get; set; }
        public List<string> Medications { get; set; } = new();
        public string? AiSummary { get; set; }     
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    }
}