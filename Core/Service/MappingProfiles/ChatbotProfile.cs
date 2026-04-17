using AutoMapper;
using DomainLayer.Models;
using SharedDTO.DataTransferObjects;
using SharedDTO.DataTransferObjects.Chatbot;

public class ChatbotProfile : Profile
{
    public ChatbotProfile()
    {
        CreateMap<Chatbot, ChatbotDTO>();

        CreateMap<CreateChatbotDTO, Chatbot>()
            .ForMember(dest => dest.CreatedAt,
                opt => opt.MapFrom(src => DateTime.UtcNow));

        CreateMap<UpdateChatbotDTO, Chatbot>();
    }
}