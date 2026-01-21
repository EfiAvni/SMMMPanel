using System.ComponentModel.DataAnnotations;

namespace SmmmPanel.Web.Models
{
    public class FinancialTransaction
    {
        public int Id { get; set; }

        public int CompanyId { get; set; }
        public Company? Company { get; set; }

        [Display(Name = "Tarih")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Now;

        [Display(Name = "Açıklama")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Tutar")]
        [DataType(DataType.Currency)]
        public decimal Amount { get; set; }

        [Display(Name = "İşlem Türü")]
        public TransactionType Type { get; set; } // Gelir / Gider

        [Display(Name = "Kategori")]
        public TransactionCategory Category { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public enum TransactionType
    {
        [Display(Name = "Gelir (Tahsilat)")] Income,
        [Display(Name = "Gider (Ödeme)")] Expense
    }

    public enum TransactionCategory
    {
        [Display(Name = "Hizmet Bedeli")] ServiceFee,
        [Display(Name = "Vergi/Harç")] Tax,
        [Display(Name = "Noter Masrafı")] Notary,
        [Display(Name = "Diğer")] Other
    }
}
