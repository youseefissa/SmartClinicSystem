using Microsoft.AspNetCore.Mvc;
using SmartClinic.Web.Models.AI;
using System.Text.Json;

namespace SmartClinic.Web.Controllers
{
    public class AiSummaryController : Controller
    {
        private readonly HttpClient _httpClient;

        public AiSummaryController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("ClinicApi");
        }

        [HttpGet]
        public async Task<IActionResult> Prescription(int appointmentId)
        {
            var response = await _httpClient.GetAsync($"api/aisummary/prescription/{appointmentId}");

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "تعذر توليد الملخص.";
                return View(new PrescriptionSummaryViewModel { AppointmentId = appointmentId });
            }

            var json = await response.Content.ReadAsStringAsync();
            var summary = JsonSerializer.Deserialize<PrescriptionSummaryViewModel>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(summary);
        }
    }
}