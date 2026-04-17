using ServiceAbstraction;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace Service
{
    public class PetPriceService : IPetPriceService
    {
        private readonly HttpClient _httpClient;

        public PetPriceService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> PredictAsync(float[] features)
        {
            var requestBody = new
            {
                features = features
            };

            var content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.PostAsync(
                "http://127.0.0.1:5000/predict",
                content
            );

            return await response.Content.ReadAsStringAsync();
        }
    }
}
