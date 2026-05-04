using NotificationSystem.Models;

namespace NotificationSystem.Interfaces
{
    public interface INotificationSender
    {
        void Send(User user, Notification notification);
    }
}
