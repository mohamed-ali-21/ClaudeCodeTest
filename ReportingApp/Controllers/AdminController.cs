using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReportingApp.Data;
using ReportingApp.Models;
using ReportingApp.Services;

namespace ReportingApp.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly INotificationService _notificationService;

    public AdminController(
        ApplicationDbContext context,
        INotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewBag.UnreadNotifications = await _notificationService.GetUnreadCountAsync();
        ViewBag.TotalReports = await _context.Reports.CountAsync();
        ViewBag.TotalUsers = await _context.Users.CountAsync();
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Reports()
    {
        ViewBag.UnreadNotifications = await _notificationService.GetUnreadCountAsync();

        var reports = await _context.Reports
            .Include(r => r.Notification)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReportWithNotificationViewModel
            {
                ReportId = r.Id,
                Message = r.Message,
                UserEmail = r.UserEmail,
                CreatedAt = r.CreatedAt,
                NotificationId = r.Notification != null ? r.Notification.Id : 0,
                NotificationStatus = r.Notification != null ? r.Notification.Status : NotificationStatus.Read
            })
            .ToListAsync();

        return View(reports);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAsRead(int notificationId)
    {
        await _notificationService.MarkAsReadAsync(notificationId);
        return RedirectToAction("Reports");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAllAsRead()
    {
        await _notificationService.MarkAllAsReadAsync();
        return RedirectToAction("Reports");
    }

    [HttpGet]
    public async Task<IActionResult> Notifications()
    {
        var notifications = await _notificationService.GetAllNotificationsAsync();
        ViewBag.UnreadNotifications = notifications.Count(n => n.Status == NotificationStatus.Unread);
        return View(notifications);
    }
}

public class ReportWithNotificationViewModel
{
    public int ReportId { get; set; }
    public string Message { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int NotificationId { get; set; }
    public NotificationStatus NotificationStatus { get; set; }
}
