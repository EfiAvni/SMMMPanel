using System.ComponentModel.DataAnnotations;
using SmmmPanel.Web.Models.Auth;

namespace SmmmPanel.Web.Models
{
    public class Document
    {
        public int Id { get; set; }
        
        [Required]
        public string FileName { get; set; } = string.Empty; // e.g. "Mizan" (without extension or version)
        
        public string StoredFileName { get; set; } = string.Empty; // e.g. "guid-mizan-v1.pdf"
        public string ContentType { get; set; } = string.Empty;
        
        public int Version { get; set; } = 1;

        public bool IsReviewed { get; set; } = false;
        public DateTime? ReviewedAt { get; set; }
        public string? ReviewedById { get; set; } // Reviewer (Senior+)

        public DateTime UploadedAt { get; set; } = DateTime.Now;
        
        public string? UploadedById { get; set; }
        public ApplicationUser? UploadedBy { get; set; }

        public int CompanyId { get; set; }
        public Company? Company { get; set; }
        
        // Helper to display full name with version
        public string DisplayName => Version > 1 ? $"{FileName} (v{Version})" : FileName;
    }
}
