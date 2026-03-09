namespace Taleem.Application.Interfaces.Services;

public interface INotificationService
{
    Task SendSmsAsync(string phoneNumber, string message);
    Task SendAttendanceAlertAsync(string parentPhoneNumber, string studentName, bool isAbsent);
    Task SendPaymentReminderAsync(string parentPhoneNumber, string studentName, decimal amount, string month);
}
