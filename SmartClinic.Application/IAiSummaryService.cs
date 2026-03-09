using SmartClinic.Application.DTOs.AI;

namespace SmartClinic.Application.Interfaces
{
    public interface IAiSummaryService
    {
        Task<PrescriptionSummaryDto> GeneratePrescriptionSummaryAsync(int appointmentId);
    }
}