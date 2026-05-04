using System;
using NotificationSystem.Interfaces;
using NotificationSystem.Models;

namespace NotificationSystem.Services
{
    public class SmsNotification : INotificationSender
    {
        public void Send(User user, Notification notification)
        {
            Console.WriteLine($"Sending SMS to {user.PhoneNumber}");
            Console.WriteLine($"Message: {notification.Message}");
            Console.WriteLine($"Sent at: {notification.SentDate:g}");
            Console.WriteLine("SMS sent successfully.");
        }
    }
}
