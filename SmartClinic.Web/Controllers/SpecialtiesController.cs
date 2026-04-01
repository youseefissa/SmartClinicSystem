using Microsoft.AspNetCore.Mvc;
using SmartClinic.Web.Models;
using System.Text;
using System.Text.Json;

namespace SmartClinic.Web.Controllers
{
    public class SpecialtiesController : Controller
    {
        private readonly HttpClient _httpClient;

        public SpecialtiesController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("ClinicApi");
        }

        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync("api/specialties");
            if (!response.IsSuccessStatusCode)
                return View(new List<SpecialtyViewModel>());
            var json = await response.Content.ReadAsStringAsync();
            var specialties = JsonSerializer.Deserialize<List<SpecialtyViewModel>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return View(specialties);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(SpecialtyViewModel model)
        {
            var json = JsonSerializer.Serialize(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("api/specialties", content);
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));
            return View(model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var response = await _httpClient.GetAsync($"api/specialties/{id}");
            if (!response.IsSuccessStatusCode)
                return NotFound();
            var json = await response.Content.ReadAsStringAsync();
            var specialty = JsonSerializer.Deserialize<SpecialtyViewModel>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return View(specialty);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _httpClient.DeleteAsync($"api/specialties/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}