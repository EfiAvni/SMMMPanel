using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SmmmPanel.Web.Models;
using TaskStatus = SmmmPanel.Web.Models.TaskStatus;
using Microsoft.EntityFrameworkCore; // Added this line

using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace SmmmPanel.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly SmmmPanel.Web.Data.ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger, SmmmPanel.Web.Data.ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index() // Changed to async Task<IActionResult>
    {
        // Dashboard Stats
        ViewBag.TotalCompanies = await _context.Companies.CountAsync();
        ViewBag.PendingDeclarations = await _context.CompanyAlerts.CountAsync(a => !a.IsResolved && a.Type == AlertType.Danger);
        
        // Critical Tasks (Due date within 2 days AND Status is Pending or InProgress)
        var criticalDate = DateTime.Now.AddDays(2);
        var criticalTasks = await _context.Tasks
            .Include(t => t.Company)
            .Where(t => (t.Status == TaskStatus.Pending || t.Status == TaskStatus.InProgress) && t.DueDate <= criticalDate)
            .OrderBy(t => t.DueDate)
            .ToListAsync();

        ViewBag.CriticalTasks = criticalTasks;

        // Chart Data (This Month)
        var startOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        
            // Widget: En çok sorun çıkaran 3 firma
            ViewBag.ProblematicCompanies = await _context.Companies
                .OrderByDescending(c => c.RiskLevel)
                .ThenByDescending(c => c.Alerts.Count(a => !a.IsResolved))
                .Take(3)
                .ToListAsync();

            // Widget: Ayın Personeli (En çok görev tamamlayan)
            var topEmployeeId = await _context.Tasks
                .Where(t => t.Status == TaskStatus.Approved && t.DueDate >= startOfMonth)
                .GroupBy(t => t.AssignedToId)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefaultAsync();

            ViewBag.TopEmployee = topEmployeeId != null 
                ? await _context.Users.FindAsync(topEmployeeId) 
                : null;
            
            if(ViewBag.TopEmployee != null)
            {
                 ViewBag.TopEmployeeCount = await _context.Tasks.CountAsync(t => t.AssignedToId == topEmployeeId && t.Status == TaskStatus.Approved && t.DueDate >= startOfMonth);
            }

            // Monthly Progress (Chart)
            var tasksThisMonth = await _context.Tasks.Where(t => t.DueDate >= startOfMonth).ToListAsync(); // Changed to async

        ViewBag.CompletedTasks = tasksThisMonth.Count(t => t.Status == TaskStatus.Approved);
        ViewBag.PendingTasks = tasksThisMonth.Count(t => t.Status != TaskStatus.Approved);

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<IActionResult> Error()
    {
        var exceptionHandlerPathFeature = HttpContext.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
        
        if (exceptionHandlerPathFeature != null)
        {
            var errorLog = new ErrorLog
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
                RequestPath = exceptionHandlerPathFeature.Path,
                ErrorMessage = exceptionHandlerPathFeature.Error.Message,
                StackTrace = exceptionHandlerPathFeature.Error.ToString(), // Full exception details
                Timestamp = DateTime.Now,
                UserId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier),
                UserEmail = User.Identity?.Name
            };

            _context.ErrorLogs.Add(errorLog);
            await _context.SaveChangesAsync();
        }

        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
