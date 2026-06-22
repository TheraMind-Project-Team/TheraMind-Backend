using AutoMapper;
using DomainLayer.Models;
using SharedDTO.DataTransferObjects;
using SharedDTO.DataTransferObjects.CRUDChatbot;

public class ChatMappingProfile : Profile
{
    public ChatMappingProfile()
    {
        // Chatbot → History DTO
        CreateMap<Chatbot, ChatbotHistoryDTO>();

        // ChatMessage → Message DTO
        CreateMap<ChatMessage, ChatMessageDTO>()
            .ForMember(dest => dest.SenderType,
                opt => opt.MapFrom(src => src.SenderType.ToString()));
    }
}