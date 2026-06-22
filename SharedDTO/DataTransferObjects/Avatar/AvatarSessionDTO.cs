using DomainLayer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedDTO.DataTransferObjects.Avatar
{
    public class AvatarSessionDTO
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public DateTime StartDate { get; set; }
        public SessionStatus Status { get; set; } // (Active, Completed)
        public string? InitialMessage { get; set; } = "Hello, I'm Ellie. I'm here to listen. How are you feeling today?";
    }
}
