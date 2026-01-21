using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmmmPanel.Web.Data;
using SmmmPanel.Web.Models.Auth;

namespace SmmmPanel.Web.Controllers
{
    [Authorize(Roles = "SMMM")] // Admin Only
    public class AuditController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AuditController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var logs = await _context.AuditLogs
                .OrderByDescending(l => l.DateTime)
                .Take(100) // Last 100 activities
                .ToListAsync();

            return View(logs);
        }
    }
}
