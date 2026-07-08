using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ExpenseTracker.Services;
using ExpenseTracker.Models;

namespace ExpenseTracker.Controllers
{
    [Authorize]
    public class AIController : Controller
    {
        private readonly IExpenseService _expenseService;

        public AIController(IExpenseService expenseService)
        {
            _expenseService = expenseService;
        }

        // GET: /AI
        public IActionResult Index()
        {
            return View();
        }

        // POST: /AI/Ask
        [HttpPost]
        public async Task<IActionResult> Ask([FromBody] AIQuestionRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Question))
            {
                return BadRequest(new { error = "Question cannot be empty." });
            }

            try
            {
                var answer = await _expenseService.GetChatResponseAsync(request.Question, request.History);
                return Json(new { answer });
            }
            catch (Exception ex)
            {
                return Json(new { answer = $"[System Error] Something went wrong while generating response: {ex.Message}" });
            }
        }
    }
}
