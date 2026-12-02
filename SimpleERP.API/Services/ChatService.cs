using System.Text;
using System.Text.Json;

namespace SimpleERP.API.Services;

public class ChatService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public ChatService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration["Ai:GeminiKey"] ?? string.Empty;
    }

    public async Task<string> GetChatResponseAsync(string systemContext, string userMessage)
    {
        if (string.IsNullOrEmpty(_apiKey))
        {
            return "Xin lỗi, hệ thống chưa được cấu hình API Key cho AI. Vui lòng liên hệ quản trị viên.";
        }
        var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3.6-flash:generateContent?key={_apiKey}";

        var payload = new
        {
            systemInstruction = new
            {
                parts = new[] { new { text = systemContext } }
            },
            contents = new[]
            {
                new
                {
                    role = "user",
                    parts = new[] { new { text = userMessage } }
                }
            },
            generationConfig = new
            {
                temperature = 0.2,
                topK = 40,
                topP = 0.95,
                maxOutputTokens = 1024,
            }
        };

        var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync(endpoint, content);
        
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Gemini API Error: {error}");
            return "Rất xin lỗi, hiện tại tôi đang gặp sự cố khi kết nối với máy chủ AI. Vui lòng thử lại sau.";
        }

        var jsonResponse = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(jsonResponse);
        
        try
        {
            var text = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text").GetString();

            return text ?? "Tôi chưa hiểu ý bạn, vui lòng hỏi lại.";
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Parse Error: {ex.Message}");
            return "Đã xảy ra lỗi khi phân tích phản hồi từ AI.";
        }
    }
}
