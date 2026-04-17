using SharedDTO.DataTransferObjects.AI;

namespace ServiceAbstraction
{
    public interface IRidgeModel
    {
        Task<ChatbotResponseDTO> PredictAsync(string text);
    }
}