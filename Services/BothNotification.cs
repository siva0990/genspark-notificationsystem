using NotificationSystem.Interfaces;
using NotificationSystem.Models;

namespace NotificationSystem.Services
{
    public class BothNotification : INotificationSender
    {
        public void Send(User user, Notification notification)
        {
            new EmailNotification().Send(user, notification);
            new SmsNotification().Send(user, notification);
        }
    }
}
