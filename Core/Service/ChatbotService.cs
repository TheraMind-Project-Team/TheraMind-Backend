using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Models;
using ServiceAbstraction;
using SharedDTO.DataTransferObjects;
using SharedDTO.DataTransferObjects.Chatbot;

namespace Service
{
    public class ChatbotService : IChatbotService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ChatbotService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // =========================
        // GET BY PATIENT
        // =========================
        public async Task<IEnumerable<ChatbotDTO>> GetByPatientIdAsync(int patientId)
        {
            var chats = await _unitOfWork.Repository<Chatbot>()
                .FindAsync(c => c.PatientId == patientId);

            return _mapper.Map<IEnumerable<ChatbotDTO>>(chats);
        }

        //  GET BY ID
 
        public async Task<ChatbotDTO?> GetByIdAsync(int id)
        {
            var chat = await _unitOfWork.Repository<Chatbot>()
                .GetByIdAsync(id);

            return chat == null
                ? null
                : _mapper.Map<ChatbotDTO>(chat);
        }

        // =========================
        //  CREATE CHAT
        // =========================
        public async Task<int> CreateAsync(CreateChatbotDTO dto)
        {
            var chat = _mapper.Map<Chatbot>(dto);

            chat.CreatedAt = DateTime.UtcNow;

            await _unitOfWork.Repository<Chatbot>()
                .AddAsync(chat);

            await _unitOfWork.SaveChangesAsync();

            return chat.Id;
        }

        // =========================
        //  UPDATE CHAT
        // =========================
        public async Task<bool> UpdateAsync(int id, UpdateChatbotDTO dto)
        {
            var repo = _unitOfWork.Repository<Chatbot>();

            var chat = await repo.GetByIdAsync(id);

            if (chat == null)
                return false;

            chat.Title = dto.Title;

            repo.Update(chat);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        // =========================
        //  DELETE CHAT
        // =========================
        public async Task<bool> DeleteAsync(int id)
        {
            var repo = _unitOfWork.Repository<Chatbot>();

            var chat = await repo.GetByIdAsync(id);

            if (chat == null)
                return false;

            repo.Delete(chat);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}