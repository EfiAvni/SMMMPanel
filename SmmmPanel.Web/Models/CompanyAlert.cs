using System.ComponentModel.DataAnnotations;

namespace SmmmPanel.Web.Models
{
    public enum AlertType
    {
        Info,
        Warning,
        Danger
    }

    public class CompanyAlert
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public Company? Company { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;
        public string? Message { get; set; }

        public AlertType Type { get; set; } = AlertType.Warning;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsResolved { get; set; } = false;
    }
}
