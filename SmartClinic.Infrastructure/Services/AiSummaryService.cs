using System.Text;
using System.Text.Json;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SmartClinic.Application.DTOs.AI;
using SmartClinic.Application.Interfaces;
using SmartClinic.Infrastructure.Persistence;
using Microsoft.IdentityModel.Clients.ActiveDirectory;

namespace SmartClinic.Infrastructure.Services
{
    public class AiSummaryService : IAiSummaryService
    {
        private readonly ApplicationDbContext _context;
        private readonly string _apiKey;
        private object _httpClientFactory;

        public AiSummaryService(ApplicationDbContext context,
                                IConfiguration configuration)
        {
            _context = context;

            
            _apiKey = configuration["Anthropic:ApiKey"] ?? string.Empty;
        }

        public async Task<PrescriptionSummaryDto> GeneratePrescriptionSummaryAsync(int appointmentId)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.Diagnosis)
                .Include(a => a.Prescriptions)
                .FirstOrDefaultAsync(a => a.Id == appointmentId);

            if (appointment == null)
                throw new Exception($"Appointment {appointmentId} not found.");

            var dto = new PrescriptionSummaryDto
            {
                AppointmentId = appointment.Id,
                PatientName = appointment.Patient?.FullName,
                DoctorName = appointment.Doctor?.FullName,
                AppointmentDate = appointment.AppointmentDate,
                DiagnosisDescription = appointment.Diagnosis?.Description,
                Medications = appointment.Prescriptions != null
                    ? appointment.Prescriptions
                        .Select(p => $"{p.MedicationName} - {p.Dosage} ({p.Instructions})")
                        .ToList()
                    : new List<string>()
            };

            dto.AiSummary = await CallClaudeAsync(BuildPrompt(dto));
            return dto;
        }

        private static string BuildPrompt(PrescriptionSummaryDto data)
        {
            var meds = data.Medications.Any()
                ? string.Join("\n  - ", data.Medications)
                : "لا توجد أدوية";

            return $"""
                أنت مساعد طبي ذكي. لخّص زيارة المريض التالية بشكل واضح ومختصر باللغة العربية.

                المريض     : {data.PatientName}
                الطبيب     : {data.DoctorName}
                تاريخ الزيارة : {data.AppointmentDate?.ToString("yyyy-MM-dd")}
                التشخيص    : {data.DiagnosisDescription ?? "لا يوجد"}
                الأدوية    :
                  - {meds}

                اكتب ملخصاً طبياً مختصراً (3-5 جمل) يشمل التشخيص وخطة العلاج والتعليمات المهمة.
                """;
        }

        private async Task<string> CallClaudeAsync(string prompt)
        {
         
            if (string.IsNullOrWhiteSpace(_apiKey))
                return "تعذر توليد الملخص: مفتاح API غير مُكوَّن.";

            
            using var client = new System.Net.Http.HttpClient();

            var requestBody = new
            {
                model = "claude-sonnet-4-20250514",
                max_tokens = 1000,
                messages = new[] { new { role = "user", content = prompt } }
            };

            var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

            client.DefaultRequestHeaders.Clear();
            client.DefaultRequestHeaders.Add("x-api-key", _apiKey);
            client.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");

            var response = await client.PostAsync("https://api.anthropic.com/v1/messages", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Claude API Error: {response.StatusCode} - {responseContent}");

            try
            {
                using var doc = JsonDocument.Parse(responseContent);
                var root = doc.RootElement;

                static string? TryGetTextFromContentArray(JsonElement contentArray)
                {
                    if (contentArray.ValueKind != JsonValueKind.Array) return null;
                    foreach (var item in contentArray.EnumerateArray())
                    {
                        if (item.ValueKind == JsonValueKind.String)
                            return item.GetString();
                        if (item.TryGetProperty("text", out var t) && t.ValueKind == JsonValueKind.String)
                            return t.GetString();
                        if (item.TryGetProperty("type", out var type) && type.GetString() == "output_text"
                            && item.TryGetProperty("text", out var t2) && t2.ValueKind == JsonValueKind.String)
                            return t2.GetString();
                    }
                    return null;
                }

                if (root.TryGetProperty("completion", out var completion))
                {
                    if (completion.ValueKind == JsonValueKind.String)
                        return completion.GetString()!;
                    if (completion.ValueKind == JsonValueKind.Object && completion.TryGetProperty("content", out var c))
                    {
                        var txt = TryGetTextFromContentArray(c);
                        if (!string.IsNullOrEmpty(txt)) return txt;
                    }
                }

                if (root.TryGetProperty("outputs", out var outputs) && outputs.ValueKind == JsonValueKind.Array)
                {
                    foreach (var output in outputs.EnumerateArray())
                    {
                        if (output.TryGetProperty("content", out var contentElem))
                        {
                            var txt = TryGetTextFromContentArray(contentElem);
                            if (!string.IsNullOrEmpty(txt)) return txt;
                        }
                    }
                }

                
                if (root.TryGetProperty("message", out var message) && message.ValueKind == JsonValueKind.Object)
                {
                    if (message.TryGetProperty("content", out var msgContent))
                    {
                        var txt = TryGetTextFromContentArray(msgContent);
                        if (!string.IsNullOrEmpty(txt)) return txt;
                    }
                }

                if (root.TryGetProperty("choices", out var choices) && choices.ValueKind == JsonValueKind.Array)
                {
                    foreach (var choice in choices.EnumerateArray())
                    {
                        if (choice.TryGetProperty("message", out var chMsg) && chMsg.ValueKind == JsonValueKind.Object)
                        {
                            if (chMsg.TryGetProperty("content", out var chContent))
                            {
                                var txt = TryGetTextFromContentArray(chContent);
                                if (!string.IsNullOrEmpty(txt)) return txt;
                            }
                        }

                        if (choice.TryGetProperty("text", out var chText) && chText.ValueKind == JsonValueKind.String)
                            return chText.GetString()!;
                    }
                }

                return string.IsNullOrWhiteSpace(responseContent)
                    ? "تعذر توليد الملخص."
                    : responseContent.Length > 2000 ? responseContent[..2000] + "..." : responseContent;
            }
            catch (JsonException)
            {
                return string.IsNullOrWhiteSpace(responseContent) ? "تعذر توليد الملخص." : responseContent;
            }
        }
    }
}