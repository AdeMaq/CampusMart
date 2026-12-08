using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface INotificationService
    {

        Task<List<Notification>> GetUserNotificationsAsync(int userId);
        Task<List<Notification>> GetUnreadNotificationsAsync(int userId);
        Task<int> GetUnreadNotificationCountAsync(int userId);
        Task<Notification> CreateNotificationAsync(int userId, string message, string type);
        Task<bool> MarkAsReadAsync(int notificationId);
        Task<bool> ClearNotificationAsync(int notificationId);



        Task<Notification?> GetNotificationByIdAsync(int notificationId);
    }
}
