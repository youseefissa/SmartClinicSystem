using Microsoft.AspNetCore.Mvc;
using SmartClinic.Web.Models.AI;
using System.Text;
using System.Text.Json;

namespace SmartClinic.Web.Controllers
{
    public class RagController : Controller
    {
        private readonly HttpClient _httpClient;

        public RagController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("ClinicApi");
        }

        [HttpGet]
        public IActionResult Suggest(int patientId)
        {
            return View(new RagResponseViewModel { PatientId = patientId });
        }

        [HttpPost]
        public async Task<IActionResult> Suggest(RagQueryViewModel query)
        {
            var json = JsonSerializer.Serialize(query);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("api/rag/suggest", content);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "تعذر الحصول على الاقتراحات.";
                return View(new RagResponseViewModel { PatientId = query.PatientId });
            }

            var responseJson = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<RagResponseViewModel>(responseJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(result);
        }
    }
}