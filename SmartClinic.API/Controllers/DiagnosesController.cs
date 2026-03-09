using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Application.DTOs.Diagnosis;
using SmartClinic.Application.Interfaces;




namespace SmartClinic.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DiagnosesController : ControllerBase
    {
        private readonly IDiagnosisService _service;

        public DiagnosesController(IDiagnosisService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var diagnoses = await _service.GetAllDiagnosesAsync();
            return Ok(diagnoses);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var diagnosis = await _service.GetDiagnosisByIdAsync(id);
            if (diagnosis == null) return NotFound();
            return Ok(diagnosis);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateDiagnosisDto dto)
        {
            var created = await _service.CreateDiagnosisAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateDiagnosisDto dto)
        {
            await _service.UpdateDiagnosisAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteDiagnosisAsync(id);
            return NoContent();
        }
    }
}