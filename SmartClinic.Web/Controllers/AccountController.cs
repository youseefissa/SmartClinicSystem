
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Web.Models;
using System.Text;
using System.Text.Json;

namespace SmartClinic.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AccountController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClientFactory.CreateClient("ClinicApi");
            _httpContextAccessor = httpContextAccessor;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            var json = JsonSerializer.Serialize(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("api/auth/login", content);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "بيانات غلط";
                return View(model);
            }

            var responseJson = await response.Content.ReadAsStringAsync();
            var authResponse = JsonSerializer.Deserialize<AuthResponseViewModel>(responseJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            _httpContextAccessor.HttpContext!.Session.SetString("Token", authResponse!.Token!);
            _httpContextAccessor.HttpContext!.Session.SetString("FullName", authResponse!.FullName!);

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            var json = JsonSerializer.Serialize(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("api/auth/register", content);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "حصل خطأ في التسجيل";
                return View(model);
            }

            return RedirectToAction(nameof(Login));
        }

        public IActionResult Logout()
        {
            _httpContextAccessor.HttpContext!.Session.Clear();
            return RedirectToAction(nameof(Login));
        }
    }
}