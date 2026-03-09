using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Application.Interfaces;

namespace SmartClinic.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AiSummaryController : ControllerBase
    {
        private readonly IAiSummaryService _aiService;

        public AiSummaryController(IAiSummaryService aiService)
        {
            _aiService = aiService;
        }

        [HttpGet("prescription/{appointmentId}")]
        public async Task<IActionResult> GetPrescriptionSummary(int appointmentId)
        {
            try
            {
                var summary = await _aiService.GeneratePrescriptionSummaryAsync(appointmentId);
                return Ok(summary);
            }
            catch (Exception ex) when (ex.Message.Contains("not found"))
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "خطأ أثناء توليد الملخص.", detail = ex.Message });
            }
        }
    }
}