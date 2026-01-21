using System.ComponentModel.DataAnnotations;
using SmmmPanel.Web.Models.Auth;

namespace SmmmPanel.Web.Models
{
    public enum TaskStatus
    {
        [Display(Name = "Bekliyor")]
        Pending,
        [Display(Name = "Evrak Bekleniyor")]
        DocsWaiting,
        [Display(Name = "Yapılıyor")]
        InProgress,
        [Display(Name = "Kontrolde")]
        InReview,
        [Display(Name = "Onaylandı")]
        Approved
    }

    public enum TaskRiskLevel
    {
        Low,
        Medium,
        High
    }

    public class TaskItem
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }

        public TaskStatus Status { get; set; } = TaskStatus.Pending;
        public TaskRiskLevel RiskLevel { get; set; } = TaskRiskLevel.Low;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime DueDate { get; set; }

        // Relationships
        public int? CompanyId { get; set; }
        public Company? Company { get; set; }

        public string? AssignedToId { get; set; }
        public ApplicationUser? AssignedTo { get; set; }
    }
}
