using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmmmPanel.Web.Data;
using SmmmPanel.Web.Models;
using System.Security.Claims;

namespace SmmmPanel.Web.Controllers
{
    [Authorize]
    public class DocumentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public DocumentsController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [HttpPost]
        public async Task<IActionResult> Upload(int companyId, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Dosya seçilmedi.");

            var company = await _context.Companies.FindAsync(companyId);
            if (company == null) return NotFound("Firma bulunamadı.");

            // 1. Determine Version
            var fileNameWithoutExt = Path.GetFileNameWithoutExtension(file.FileName);
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            // Security Check: File Size (Max 10MB)
            if (file.Length > 10 * 1024 * 1024)
            {
                return BadRequest("Dosya boyutu çok yüksek! Maksimum 10MB dosya yükleyebilirsiniz.");
            }

            // Security Check: Allowed Extensions
            var allowedExtensions = new[] { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".png", ".jpg", ".jpeg", ".txt", ".zip", ".rar" };
            if (!allowedExtensions.Contains(extension))
            {
                return BadRequest($"Geçersiz dosya uzantısı! İzin verilenler: {string.Join(", ", allowedExtensions)}");
            }

            var existingDocs = await _context.Documents
                .Where(d => d.CompanyId == companyId && d.FileName == fileNameWithoutExt)
                .OrderByDescending(d => d.Version)
                .FirstOrDefaultAsync();

            int nextVersion = (existingDocs?.Version ?? 0) + 1;

            // 2. Save File
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "documents");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}_{fileNameWithoutExt}_v{nextVersion}{extension}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // 3. Save DB Record
            var document = new Document
            {
                FileName = fileNameWithoutExt,
                StoredFileName = uniqueFileName,
                ContentType = file.ContentType,
                Version = nextVersion,
                CompanyId = companyId,
                UploadedById = User.FindFirstValue(ClaimTypes.NameIdentifier),
                UploadedAt = DateTime.Now
            };

            _context.Documents.Add(document);
            
            // Audit Log is automatic via SaveChangesAsync override
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Companies", new { id = companyId });
        }

        public async Task<IActionResult> Download(int id)
        {
            var doc = await _context.Documents.FindAsync(id);
            if (doc == null) return NotFound();

            // Logic: Mark as Reviewed if downloaded by Senior or SMMM
            if (!doc.IsReviewed && (User.IsInRole("SMMM") || User.IsInRole("Senior")))
            {
                doc.IsReviewed = true;
                doc.ReviewedAt = DateTime.Now;
                doc.ReviewedById = User.FindFirstValue(ClaimTypes.NameIdentifier);
                await _context.SaveChangesAsync();
            }

            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "documents");
            var filePath = Path.Combine(uploadsFolder, doc.StoredFileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound("Dosya fiziksel olarak bulunamadı.");

            return PhysicalFile(filePath, doc.ContentType, $"{doc.FileName}_v{doc.Version}{Path.GetExtension(doc.StoredFileName)}");
        }
    }
}
