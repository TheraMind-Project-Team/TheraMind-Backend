using AutoMapper;
using SharedDTO.DataTransferObjects.Avatar;

namespace Service.MappingProfiles
{
    public class AvatarProfile : Profile
    {
        public AvatarProfile()
        {
            CreateMap<AvatarIntegrationModel, AvatarResponseDTO>()
                .ForMember(dest => dest.EllieSpeechText, opt => opt.MapFrom(src => src.ellieSpeechText))
                .ForMember(dest => dest.PatientTranscription, opt => opt.MapFrom(src => src.patientTranscription))
                .ForMember(dest => dest.IsSessionEnded, opt => opt.MapFrom(src => src.isSessionEnded))
                .ForMember(dest => dest.CurrentSeverity, opt => opt.MapFrom(src => src.currentSeverity))
                .ForMember(dest => dest.PhqEstimate, opt => opt.MapFrom(src => src.phqEstimate))
                .ForMember(dest => dest.Phase, opt => opt.MapFrom(src => src.phase))
                .ForMember(dest => dest.Turn, opt => opt.MapFrom(src => src.turn))
                .ForMember(dest => dest.RiskScore, opt => opt.MapFrom(src => src.riskScore))
                .ForMember(dest => dest.SeverityDegree, opt => opt.MapFrom(src => src.severityDegree))
                .ForMember(dest => dest.PhqFinal, opt => opt.MapFrom(src => src.phqFinal))
                .ForMember(dest => dest.VoiceScore, opt => opt.MapFrom(src => src.voiceScore))
                .ForMember(dest => dest.TextScore, opt => opt.MapFrom(src => src.textScore))
                .ForMember(dest => dest.TotalTurns, opt => opt.MapFrom(src => src.totalTurns));
        }
    }
}