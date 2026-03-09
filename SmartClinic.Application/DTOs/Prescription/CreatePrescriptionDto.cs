namespace SmartClinic.Application.DTOs.Prescription
{
    public class CreatePrescriptionDto
    {
        public string? Medication { get; set; }
        public string? Dosage { get; set; }
        public int AppointmentId { get; set; }
    }
}