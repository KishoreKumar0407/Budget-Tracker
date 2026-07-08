using ExpenseTracker.Models;

namespace ExpenseTracker.Services
{
    public interface IExpenseService
    {
        Task<string> GetChatResponseAsync(string question, List<OllamaMessage> history);
    }
}
