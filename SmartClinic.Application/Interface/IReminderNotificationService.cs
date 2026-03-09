namespace SmartClinic.Application.Interfaces
{
    public interface IReminderNotificationService
    {
        Task SendReminderAsync(string patientName, string doctorName,
                               DateTime appointmentDate, string? patientPhone);
    }
}