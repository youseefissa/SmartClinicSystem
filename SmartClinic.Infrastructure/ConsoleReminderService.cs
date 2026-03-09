using Microsoft.Extensions.Logging;
using SmartClinic.Application.Interfaces;

namespace SmartClinic.Infrastructure.Services
{
    public class ConsoleReminderService : IReminderNotificationService
    {
        private readonly ILogger<ConsoleReminderService> _logger;

        public ConsoleReminderService(ILogger<ConsoleReminderService> logger)
        {
            _logger = logger;
        }

        public Task SendReminderAsync(string patientName, string doctorName,
                                      DateTime appointmentDate, string? patientPhone)
        {
            var message = $"""
                عزيزي {patientName}،
                تذكير: لديك موعد طبي غداً
                📅 التاريخ: {appointmentDate:yyyy-MM-dd}
                ⏰ الوقت: {appointmentDate:hh:mm tt}
                👨‍⚕️ الطبيب: د. {doctorName}
                يرجى الحضور قبل الموعد بـ 15 دقيقة.
                """;

            _logger.LogInformation(
                "📱 REMINDER | Patient: {Patient} | Phone: {Phone} | Message: {Msg}",
                patientName, patientPhone ?? "N/A", message);

            return Task.CompletedTask;
        }
    }
}