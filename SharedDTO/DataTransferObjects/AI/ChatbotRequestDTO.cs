using System.Text.Json.Serialization;

namespace SharedDTO.DataTransferObjects.AI
{
    public class ChatbotRequestDTO
    {
        [JsonPropertyName("text")] 
        public string Text { get; set; } = null!;
    }
}