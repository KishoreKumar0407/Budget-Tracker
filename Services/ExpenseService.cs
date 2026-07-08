using Microsoft.EntityFrameworkCore;
using ExpenseTracker.Data;
using ExpenseTracker.Models;

namespace ExpenseTracker.Services
{
    public class ExpenseService : IExpenseService
    {
        private readonly ApplicationDbContext _context;
        private readonly IAIService _aiService;

        public ExpenseService(ApplicationDbContext context, IAIService aiService)
        {
            _context = context;
            _aiService = aiService;
        }

        public async Task<string> GetChatResponseAsync(string question, List<OllamaMessage> history)
        {
            var now = DateTime.Now;
            var firstDayOfThisMonth = new DateTime(now.Year, now.Month, 1);
            var firstDayOfLastMonth = firstDayOfThisMonth.AddMonths(-1);
            var lastDayOfLastMonth = firstDayOfThisMonth.AddDays(-1);

            // Fetch expense database context
            var expenses = await _context.Expenses.ToListAsync();

            var thisMonthExpenses = expenses.Where(e => e.Date >= firstDayOfThisMonth).OrderByDescending(e => e.Date).ToList();
            var totalThisMonth = thisMonthExpenses.Sum(e => e.Amount);
            var totalLastMonth = expenses.Where(e => e.Date >= firstDayOfLastMonth && e.Date <= lastDayOfLastMonth).Sum(e => e.Amount);
            var totalSpent = expenses.Sum(e => e.Amount);
            var avgExpense = expenses.Any() ? expenses.Average(e => e.Amount) : 0;

            var categoryBreakdown = thisMonthExpenses
                .GroupBy(e => e.Category)
                .Select(g => new CategoryTotal
                {
                    Category = g.Key,
                    Total = g.Sum(e => e.Amount),
                    Percentage = totalThisMonth > 0 ? (double)(g.Sum(e => e.Amount) / totalThisMonth * 100) : 0
                })
                .OrderByDescending(c => c.Total)
                .ToList();

            // Format recent transactions
            var recentTxList = thisMonthExpenses.Take(25).Select(e => 
                $"- {e.Date:yyyy-MM-dd}: {e.Title} - ₹{e.Amount:N2} [{e.Category}] {(string.IsNullOrWhiteSpace(e.Note) ? "" : $"({e.Note})")}"
            );
            var recentTransactionsText = thisMonthExpenses.Any() 
                ? string.Join("\n", recentTxList) 
                : "No transactions recorded this month.";

            // Format category breakdown
            var categoryBreakdownText = categoryBreakdown.Any()
                ? string.Join("\n", categoryBreakdown.Select(c => $"- {c.Category}: ₹{c.Total:N2} ({c.Percentage:F1}%)"))
                : "No categorized expenses this month.";

            // Generate System Prompt with context
            var systemPrompt = $@"You are Spendly AI, a professional financial assistant integrated into the Spendly Expense Tracker app.
Your goal is to help users understand their spending habits, provide budgeting advice, and answer questions about their expenses.

Here is the user's current expense data (Today's Date: {DateTime.Now:yyyy-MM-dd}):

--- FINANCIAL DASHBOARD CONTEXT ---
* Current Month Total: ₹{totalThisMonth:N2} (vs Last Month Total: ₹{totalLastMonth:N2})
* Lifetime Total Spent: ₹{totalSpent:N2}
* Average Expense per Transaction: ₹{avgExpense:N2}

* Spending Breakdown by Category (Current Month):
{categoryBreakdownText}

* Recent Transactions (Current Month):
{recentTransactionsText}
----------------------------------

Guidelines:
1. Answer the user's questions clearly, concisely, and professionally.
2. Use Markdown formatting (bold, bullet points, and tables) for readability.
3. Provide constructive budgeting recommendations when asked.
4. Format all currency amounts as Indian Rupees (₹).
5. If the user asks for something outside of their expenses or financial advice, kindly redirect them to focus on their finances.";

            // Build request message history
            var messages = new List<OllamaMessage>
            {
                new OllamaMessage { Role = "system", Content = systemPrompt }
            };

            // Add history (excluding system prompts if any are present in input history)
            foreach (var h in history.Where(m => m.Role != "system"))
            {
                messages.Add(h);
            }

            // Add the new user question
            messages.Add(new OllamaMessage { Role = "user", Content = question });

            // Call AI service
            return await _aiService.GetChatResponseAsync(messages);
        }
    }
}
