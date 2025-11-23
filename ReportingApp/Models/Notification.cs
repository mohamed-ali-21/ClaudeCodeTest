using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReportingApp.Models;

public enum NotificationStatus
{
    Unread = 0,
    Read = 1
}

public class Notification
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(2000)]
    public string ReportContent { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string ReportingUserEmail { get; set; } = string.Empty;

    public NotificationStatus Status { get; set; } = NotificationStatus.Unread;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Foreign key to Report
    public int ReportId { get; set; }

    [ForeignKey("ReportId")]
    public virtual Report? Report { get; set; }
}
