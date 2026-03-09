using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SmartClinic.Application.Interfaces;
using SmartClinic.Infrastructure.Persistence;

namespace SmartClinic.Infrastructure.BackgroundServices
{
    public class AppointmentReminderAgent : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<AppointmentReminderAgent> _logger;
        private readonly TimeSpan _runTime = new TimeSpan(20, 0, 0);

        public AppointmentReminderAgent(IServiceScopeFactory scopeFactory,
                                        ILogger<AppointmentReminderAgent> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("🤖 Appointment Reminder Agent started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                var delay = CalculateDelayUntilNextRun();
                _logger.LogInformation("⏰ Next reminder run in: {Delay}", delay);

                await Task.Delay(delay, stoppingToken);

                if (!stoppingToken.IsCancellationRequested)
                    await RunReminderJobAsync();
            }
        }

        private async Task RunReminderJobAsync()
        {
            _logger.LogInformation("🔔 Running reminder job...");

            try
            {
                using var scope = _scopeFactory.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var reminderService = scope.ServiceProvider.GetRequiredService<IReminderNotificationService>();

                var tomorrow = DateTime.Today.AddDays(1);

                var appointments = await context.Appointments
                    .Where(a => a.AppointmentDate.HasValue
                             && a.AppointmentDate.Value.Date == tomorrow.Date
                             && a.Status != "Cancelled")
                    .Include(a => a.Patient)
                    .Include(a => a.Doctor)
                    .ToListAsync();

                _logger.LogInformation("📅 Found {Count} appointments for tomorrow.", appointments.Count);

                foreach (var appointment in appointments)
                {
                    await reminderService.SendReminderAsync(
                        patientName: appointment.Patient?.FullName ?? "المريض",
                        doctorName: appointment.Doctor?.FullName ?? "الطبيب",
                        appointmentDate: appointment.AppointmentDate!.Value,
                        patientPhone: appointment.Patient?.PhoneNumber
                    );
                }

                _logger.LogInformation("✅ Reminder job done. Sent {Count} reminders.", appointments.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error in reminder job.");
            }
        }

        private TimeSpan CalculateDelayUntilNextRun()
        {
            var now = DateTime.Now;
            var nextRun = DateTime.Today.Add(_runTime);

            if (now > nextRun)
                nextRun = nextRun.AddDays(1);

            return nextRun - now;
        }
    }
}