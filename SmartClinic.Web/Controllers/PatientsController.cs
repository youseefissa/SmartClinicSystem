using Microsoft.AspNetCore.Mvc;
using SmartClinic.Web.Models;
using System.Text;
using System.Text.Json;

namespace SmartClinic.Web.Controllers
{
    public class PatientsController : Controller
    {
        private readonly HttpClient _httpClient;

        public PatientsController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("ClinicApi");
        }

        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync("api/patients");
            if (!response.IsSuccessStatusCode)
                return View(new List<PatientViewModel>());
            var json = await response.Content.ReadAsStringAsync();
            var patients = JsonSerializer.Deserialize<List<PatientViewModel>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return View(patients);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(PatientViewModel model)
        {
            var json = JsonSerializer.Serialize(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("api/patients", content);
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var response = await _httpClient.GetAsync($"api/patients/{id}");
            if (!response.IsSuccessStatusCode)
                return NotFound();
            var json = await response.Content.ReadAsStringAsync();
            var patient = JsonSerializer.Deserialize<PatientViewModel>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return View(patient);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, PatientViewModel model)
        {
            var json = JsonSerializer.Serialize(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"api/patients/{id}", content);
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));
            return View(model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var response = await _httpClient.GetAsync($"api/patients/{id}");
            if (!response.IsSuccessStatusCode)
                return NotFound();
            var json = await response.Content.ReadAsStringAsync();
            var patient = JsonSerializer.Deserialize<PatientViewModel>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return View(patient);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _httpClient.DeleteAsync($"api/patients/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}