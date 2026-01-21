using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmmmPanel.Web.Data;
using SmmmPanel.Web.Models;

namespace SmmmPanel.Web.Controllers
{
    [Authorize]
    public class DeclarationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public DeclarationsController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index(int? companyId)
        {
            var declarations = _context.Declarations.Include(d => d.Company).AsQueryable();

            if (companyId.HasValue)
            {
                declarations = declarations.Where(d => d.CompanyId == companyId.Value);
                ViewBag.CompanyId = companyId;
            }

            return View(await declarations.OrderByDescending(d => d.Period).ToListAsync());
        }

        public IActionResult Create()
        {
            ViewData["CompanyId"] = new SelectList(_context.Companies, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Declaration declaration, IFormFile? declarationFile, IFormFile? accrualFile)
        {
            if (ModelState.IsValid)
            {
                // Handle File Uploads
                if (declarationFile != null && declarationFile.Length > 0)
                {
                    declaration.DeclarationFilePath = await SaveFile(declarationFile, "declarations");
                }

                if (accrualFile != null && accrualFile.Length > 0)
                {
                    declaration.AccrualSlipPath = await SaveFile(accrualFile, "accruals");
                }

                _context.Add(declaration);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Beyanname başarıyla oluşturuldu.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["CompanyId"] = new SelectList(_context.Companies, "Id", "Name", declaration.CompanyId);
            return View(declaration);
        }

        private async Task<string> SaveFile(IFormFile file, string folderName)
        {
            var uploads = Path.Combine(_env.WebRootPath, "uploads", folderName);
            if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploads, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            return fileName;
        }
    }
}
