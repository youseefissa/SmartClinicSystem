namespace SmartClinic.Application.DTOs.AI
{
    public class RagQueryDto
    {
        public int PatientId { get; set; }
        public string? CurrentSymptoms { get; set; }
    }

    public class SimilarVisitDto
    {
        public int AppointmentId { get; set; }
        public DateTime? AppointmentDate { get; set; }
        public string? Diagnosis { get; set; }
        public List<string> Medications { get; set; } = new();
        public double SimilarityScore { get; set; }
    }

    public class RagResponseDto
    {
        public int PatientId { get; set; }
        public string? PatientName { get; set; }
        public string? CurrentSymptoms { get; set; }
        public List<SimilarVisitDto> SimilarVisits { get; set; } = new();
        public string? AiSuggestion { get; set; }
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    }
}