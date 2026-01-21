using System.ComponentModel.DataAnnotations;

namespace SmmmPanel.Web.Models
{
    public class AuditLog
    {
        public int Id { get; set; }
        
        public string? UserId { get; set; }
        public string? UserEmail { get; set; }
        
        public string Type { get; set; } = string.Empty; // Create, Update, Delete
        public string TableName { get; set; } = string.Empty;
        
        public DateTime DateTime { get; set; }
        public string? OldValues { get; set; } // JSON
        public string? NewValues { get; set; } // JSON
        public string? AffectedColumns { get; set; } // JSON
        public string? PrimaryKey { get; set; } // JSON
    }
}
