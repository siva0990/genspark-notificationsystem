using System;
using NotificationSystem.Interfaces;
using NotificationSystem.Models;

namespace NotificationSystem.Services
{
    public class EmailNotification : INotificationSender
    {
        public void Send(User user, Notification notification)
        {
            Console.WriteLine($"Sending Email to {user.Email}");
            Console.WriteLine($"Message: {notification.Message}");
            Console.WriteLine($"Sent at: {notification.SentDate:g}");
            Console.WriteLine("Email sent successfully.");
        }
    }
}
