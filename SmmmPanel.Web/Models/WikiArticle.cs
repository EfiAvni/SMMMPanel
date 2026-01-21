using System.ComponentModel.DataAnnotations;
using SmmmPanel.Web.Models.Auth;

namespace SmmmPanel.Web.Models
{
    public class WikiArticle
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Başlık")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [Display(Name = "İçerik")]
        public string Content { get; set; } = string.Empty; // HTML Content

        [Display(Name = "Kategori")]
        public string Category { get; set; } = "Genel"; // e.g., Mevzuat, İç Yönerge

        [Display(Name = "Etiketler")]
        public string? Tags { get; set; } // Comma separated tags

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        public string? CreatedById { get; set; }
        public ApplicationUser? CreatedBy { get; set; }
    }
}
