using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedDTO.DataTransferObjects.Avatar
{
    public class CreateSessionRequestDTO
    {
        public int PatientId { get; set; }
        public string Title { get; set; } = "New Robot Session";
    }
}