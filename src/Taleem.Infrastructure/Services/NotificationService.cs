using Taleem.Application.Interfaces.Services;

namespace Taleem.Infrastructure.Services;

public class NotificationService : INotificationService
{
    // In a real application, you would inject an SMS client (like TwilioHttpClient) here.
    
    public Task SendSmsAsync(string phoneNumber, string message)
    {
        // For now, we just log to the console or a debug window
        Console.WriteLine($"[SMS SENT] to {phoneNumber}: {message}");
        return Task.CompletedTask;
    }

    public Task SendAttendanceAlertAsync(string parentPhoneNumber, string studentName, bool isAbsent)
    {
        if (string.IsNullOrEmpty(parentPhoneNumber)) return Task.CompletedTask;

        var status = isAbsent ? "Absent" : "Present";
        var message = $"Taleem Info: Dear Parent, your child {studentName} is marked {status} today.";
        
        return SendSmsAsync(parentPhoneNumber, message);
    }

    public Task SendPaymentReminderAsync(string parentPhoneNumber, string studentName, decimal amount, string month)
    {
        if (string.IsNullOrEmpty(parentPhoneNumber)) return Task.CompletedTask;

        var message = $"Taleem Finance: Reminder for {studentName}'s tuition for {month}. Amount: {amount:N0}. Please ignore if already paid.";
        
        return SendSmsAsync(parentPhoneNumber, message);
    }
}
