using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmmmPanel.Web.Services;

namespace SmmmPanel.Web.Controllers
{
    [Authorize(Roles = "SMMM, Senior")]
    public class ReportsController : Controller
    {
        private readonly ReportingService _reportingService;

        public ReportsController(ReportingService reportingService)
        {
            _reportingService = reportingService;
        }

        public async Task<IActionResult> DownloadExcel()
        {
            var content = await _reportingService.GenerateExcelReportAsync();
            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Rapor_{DateTime.Now:yyyyMMdd}.xlsx");
        }

        public async Task<IActionResult> DownloadPdf()
        {
            var content = await _reportingService.GeneratePdfReportAsync();
            return File(content, "application/pdf", $"Rapor_{DateTime.Now:yyyyMMdd}.pdf");
        }
    }
}
