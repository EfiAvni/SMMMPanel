using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmmmPanel.Web.Data;
using SmmmPanel.Web.Models;

namespace SmmmPanel.Web.Controllers
{
    [Authorize]
    public class AccountingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountingController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? companyId)
        {
            var transactions = _context.FinancialTransactions.Include(t => t.Company).AsQueryable();

            if (companyId.HasValue)
            {
                transactions = transactions.Where(t => t.CompanyId == companyId.Value);
                ViewBag.CompanyId = companyId;
                
                // Calculate Summary for Company
                var income = await transactions.Where(t => t.Type == TransactionType.Income).SumAsync(t => t.Amount);
                var expense = await transactions.Where(t => t.Type == TransactionType.Expense).SumAsync(t => t.Amount);
                ViewBag.Balance = income - expense;
            }
            else
            {
                // Global Summary
                var income = await transactions.Where(t => t.Type == TransactionType.Income).SumAsync(t => t.Amount);
                var expense = await transactions.Where(t => t.Type == TransactionType.Expense).SumAsync(t => t.Amount);
                ViewBag.Balance = income - expense;
            }

            ViewData["CompanyList"] = new SelectList(_context.Companies, "Id", "Name");

            return View(await transactions.OrderByDescending(t => t.Date).ToListAsync());
        }

        public IActionResult Create()
        {
            ViewData["CompanyId"] = new SelectList(_context.Companies, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FinancialTransaction transaction)
        {
            if (ModelState.IsValid)
            {
                _context.Add(transaction);
                await _context.SaveChangesAsync();
                TempData["Success"] = "İşlem başarıyla eklendi.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["CompanyId"] = new SelectList(_context.Companies, "Id", "Name", transaction.CompanyId);
            return View(transaction);
        }
        
        [Authorize(Roles = "SMMM")]
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var t = await _context.FinancialTransactions.FindAsync(id);
            if(t != null)
            {
                _context.FinancialTransactions.Remove(t);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Kayıt silindi.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
