using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExpenseTracker.Data;
using ExpenseTracker.Models;
using Microsoft.AspNetCore.Authorization;
using System.Globalization;

namespace ExpenseTracker.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var now = DateTime.Now;
            var firstDayOfMonth = new DateTime(now.Year, now.Month, 1);
            var firstDayOfLastMonth = firstDayOfMonth.AddMonths(-1);
            var lastDayOfLastMonth = firstDayOfMonth.AddDays(-1);

            var expenses = await _context.Expenses.ToListAsync();

            var viewModel = new DashboardViewModel
            {
                ThisMonthTotal = expenses.Where(e => e.Date >= firstDayOfMonth).Sum(e => e.Amount),
                LastMonthTotal = expenses.Where(e => e.Date >= firstDayOfLastMonth && e.Date <= lastDayOfLastMonth).Sum(e => e.Amount),
                TotalSpent = expenses.Sum(e => e.Amount),
                RecentExpenses = expenses.OrderByDescending(e => e.Date).Take(5).ToList()
            };

            viewModel.AvgExpense = expenses.Any() ? expenses.Average(e => e.Amount) : 0;

            // Category Breakdown
            viewModel.CategoryBreakdown = expenses
                .GroupBy(e => e.Category)
                .Select(g => new CategoryTotal
                {
                    Category = g.Key,
                    Total = g.Sum(e => e.Amount),
                    Percentage = (double)(g.Sum(e => e.Amount) / (viewModel.TotalSpent > 0 ? viewModel.TotalSpent : 1) * 100)
                })
                .OrderByDescending(c => c.Total)
                .ToList();

            // Last 6 Months Trend
            for (int i = 5; i >= 0; i--)
            {
                var monthDate = now.AddMonths(-i);
                var monthName = monthDate.ToString("MMM");
                var monthTotal = expenses
                    .Where(e => e.Date.Month == monthDate.Month && e.Date.Year == monthDate.Year)
                    .Sum(e => e.Amount);

                viewModel.Last6MonthsTrend.Add(new MonthlyTrend
                {
                    Month = monthName,
                    Total = monthTotal
                });
            }

            return View(viewModel);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
