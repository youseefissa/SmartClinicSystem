    
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Application;
using SmartClinic.Application.DTOs.Specialty;
using SmartClinic.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
namespace SmartClinic.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class SpecialtiesController : ControllerBase
    {
        private readonly ISpecialtyService _service;

        public SpecialtiesController(ISpecialtyService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var specialties = await _service.GetAllSpecialtiesAsync();
            return Ok(specialties);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSpecialtyDto dto)
        {
            var created = await _service.CreateSpecialtyAsync(dto);
            return Ok(created);
        }
    }
}