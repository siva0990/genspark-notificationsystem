using NotificationSystem.Interfaces;
using NotificationSystem.Models;

namespace NotificationSystem.Services
{
    public class NotificationService(INotificationSender notificationSender)
    {
        public void NotifyUser(User user, Notification notification)
        {
            notificationSender.Send(user, notification);
        }
    }
}
