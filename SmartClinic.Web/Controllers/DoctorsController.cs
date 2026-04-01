using Microsoft.AspNetCore.Mvc;
using SmartClinic.Web.Models;
using System.Text;
using System.Text.Json;

namespace SmartClinic.Web.Controllers
{
    public class DoctorsController : Controller
    {
        private readonly HttpClient _httpClient;

        public DoctorsController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("ClinicApi");
        }

        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync("api/doctors");
            if (!response.IsSuccessStatusCode)
                return View(new List<DoctorViewModel>());
            var json = await response.Content.ReadAsStringAsync();
            var doctors = JsonSerializer.Deserialize<List<DoctorViewModel>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return View(doctors);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(DoctorViewModel model)
        {
            var json = JsonSerializer.Serialize(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("api/doctors", content);
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var response = await _httpClient.GetAsync($"api/doctors/{id}");
            if (!response.IsSuccessStatusCode)
                return NotFound();
            var json = await response.Content.ReadAsStringAsync();
            var doctor = JsonSerializer.Deserialize<DoctorViewModel>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return View(doctor);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, DoctorViewModel model)
        {
            var json = JsonSerializer.Serialize(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"api/doctors/{id}", content);
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));
            return View(model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var response = await _httpClient.GetAsync($"api/doctors/{id}");
            if (!response.IsSuccessStatusCode)
                return NotFound();
            var json = await response.Content.ReadAsStringAsync();
            var doctor = JsonSerializer.Deserialize<DoctorViewModel>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return View(doctor);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _httpClient.DeleteAsync($"api/doctors/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}