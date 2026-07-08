using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ExpenseTracker.Data;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalUsers = await _context.Users.CountAsync();
            ViewBag.TotalExpensesCount = await _context.Expenses.CountAsync();
            var amounts = await _context.Expenses.Select(e => e.Amount).ToListAsync();
            ViewBag.TotalExpensesAmount = amounts.Sum();
            
            // Get user list to display in a small table in Admin panel
            var users = await _context.Users.ToListAsync();
            ViewBag.UsersList = users;
            
            return View();
        }
    }
}
