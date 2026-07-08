using ExpenseTracker.Models;

namespace ExpenseTracker.Services
{
    public interface IAIService
    {
        Task<string> GetChatResponseAsync(List<OllamaMessage> messages);
    }
}
