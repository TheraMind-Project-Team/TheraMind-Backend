using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SharedDTO.DataTransferObjects.Chatbot
{
    public class UpdateChatbotDTO
    {
        [Required]
        public string Title { get; set; } = null!;
    }
}
