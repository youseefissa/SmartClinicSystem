using SmartClinic.Application.DTOs.AI;

namespace SmartClinic.Application.Interfaces
{
    public interface IRagService
    {
        Task<RagResponseDto> GetSimilarVisitSuggestionsAsync(RagQueryDto query);
    }
}