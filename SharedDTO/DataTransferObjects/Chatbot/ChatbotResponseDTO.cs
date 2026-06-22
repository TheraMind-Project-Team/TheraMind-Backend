using System.Text.Json.Serialization;

namespace SharedDTO.DataTransferObjects.AI
{
    public class ChatbotResponseDTO
    {
        [JsonPropertyName("score")]
        public double score { get; set; }

        [JsonPropertyName("label")]
        public string label { get; set; } = null!;

        [JsonPropertyName("reply")]
        public string aiReply { get; set; } = null!;
    }
}