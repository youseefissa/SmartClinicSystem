using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Application.DTOs.AI;
using SmartClinic.Application.Interfaces;

namespace SmartClinic.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RagController : ControllerBase
    {
        private readonly IRagService _ragService;

        public RagController(IRagService ragService)
        {
            _ragService = ragService;
        }

        [HttpPost("suggest")]
        public async Task<IActionResult> GetSuggestions([FromBody] RagQueryDto query)
        {
            try
            {
                var result = await _ragService.GetSimilarVisitSuggestionsAsync(query);
                return Ok(result);
            }
            catch (Exception ex) when (ex.Message.Contains("not found"))
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ.", detail = ex.Message });
            }
        }
    }
}