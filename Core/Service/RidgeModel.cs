using ServiceAbstraction;
using SharedDTO.DataTransferObjects.AI;
using System.Text;
using System.Text.Json;

public class RidgeModel : IRidgeModel
{
    private readonly HttpClient _httpClient;

    public RidgeModel(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ChatbotResponseDTO> PredictAsync(string text, string userId = "1")
    {
        var content = new StringContent(
            JsonSerializer.Serialize(new { message = text, user_id = userId }),
            Encoding.UTF8,
            "application/json");

        var response = await _httpClient.PostAsync("chat", content);

        var result = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(result);
        var root = doc.RootElement;

        var dto = new ChatbotResponseDTO();
        string status = root.GetProperty("status").GetString()!;

        if (status == "crisis")
        {
            dto.label = "crisis";
            dto.aiReply = root.GetProperty("reply").GetString();
            dto.score = 0;
        }
        else if (status == "ok")
        {
            var data = root.GetProperty("data");
            dto.score = data.GetProperty("score").GetDouble();
            dto.label = data.GetProperty("severity").GetString();
            dto.aiReply = data.GetProperty("reply").GetString();
        }
        else
        {
            dto.label = "in_progress";
            dto.aiReply = root.GetProperty("reply").GetString();
        }
        return dto;
    }
}