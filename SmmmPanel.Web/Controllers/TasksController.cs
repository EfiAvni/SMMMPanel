using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmmmPanel.Web.Data;
using SmmmPanel.Web.Models;
using TaskStatus = SmmmPanel.Web.Models.TaskStatus;

using Microsoft.AspNetCore.SignalR;
using SmmmPanel.Web.Hubs;

namespace SmmmPanel.Web.Controllers
{
    [Authorize]
    public class TasksController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<NotificationHub> _hubContext;

        public TasksController(ApplicationDbContext context, IHubContext<NotificationHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        public async Task<IActionResult> Index()
        {
            // Seed Demo Data if empty
            if (!await _context.Tasks.AnyAsync())
            {
                var company = await _context.Companies.FirstOrDefaultAsync();
                int? companyId = company?.Id;

                var tasks = new List<TaskItem>
                {
                    new TaskItem { Title = "Ocak KDV Hazırlığı", Description = "Fatura girişleri tamamlanmalı.", Status = TaskStatus.InProgress, RiskLevel = TaskRiskLevel.High, DueDate = DateTime.Now.AddDays(2), CompanyId = companyId },
                    new TaskItem { Title = "SGK Bildirgeleri", Description = "Personel listesi kontrol edilecek.", Status = TaskStatus.Pending, RiskLevel = TaskRiskLevel.Medium, DueDate = DateTime.Now.AddDays(5), CompanyId = companyId },
                    new TaskItem { Title = "Muhasebe Kayıtları", Description = "Bankalar işlenecek.", Status = TaskStatus.Approved, RiskLevel = TaskRiskLevel.Low, DueDate = DateTime.Now.AddDays(-1), CompanyId = companyId },
                    new TaskItem { Title = "Evrak Bekleniyor", Description = "Müşteriden fişler gelmedi.", Status = TaskStatus.DocsWaiting, RiskLevel = TaskRiskLevel.High, DueDate = DateTime.Now.AddDays(1), CompanyId = companyId },
                     new TaskItem { Title = "Mizan Kontrolü", Description = "Kapanış onaylandı.", Status = TaskStatus.InReview, RiskLevel = TaskRiskLevel.Medium, DueDate = DateTime.Now.AddDays(3), CompanyId = companyId }
                };

                await _context.Tasks.AddRangeAsync(tasks);
                await _context.SaveChangesAsync();
            }

            var allTasks = await _context.Tasks.Include(t => t.Company).ToListAsync();
            return View(allTasks);
        }

        public async Task<IActionResult> Timeline()
        {
            var allTasks = await _context.Tasks
                .Include(t => t.Company)
                .OrderBy(t => t.DueDate)
                .ToListAsync();
            return View(allTasks);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, TaskStatus status)
        {
            var task = await _context.Tasks.Include(t => t.Company).FirstOrDefaultAsync(t => t.Id == id);
            if (task == null) return NotFound();

            task.Status = status;
            await _context.SaveChangesAsync();

            // Send Real-time Notification
            if (status == TaskStatus.InReview || status == TaskStatus.Approved)
            {
                var companyName = task.Company?.Name ?? "Genel";
                var statusMsg = status == TaskStatus.InReview ? "kontrol bekliyor" : "onaylandı";
                await _hubContext.Clients.All.SendAsync("ReceiveNotification", "Sistem", $"{companyName} firmasının {task.Title} görevi {statusMsg}.");
            }

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "SMMM, Senior")]
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return NotFound();

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Görev başarıyla silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}
