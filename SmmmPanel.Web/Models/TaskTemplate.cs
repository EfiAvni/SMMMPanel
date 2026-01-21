using System.ComponentModel.DataAnnotations;

namespace SmmmPanel.Web.Models
{
    public class TaskTemplate
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        
        // e.g., Every month on the 1st
        public int RecurrenceDay { get; set; } = 1;
        public bool IsActive { get; set; } = true;

        public TaskStatus DefaultStatus { get; set; } = TaskStatus.Pending;
        public TaskRiskLevel DefaultRiskLevel { get; set; } = TaskRiskLevel.Low;
    }
}
