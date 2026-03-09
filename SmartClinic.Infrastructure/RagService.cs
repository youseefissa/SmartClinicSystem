using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Clients.ActiveDirectory;
using SmartClinic.Application.DTOs.AI;
using SmartClinic.Application.Interfaces;
using SmartClinic.Infrastructure.Persistence;
using System.Text;
using System.Text.Json;

namespace SmartClinic.Infrastructure.Services
{
    public class RagService : IRagService
    {
        private readonly ApplicationDbContext _context;
        private readonly string _apiKey;

        public RagService(ApplicationDbContext context,
                          IConfiguration configuration)
        {
            _context = context;
            _apiKey = configuration["Anthropic:ApiKey"]
                      ?? throw new InvalidOperationException("Anthropic API Key missing.");
        }

        public async Task<RagResponseDto> GetSimilarVisitSuggestionsAsync(RagQueryDto query)
        {
            var patient = await _context.Patients.FindAsync(query.PatientId);
            if (patient == null)
                throw new Exception($"Patient {query.PatientId} not found.");

            var pastVisits = await _context.Appointments
                .Where(a => a.PatientId == query.PatientId)
                .Include(a => a.Diagnosis)
                .Include(a => a.Prescriptions)
                .OrderByDescending(a => a.AppointmentDate)
                .Take(20)
                .ToListAsync();

            if (!pastVisits.Any())
            {
                return new RagResponseDto
                {
                    PatientId = query.PatientId,
                    PatientName = patient.FullName,
                    CurrentSymptoms = query.CurrentSymptoms,
                    AiSuggestion = "لا توجد زيارات سابقة لهذا المريض."
                };
            }

            var symptoms = query.CurrentSymptoms?.ToLower() ?? "";
            var similarVisits = pastVisits
                .Select(v => new
                {
                    Visit = v,
                    Score = CalculateSimilarity(
                        symptoms,
                        v.Diagnosis?.Description?.ToLower() ?? "",
                        v.Diagnosis?.Notes?.ToLower() ?? "")
                })
                .OrderByDescending(x => x.Score)
                .Take(3)
                .Select(x => new SimilarVisitDto
                {
                    AppointmentId = x.Visit.Id,
                    AppointmentDate = x.Visit.AppointmentDate,
                    Diagnosis = x.Visit.Diagnosis?.Description,
                    SimilarityScore = x.Score,
                    Medications = x.Visit.Prescriptions?
                        .Select(p => $"{p.MedicationName} - {p.Dosage}")
                        .ToList() ?? new()
                })
                .ToList();

            var history = pastVisits
                .Select(v => (dynamic)new
                {
                    Date = v.AppointmentDate?.ToString("yyyy-MM-dd"),
                    Diagnosis = v.Diagnosis?.Description,
                    Notes = v.Diagnosis?.Notes,
                    Meds = v.Prescriptions?.Select(p => p.MedicationName).ToList()
                })
                .ToList();

            var prompt = BuildPrompt(patient.FullName, query.CurrentSymptoms, history);


            var aiSuggestion = await CallClaudeAsync(prompt);

            return new RagResponseDto
            {
                PatientId = query.PatientId,
                PatientName = patient.FullName,
                CurrentSymptoms = query.CurrentSymptoms,
                SimilarVisits = similarVisits,
                AiSuggestion = aiSuggestion
            };
        }


        private static double CalculateSimilarity(string symptoms, string diagnosis, string notes)
        {
            if (string.IsNullOrWhiteSpace(symptoms)) return 0;

            var symptomWords = symptoms.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToHashSet();
            var diagnosisWords = (diagnosis + " " + notes)
                .Split(' ', StringSplitOptions.RemoveEmptyEntries).ToHashSet();

            if (!diagnosisWords.Any()) return 0;

            var intersection = symptomWords.Intersect(diagnosisWords).Count();
            var union = symptomWords.Union(diagnosisWords).Count();

            return union == 0 ? 0 : Math.Round((double)intersection / union * 100, 1);
        }

        private static string BuildPrompt(string? patientName, string? currentSymptoms, List<dynamic> history)
        {
            var historyText = string.Join("\n", history.Select((h, i) =>
                $"  زيارة {i + 1}: تاريخ={h.Date}, تشخيص={h.Diagnosis}, ملاحظات={h.Notes}"));

            return $"""
                أنت مساعد طبي ذكي. بناءً على التاريخ الطبي للمريض، قدّم اقتراحات للطبيب.

                المريض: {patientName}
                الأعراض الحالية: {currentSymptoms}

                التاريخ الطبي:
                {historyText}

                بناءً على ما سبق:
                1. هل هناك نمط متكرر في الأعراض؟
                2. ما التشخيصات السابقة المشابهة؟
                3. ما الأدوية التي أفادت المريض سابقاً؟
                4. هل هناك تنبيهات يجب أن ينتبه لها الطبيب؟

                قدّم اقتراحاً مختصراً للطبيب (4-6 جمل) باللغة العربية:
                """;
        }

        private async Task<string> CallClaudeAsync(string prompt)
        {
            if (string.IsNullOrWhiteSpace(_apiKey))
                return "تعذر توليد الاقتراح: مفتاح API غير مُكوَّن.";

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
                    ? "تعذر توليد الاقتراح."
                    : responseContent.Length > 2000 ? responseContent[..2000] + "..." : responseContent;
            }
            catch (JsonException)
            {
                return string.IsNullOrWhiteSpace(responseContent) ? "تعذر توليد الاقتراح." : responseContent;
            }
        }
    }
}