using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmmmPanel.Web.Data;
using SmmmPanel.Web.Models;

namespace SmmmPanel.Web.Controllers
{
    [Authorize]
    public class CompaniesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly Services.CompanyRiskService _riskService;
        private readonly Services.AuditExportService _auditService;

        public CompaniesController(ApplicationDbContext context, Services.CompanyRiskService riskService, Services.AuditExportService auditService)
        {
            _context = context;
            _riskService = riskService;
            _auditService = auditService;
        }

        [Authorize(Roles = "SMMM, Senior")]
        public async Task<IActionResult> ExportAuditBundle(int id)
        {
            try 
            {
                var zipBytes = await _auditService.GenerateAuditPackageAsync(id);
                var company = await _context.Companies.FindAsync(id);
                return File(zipBytes, "application/zip", $"{company?.Name}_IncelemePaketi.zip");
            }
            catch(Exception ex)
            {
                return BadRequest("Paket oluşturulurken hata: " + ex.Message);
            }
        }

        public async Task<IActionResult> Index()
        {
            // For prototype: Seed dummy data if empty
            if (!await _context.Companies.AnyAsync())
            {
                var companies = new List<Company>
                {
                    new Company { Name = "Teknoloji A.Ş.", TaxNumber = "1111111111", RiskLevel = RiskLevel.Low, Address = "Maslak, İstanbul" },
                    new Company { Name = "İnşaat Ltd. Şti.", TaxNumber = "2222222222", RiskLevel = RiskLevel.High, Address = "Kadikoy, İstanbul" },
                    new Company { Name = "Gıda Pazarlama A.Ş.", TaxNumber = "3333333333", RiskLevel = RiskLevel.Medium, Address = "Ankara" }
                };
                
                await _context.Companies.AddRangeAsync(companies);
                await _context.SaveChangesAsync();

                // Add alerts
                await _context.CompanyAlerts.AddAsync(new CompanyAlert { CompanyId = companies[1].Id, Title = "Eksik Evrak", Message = "Ocak ayı faturaları gelmedi.", Type = AlertType.Danger });
                await _context.SaveChangesAsync();
            }

            var allCompanies = await _context.Companies.ToListAsync();
            return View(allCompanies);
        }

        public async Task<IActionResult> Details(int id)
        {
            var company = await _context.Companies
                .Include(c => c.Alerts)
                .Include(c => c.Documents)
                    .ThenInclude(d => d.UploadedBy)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (company == null) return NotFound();

            return View(company);
        }
    }
}
