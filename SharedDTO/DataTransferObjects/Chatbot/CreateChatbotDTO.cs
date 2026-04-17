using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SharedDTO.DataTransferObjects.Chatbot
{
    public class CreateChatbotDTO
    {
        public string? Title { get; set; }  // ممكن تبقى null

        [Required]
        public int PatientId { get; set; }
    }
}
