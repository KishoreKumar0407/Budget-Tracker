using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExpenseTracker.Data;
using ExpenseTracker.Models;
using Microsoft.AspNetCore.Authorization;

namespace ExpenseTracker.Controllers
{
    [Authorize]
    public class ExpensesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ExpensesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Expenses
        public async Task<IActionResult> Index(string? search, string? category, string? month)
        {
            var query = _context.Expenses.AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(e => e.Title.Contains(search) || (e.Note != null && e.Note.Contains(search)));

            if (!string.IsNullOrEmpty(category) && category != "All")
                query = query.Where(e => e.Category == category);

            if (!string.IsNullOrEmpty(month))
            {
                var parts = month.Split('-');
                if (parts.Length == 2 && int.TryParse(parts[0], out int year) && int.TryParse(parts[1], out int m))
                {
                    query = query.Where(e => e.Date.Year == year && e.Date.Month == m);
                }
            }

            var expenses = await query.OrderByDescending(e => e.Date).ToListAsync();
            
            ViewBag.Search = search;
            ViewBag.Category = category;
            ViewBag.Month = month;
            ViewBag.Categories = Categories.List;

            return View(expenses);
        }

        // GET: Expenses/Create
        public IActionResult Create()
        {
            ViewBag.Categories = Categories.List;
            return View(new Expense { Date = DateTime.Now });
        }

        // POST: Expenses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Amount,Category,Date,Note")] Expense expense)
        {
            if (ModelState.IsValid)
            {
                _context.Add(expense);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = Categories.List;
            return View(expense);
        }

        // GET: Expenses/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var expense = await _context.Expenses.FindAsync(id);
            if (expense == null) return NotFound();

            ViewBag.Categories = Categories.List;
            return View(expense);
        }

        // POST: Expenses/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Amount,Category,Date,Note")] Expense expense)
        {
            if (id != expense.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(expense);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ExpenseExists(expense.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = Categories.List;
            return View(expense);
        }

        // POST: Expenses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var expense = await _context.Expenses.FindAsync(id);
            if (expense != null)
            {
                _context.Expenses.Remove(expense);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Expenses/Report
        public async Task<IActionResult> Report(int? year)
        {
            int targetYear = year ?? DateTime.Now.Year;
            var expenses = await _context.Expenses.Where(e => e.Date.Year == targetYear).ToListAsync();

            var viewModel = new ReportViewModel
            {
                Year = targetYear,
                CategoryBreakdown = expenses
                    .GroupBy(e => e.Category)
                    .Select(g => new CategoryTotal
                    {
                        Category = g.Key,
                        Total = g.Sum(e => e.Amount),
                        Percentage = expenses.Any() ? (double)(g.Sum(e => e.Amount) / expenses.Sum(x => x.Amount) * 100) : 0
                    })
                    .OrderByDescending(c => c.Total)
                    .ToList()
            };

            for (int i = 1; i <= 12; i++)
            {
                viewModel.MonthlyData.Add(new MonthlyTrend
                {
                    Month = new DateTime(targetYear, i, 1).ToString("MMM"),
                    Total = expenses.Where(e => e.Date.Month == i).Sum(e => e.Amount)
                });
            }

            return View(viewModel);
        }

        private bool ExpenseExists(int id)
        {
            return _context.Expenses.Any(e => e.Id == id);
        }
    }
}
