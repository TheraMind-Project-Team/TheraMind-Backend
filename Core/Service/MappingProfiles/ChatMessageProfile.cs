using AutoMapper;
using DomainLayer.Enums;
using DomainLayer.Models;
using SharedDTO;
using SharedDTO.DataTransferObjects;

public class ChatMessageProfile : Profile
{
    public ChatMessageProfile()
    {

        CreateMap<ChatMessage, ChatMessageDTO>()
            .ForMember(dest => dest.SenderType,
                opt => opt.MapFrom(src => src.SenderType.ToString()));

        CreateMap<ChatMessageDTO, ChatMessage>()
            .ForMember(dest => dest.SenderType,
                opt => opt.MapFrom(src =>
                    src.SenderType == SenderType.AI.ToString()
                        ? SenderType.AI
                        : SenderType.Patient
                ));
    }
}