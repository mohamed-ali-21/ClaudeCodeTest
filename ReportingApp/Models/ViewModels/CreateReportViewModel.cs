using System.ComponentModel.DataAnnotations;

namespace ReportingApp.Models.ViewModels;

public class CreateReportViewModel
{
    [Required(ErrorMessage = "Report message is required")]
    [StringLength(2000, ErrorMessage = "Report message cannot exceed 2000 characters")]
    [Display(Name = "Report Message")]
    public string Message { get; set; } = string.Empty;
}
