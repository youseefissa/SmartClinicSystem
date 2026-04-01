namespace SmartClinic.Web.Models.AI
{
    public class RagQueryViewModel
    {
        public int PatientId { get; set; }
        public string? CurrentSymptoms { get; set; }
    }

    public class SimilarVisitViewModel
    {
        public int AppointmentId { get; set; }
        public DateTime? AppointmentDate { get; set; }
        public string? Diagnosis { get; set; }
        public List<string> Medications { get; set; } = new();
        public double SimilarityScore { get; set; }
    }

    public class RagResponseViewModel
    {
        public int PatientId { get; set; }
        public string? PatientName { get; set; }
        public string? CurrentSymptoms { get; set; }
        public List<SimilarVisitViewModel> SimilarVisits { get; set; } = new();
        public string? AiSuggestion { get; set; }
        public DateTime GeneratedAt { get; set; }
    }
}