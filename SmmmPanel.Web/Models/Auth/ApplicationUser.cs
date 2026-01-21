using Microsoft.AspNetCore.Identity;

namespace SmmmPanel.Web.Models.Auth
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public string? ProfileImageUrl { get; set; }
        public string Title { get; set; } = "SMMM"; // e.g., "SMMM", "Stajyer"
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public static class UserRoles
    {
        public const string Admin = "SMMM";
        public const string Senior = "Senior";
        public const string Junior = "Junior";
        public const string Intern = "Intern";
    }
}
