using Microsoft.EntityFrameworkCore;
using ReportingApp.Data;
using ReportingApp.Models;

namespace ReportingApp.Services;

public interface INotificationService
{
    Task CreateNotificationAsync(Report report);
    Task<int> GetUnreadCountAsync();
    Task<List<Notification>> GetAllNotificationsAsync();
    Task MarkAsReadAsync(int notificationId);
    Task MarkAllAsReadAsync();
}

public class NotificationService : INotificationService
{
    private readonly ApplicationDbContext _context;

    public NotificationService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task CreateNotificationAsync(Report report)
    {
        var notification = new Notification
        {
            ReportContent = report.Message,
            ReportingUserEmail = report.UserEmail,
            Status = NotificationStatus.Unread,
            ReportId = report.Id,
            CreatedAt = DateTime.UtcNow
        };

        _context.Notifications.Add(notification);
        await _context.SaveChangesAsync();
    }

    public async Task<int> GetUnreadCountAsync()
    {
        return await _context.Notifications
            .CountAsync(n => n.Status == NotificationStatus.Unread);
    }

    public async Task<List<Notification>> GetAllNotificationsAsync()
    {
        return await _context.Notifications
            .Include(n => n.Report)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }

    public async Task MarkAsReadAsync(int notificationId)
    {
        var notification = await _context.Notifications.FindAsync(notificationId);
        if (notification != null)
        {
            notification.Status = NotificationStatus.Read;
            await _context.SaveChangesAsync();
        }
    }

    public async Task MarkAllAsReadAsync()
    {
        var unreadNotifications = await _context.Notifications
            .Where(n => n.Status == NotificationStatus.Unread)
            .ToListAsync();

        foreach (var notification in unreadNotifications)
        {
            notification.Status = NotificationStatus.Read;
        }

        await _context.SaveChangesAsync();
    }
}
