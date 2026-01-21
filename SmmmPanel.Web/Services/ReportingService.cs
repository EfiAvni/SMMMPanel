using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SmmmPanel.Web.Data;
using SmmmPanel.Web.Models;

namespace SmmmPanel.Web.Services
{
    public class ReportingService
    {
        private readonly ApplicationDbContext _context;

        public ReportingService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<byte[]> GenerateExcelReportAsync()
        {
            var companies = await _context.Companies.Include(c => c.Alerts).ToListAsync();
            var tasks = await _context.Tasks.Include(t => t.Company).Include(t => t.AssignedTo).ToListAsync();

            using var workbook = new XLWorkbook();
            
            // Sheet 1: Firmalar ve Riskler
            var sheet1 = workbook.Worksheets.Add("Firmalar");
            sheet1.Cell(1, 1).Value = "Firma Adı";
            sheet1.Cell(1, 2).Value = "Vergi No";
            sheet1.Cell(1, 3).Value = "Risk Seviyesi";
            sheet1.Cell(1, 4).Value = "Aktif Uyarılar";

            for (int i = 0; i < companies.Count; i++)
            {
                var row = i + 2;
                sheet1.Cell(row, 1).Value = companies[i].Name;
                sheet1.Cell(row, 2).Value = companies[i].TaxNumber;
                sheet1.Cell(row, 3).Value = companies[i].RiskLevel.ToString();
                sheet1.Cell(row, 4).Value = companies[i].Alerts.Count(a => !a.IsResolved);
                
                if(companies[i].RiskLevel == RiskLevel.High || companies[i].RiskLevel == RiskLevel.Critical)
                    sheet1.Row(row).Style.Font.FontColor = XLColor.Red;
            }
            
            sheet1.Columns().AdjustToContents();

            // Sheet 2: Geciken Görevler
            var sheet2 = workbook.Worksheets.Add("Geciken Görevler");
            sheet2.Cell(1, 1).Value = "Görev";
            sheet2.Cell(1, 2).Value = "Firma";
            sheet2.Cell(1, 3).Value = "Personel";
            sheet2.Cell(1, 4).Value = "Son Tarih";

            var overdueTasks = tasks.Where(t => t.Status != Models.TaskStatus.Approved && t.DueDate < DateTime.Now).ToList();
            for (int i = 0; i < overdueTasks.Count; i++)
            {
                var row = i + 2;
                sheet2.Cell(row, 1).Value = overdueTasks[i].Title;
                sheet2.Cell(row, 2).Value = overdueTasks[i].Company?.Name;
                sheet2.Cell(row, 3).Value = overdueTasks[i].AssignedTo?.FullName ?? "-";
                sheet2.Cell(row, 4).Value = overdueTasks[i].DueDate.ToString("yyyy-MM-dd");
            }
            sheet2.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        public async Task<byte[]> GeneratePdfReportAsync()
        {
             // Setup License (Should be in Program.cs but checking if set globally)
             // QuestPDF.Settings.License = LicenseType.Community;

             var companies = await _context.Companies.OrderByDescending(c => c.RiskLevel).Take(10).ToListAsync();

             var pdf = QuestPDF.Fluent.Document.Create(container =>
             {
                 container.Page(page =>
                 {
                     page.Size(PageSizes.A4);
                     page.Margin(2, Unit.Centimetre);
                     page.PageColor(Colors.White);
                     page.DefaultTextStyle(x => x.FontSize(11));

                     page.Header()
                        .Text("SMMM Panel - Genel Durum Raporu")
                        .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);

                     page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(x =>
                        {
                            x.Item().Text($"Rapor Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm}").FontSize(10).FontColor(Colors.Grey.Medium);
                            
                            x.Item().PaddingTop(10).Text("En Yüksek Riskli Firmalar").Bold();
                            
                            x.Item().PaddingTop(5).Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(3); // Name
                                    columns.RelativeColumn(2); // Tax
                                    columns.RelativeColumn(2); // Risk
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Element(CellStyle).Text("Firma");
                                    header.Cell().Element(CellStyle).Text("Vergi No");
                                    header.Cell().Element(CellStyle).Text("Risk");

                                    static IContainer CellStyle(IContainer container)
                                    {
                                        return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Black);
                                    }
                                });

                                foreach (var company in companies)
                                {
                                    table.Cell().Element(CellStyle).Text(company.Name);
                                    table.Cell().Element(CellStyle).Text(company.TaxNumber ?? "-");
                                    
                                    var riskColor = company.RiskLevel == RiskLevel.Critical ? Colors.Red.Medium : Colors.Black;
                                    table.Cell().Element(CellStyle).Text(company.RiskLevel.ToString()).FontColor(riskColor);

                                    static IContainer CellStyle(IContainer container)
                                    {
                                        return container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(5);
                                    }
                                }
                            });
                        });

                     page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Sayfa ");
                            x.CurrentPageNumber();
                        });
                 });
             });

             return pdf.GeneratePdf();
        }
    }
}
