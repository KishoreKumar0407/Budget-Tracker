using System.Text;
using System.Text.Json;
using ExpenseTracker.Models;

namespace ExpenseTracker.Services
{
    public class AIService : IAIService
    {
        private readonly HttpClient _httpClient;
        private readonly string _model;

        public AIService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            
            var ollamaSection = configuration.GetSection("Ollama");
            var baseUrl = ollamaSection["BaseUrl"] ?? "http://localhost:11434";
            _model = ollamaSection["Model"] ?? "qwen3:8b";
            
            // If baseUrl doesn't end with a slash, we ensure it does to avoid BaseAddress issues
            if (!baseUrl.EndsWith("/"))
            {
                baseUrl += "/";
            }
            
            _httpClient.BaseAddress = new Uri(baseUrl);
            _httpClient.Timeout = TimeSpan.FromSeconds(90); // LLM inference can be slow on CPU
        }

        public async Task<string> GetChatResponseAsync(List<OllamaMessage> messages)
        {
            var requestPayload = new OllamaChatRequest
            {
                Model = _model,
                Messages = messages,
                Stream = false
            };

            var jsonContent = JsonSerializer.Serialize(requestPayload);
            var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync("api/chat", httpContent);
                response.EnsureSuccessStatusCode();

                var responseBody = await response.Content.ReadAsStringAsync();
                var chatResponse = JsonSerializer.Deserialize<OllamaChatResponse>(responseBody);

                return chatResponse?.Message?.Content ?? "No response received from the model.";
            }
            catch (HttpRequestException ex)
            {
                return $"[Connection Error] Could not connect to Ollama at {_httpClient.BaseAddress}.\n\n" +
                       $"Please make sure that:\n" +
                       $"1. Ollama is installed on your machine.\n" +
                       $"2. Ollama is running (`ollama serve` or open Ollama desktop app).\n" +
                       $"3. The model is downloaded (`ollama pull {_model}`).\n\n" +
                       $"Technical details: {ex.Message}";
            }
            catch (Exception ex)
            {
                return $"[Error] An unexpected error occurred while communicating with Ollama: {ex.Message}";
            }
        }
    }
}
