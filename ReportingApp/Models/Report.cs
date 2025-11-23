using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReportingApp.Models;

public class Report
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(2000)]
    public string Message { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Foreign key to ApplicationUser
    [Required]
    public string UserId { get; set; } = string.Empty;

    [ForeignKey("UserId")]
    public virtual ApplicationUser? User { get; set; }

    // User email stored for quick access
    [Required]
    [EmailAddress]
    public string UserEmail { get; set; } = string.Empty;

    // Navigation property
    public virtual Notification? Notification { get; set; }
}
