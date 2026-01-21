using Microsoft.EntityFrameworkCore;
using SmmmPanel.Web.Data;
using SmmmPanel.Web.Models;
using TaskStatus = SmmmPanel.Web.Models.TaskStatus;

namespace SmmmPanel.Web.Services
{
    public class CompanyRiskService
    {
        private readonly ApplicationDbContext _context;

        public CompanyRiskService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Analyzes a company's task history and updates their Risk Level automatically.
        /// Logic: If they have multiple overdue tasks or 'DocsWaiting' status for too long.
        /// </summary>
        public async Task UpdateCompanyRiskAsync(int companyId)
        {
            var company = await _context.Companies.FindAsync(companyId);
            if (company == null) return;

            // 1. Get stats for the last 3 months
            var threeMonthsAgo = DateTime.Now.AddMonths(-3);
            
            var overdueTasksCount = await _context.Tasks
                .Where(t => t.CompanyId == companyId && 
                            t.DueDate < DateTime.Now && 
                            t.Status != TaskStatus.Approved && 
                            t.CreatedAt >= threeMonthsAgo)
                .CountAsync();

            var lateDocsCount = await _context.CompanyAlerts
                .Where(a => a.CompanyId == companyId && 
                            a.Type == AlertType.Danger && 
                            a.Title.Contains("Geç") && // e.g. "Geç Evrak"
                            a.CreatedAt >= threeMonthsAgo)
                .CountAsync();

            // 2. Determine new Risk Level
            RiskLevel newRisk = RiskLevel.Low;

            if (overdueTasksCount >= 5 || lateDocsCount >= 3)
            {
                newRisk = RiskLevel.Critical;
            }
            else if (overdueTasksCount >= 3 || lateDocsCount >= 1)
            {
                newRisk = RiskLevel.High;
            }
            else if (overdueTasksCount >= 1)
            {
                newRisk = RiskLevel.Medium;
            }

            // 3. Update if changed
            if (company.RiskLevel != newRisk)
            {
                company.RiskLevel = newRisk;
                
                // Optional: Add a system alert logging this change
                if (newRisk >= RiskLevel.High)
                {
                    _context.CompanyAlerts.Add(new CompanyAlert
                    {
                        CompanyId = companyId,
                        Title = "Risk Seviyesi Arttı",
                        Message = $"Sürekli geç evrak/işlem nedeniyle firma riski {newRisk} seviyesine yükseltildi.",
                        Type = AlertType.Warning,
                        CreatedAt = DateTime.Now
                    });
                }

                await _context.SaveChangesAsync();
            }
        }
    }
}
