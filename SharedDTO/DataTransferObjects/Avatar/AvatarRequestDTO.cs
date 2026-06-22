using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedDTO.DataTransferObjects.Avatar
{
    public class AvatarRequestDTO
    {
        [Required]
        public int SessionId { get; set; }

        // شيل الـ [Required] عشان إيلي تبدأ هي الكلام في الأول
        public IFormFile? VoiceFile { get; set; }
    }
}
