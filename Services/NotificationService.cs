using Notification_System_CRUD.Models;
using Notification_System_CRUD.Interfaces;

namespace Notification_System_CRUD.Services;

public class NotificationService
{
    public void SendNotification(INotification notification, User user)
    {
        notification.Send(user);
    }
}