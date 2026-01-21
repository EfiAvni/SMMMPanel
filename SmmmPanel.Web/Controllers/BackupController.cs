using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmmmPanel.Web.Services;

namespace SmmmPanel.Web.Controllers
{
    [Authorize(Roles = "SMMM, Senior")]
    public class BackupController : Controller
    {
        private readonly BackupService _backupService;

        public BackupController(BackupService backupService)
        {
            _backupService = backupService;
        }

        public IActionResult Download()
        {
            try
            {
                var backupBytes = _backupService.BackupDatabase();
                var fileName = $"SmmmPanel_Backup_{DateTime.Now:yyyyMMdd_HHmm}.db";
                return File(backupBytes, "application/x-sqlite3", fileName);
            }
            catch (Exception ex)
            {
                // In a real scenario, log this error
                return BadRequest("Yedek alınırken bir hata oluştu: " + ex.Message);
            }
        }
    }
}
