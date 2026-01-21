using System.ComponentModel.DataAnnotations;

namespace SmmmPanel.Web.Models
{
    public class Declaration
    {
        public int Id { get; set; }

        public int CompanyId { get; set; }
        public Company? Company { get; set; }

        [Display(Name = "Beyanname Türü")]
        public DeclarationType Type { get; set; }

        [Display(Name = "Dönem")]
        [DataType(DataType.Date)]
        public DateTime Period { get; set; }

        public DeclarationStatus Status { get; set; } = DeclarationStatus.Pending;

        [Display(Name = "Ödenecek Tutar")]
        [DataType(DataType.Currency)]
        public decimal Amount { get; set; }

        // File Paths
        public string? DeclarationFilePath { get; set; } // Beyanname PDF
        public string? AccrualSlipPath { get; set; }     // Tahakkuk Fişi PDF

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public enum DeclarationType
    {
        [Display(Name = "KDV")] KDV,
        [Display(Name = "Muhtasar")] Muhtasar,
        [Display(Name = "Geçici Vergi")] Gecici,
        [Display(Name = "Gelir Vergisi")] Gelir,
        [Display(Name = "Kurumlar Vergisi")] Kurumlar,
        [Display(Name = "SGK Bildirgesi")] SGK
    }

    public enum DeclarationStatus
    {
        [Display(Name = "Bekliyor")] Pending,
        [Display(Name = "Gönderildi")] Submitted,
        [Display(Name = "Onaylandı")] Approved,
        [Display(Name = "Tahakkuk Etti")] Accrued,
        [Display(Name = "Ödendi")] Paid
    }
}
