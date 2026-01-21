using System.ComponentModel.DataAnnotations;

namespace SmmmPanel.Web.Models
{
    public enum RiskLevel
    {
        Low,
        Medium,
        High,
        Critical
    }

    public class Company
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Firma Ünvanı")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Vergi No")]
        public string? TaxNumber { get; set; }

        [Display(Name = "Vergi Dairesi")]
        public string? TaxOffice { get; set; }

        [Display(Name = "Risk Seviyesi")]
        public RiskLevel RiskLevel { get; set; } = RiskLevel.Low;

        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }

        public List<CompanyAlert> Alerts { get; set; } = new();
        public List<Document> Documents { get; set; } = new();
        public List<TaskItem> Tasks { get; set; } = new();
    }
}
