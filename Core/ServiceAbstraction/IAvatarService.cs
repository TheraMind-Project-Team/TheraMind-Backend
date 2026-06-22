using SharedDTO.DataTransferObjects.Avatar;

namespace Application.Interfaces
{
    public interface IAvatarService
    {
        Task<AvatarResponseDTO?> ProcessVoiceToAiAsync(AvatarRequestDTO request);
        Task<int> CreateSessionAsync(CreateSessionRequestDTO request);
        Task<bool> ResetSessionAsync(int sessionId); // لاحظ وجود الـ int sessionId هنا
    }
}