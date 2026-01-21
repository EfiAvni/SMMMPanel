using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmmmPanel.Web.Data;
using SmmmPanel.Web.Models;
using System.Security.Claims;

namespace SmmmPanel.Web.Controllers
{
    [Authorize]
    public class WikiController : Controller
    {
        private readonly ApplicationDbContext _context;

        public WikiController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString, string category)
        {
            var query = _context.WikiArticles.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                searchString = searchString.ToLower();
                query = query.Where(w => w.Title.ToLower().Contains(searchString) || w.Content.ToLower().Contains(searchString));
            }

            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(w => w.Category == category);
            }

            ViewBag.CurrentFilter = searchString;
            ViewBag.Categories = await _context.WikiArticles.Select(w => w.Category).Distinct().ToListAsync();

            var articles = await query.OrderByDescending(w => w.CreatedAt).ToListAsync();
            return View(articles);
        }

        public async Task<IActionResult> Details(int id)
        {
            var article = await _context.WikiArticles.Include(w => w.CreatedBy).FirstOrDefaultAsync(w => w.Id == id);
            if (article == null) return NotFound();
            return View(article);
        }

        [Authorize(Roles = "SMMM, Senior")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "SMMM, Senior")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WikiArticle article)
        {
            if (ModelState.IsValid)
            {
                article.CreatedAt = DateTime.Now;
                article.CreatedById = User.FindFirstValue(ClaimTypes.NameIdentifier);
                _context.Add(article);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(article);
        }

        [Authorize(Roles = "SMMM, Senior")]
        public async Task<IActionResult> Edit(int id)
        {
            var article = await _context.WikiArticles.FindAsync(id);
            if (article == null) return NotFound();
            return View(article);
        }

        [HttpPost]
        [Authorize(Roles = "SMMM, Senior")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, WikiArticle article)
        {
            if (id != article.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var existing = await _context.WikiArticles.FindAsync(id);
                    if(existing == null) return NotFound();

                    existing.Title = article.Title;
                    existing.Content = article.Content;
                    existing.Category = article.Category;
                    existing.Tags = article.Tags;
                    existing.UpdatedAt = DateTime.Now;

                    _context.Update(existing);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ArticleExists(article.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(article);
        }

        private bool ArticleExists(int id)
        {
            return _context.WikiArticles.Any(e => e.Id == id);
        }
    }
}
