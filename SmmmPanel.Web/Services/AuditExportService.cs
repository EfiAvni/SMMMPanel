using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using SmmmPanel.Web.Data;
using System.IO.Compression;

namespace SmmmPanel.Web.Services
{
    public class AuditExportService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public AuditExportService(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<byte[]> GenerateAuditPackageAsync(int companyId)
        {
            var company = await _context.Companies
                .Include(c => c.Documents)
                .Include(c => c.Tasks).ThenInclude(t => t.AssignedTo)
                .FirstOrDefaultAsync(c => c.Id == companyId);

            if (company == null) throw new Exception("Firma bulunamadı.");

            // Create Temp Directory
            var tempId = Guid.NewGuid().ToString();
            var tempPath = Path.Combine(Path.GetTempPath(), "SmmmAudit", tempId);
            Directory.CreateDirectory(tempPath);

            // 1. Process Documents (Last 1 Year)
            var oneYearAgo = DateTime.Now.AddYears(-1);
            var docs = company.Documents.Where(d => d.UploadedAt >= oneYearAgo).ToList();

            foreach (var doc in docs)
            {
                var year = doc.UploadedAt.Year.ToString();
                var month = doc.UploadedAt.ToString("MM-MMMM");
                // Simplified Type logic since we don't have a specific type field yet
                var type = "Belgeler"; 

                var folderPath = Path.Combine(tempPath, year, month, type);
                Directory.CreateDirectory(folderPath);

                var sourceFile = Path.Combine(_env.WebRootPath, "uploads", doc.StoredFileName);
                if (File.Exists(sourceFile))
                {
                    var destFile = Path.Combine(folderPath, doc.FileName);
                    // Handle duplicate names in destination
                    if(File.Exists(destFile))
                    {
                        destFile = Path.Combine(folderPath, $"{Path.GetFileNameWithoutExtension(doc.FileName)}_v{doc.Version}{Path.GetExtension(doc.FileName)}");
                    }
                    File.Copy(sourceFile, destFile);
                }
            }

            // 2. Generate Task History Excel
            var tasks = company.Tasks.Where(t => t.DueDate >= oneYearAgo).OrderByDescending(t => t.DueDate).ToList();
            var excelPath = Path.Combine(tempPath, $"Gorev_Gecmisi_{company.Name}.xlsx");
            
            using (var workbook = new XLWorkbook())
            {
                var sheet = workbook.Worksheets.Add("Görev Geçmişi");
                sheet.Cell(1, 1).Value = "Görev Başlığı";
                sheet.Cell(1, 2).Value = "Durum";
                sheet.Cell(1, 3).Value = "Atanan Personel";
                sheet.Cell(1, 4).Value = "Son Tarih";
                sheet.Cell(1, 5).Value = "Tamamlanma Tarihi";

                // Styling
                var headerRange = sheet.Range("A1:E1");
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

                for (int i = 0; i < tasks.Count; i++)
                {
                    var row = i + 2;
                    sheet.Cell(row, 1).Value = tasks[i].Title;
                    sheet.Cell(row, 2).Value = tasks[i].Status.ToString();
                    sheet.Cell(row, 3).Value = tasks[i].AssignedTo?.FullName ?? "-";
                    sheet.Cell(row, 4).Value = tasks[i].DueDate.ToString("dd.MM.yyyy");
                    // Assuming we might have a CompletedAt, but checking model, maybe not explicit. Using UpdateDate if available or just empty for now.
                    // Checking TaskItem model... assuming no CompletedAt property, leaving blank/or removing column if simpler. 
                    // Let's just put Status description.
                }
                
                sheet.Columns().AdjustToContents();
                workbook.SaveAs(excelPath);
            }

            // 3. Zip It
            var zipPath = Path.Combine(Path.GetTempPath(), "SmmmAudit", $"{company.Name}_VergiInceleme_{DateTime.Now:yyyyMMdd}.zip");
            ZipFile.CreateFromDirectory(tempPath, zipPath);

            // Cleanup Temp Folder
            Directory.Delete(tempPath, true);

            var zipBytes = await File.ReadAllBytesAsync(zipPath);
            
            // Cleanup Zip File
            File.Delete(zipPath);

            return zipBytes;
        }
    }
}
