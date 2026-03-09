namespace SmartClinic.Application.DTOs.Prescription
{
    public class PrescriptionDto
    {
        public int Id { get; set; }
        public string? Medication { get; set; }
        public string? Dosage { get; set; }
        public int AppointmentId { get; set; }
    }
}