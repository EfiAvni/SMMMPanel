using System.ComponentModel.DataAnnotations;

namespace SmmmPanel.Web.Models
{
    public class ErrorLog
    {
        public int Id { get; set; }
        
        public string? RequestId { get; set; }
        public string? RequestPath { get; set; }
        
        public string? ErrorMessage { get; set; }
        public string? StackTrace { get; set; }
        
        public DateTime Timestamp { get; set; } = DateTime.Now;
        
        public string? UserId { get; set; }
        public string? UserEmail { get; set; }
    }
}
