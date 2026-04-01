using Microsoft.AspNetCore.Mvc;
using SmartClinic.Web.Models;
using System.Text;
using System.Text.Json;

namespace SmartClinic.Web.Controllers
{
    public class AppointmentsController : Controller
    {
        private readonly HttpClient _httpClient;

        public AppointmentsController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("ClinicApi");
        }

        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync("api/appointments");
            if (!response.IsSuccessStatusCode)
                return View(new List<AppointmentViewModel>());
            var json = await response.Content.ReadAsStringAsync();
            var appointments = JsonSerializer.Deserialize<List<AppointmentViewModel>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return View(appointments);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(AppointmentViewModel model)
        {
            var json = JsonSerializer.Serialize(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("api/appointments", content);
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var response = await _httpClient.GetAsync($"api/appointments/{id}");
            if (!response.IsSuccessStatusCode)
                return NotFound();
            var json = await response.Content.ReadAsStringAsync();
            var appointment = JsonSerializer.Deserialize<AppointmentViewModel>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return View(appointment);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, AppointmentViewModel model)
        {
            var json = JsonSerializer.Serialize(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"api/appointments/{id}", content);
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));
            return View(model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var response = await _httpClient.GetAsync($"api/appointments/{id}");
            if (!response.IsSuccessStatusCode)
                return NotFound();
            var json = await response.Content.ReadAsStringAsync();
            var appointment = JsonSerializer.Deserialize<AppointmentViewModel>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return View(appointment);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _httpClient.DeleteAsync($"api/appointments/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}