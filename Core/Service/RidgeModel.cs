using System.Net.Http.Json;
using System.Text.Json;
using SharedDTO.DataTransferObjects.AI;
using ServiceAbstraction;

namespace Service
{
    public class RidgeModel : IRidgeModel
    {
        private readonly HttpClient _httpClient;

        public RidgeModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ChatbotResponseDTO> PredictAsync(string text)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "predict",
                new { Text = text }
            );

            var raw = await response.Content.ReadAsStringAsync();

            Console.WriteLine("===== FLASK RAW RESPONSE =====");
            Console.WriteLine(raw);
            Console.WriteLine("===============================");

            var result = JsonSerializer.Deserialize<ChatbotResponseDTO>(
                raw,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    PropertyNamingPolicy = null
                });

            return result ?? new ChatbotResponseDTO
            {
                score = 0,
                label = "Unknown",
                aiReply = "No response"
            };
        }
    }
}