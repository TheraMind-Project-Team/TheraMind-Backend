using System;
using System.Collections.Generic;
using System.Text;

namespace SharedDTO.DataTransferObjects
{
   public class DoctorSearchDTO
    {
        public int Id { get; set; } // Value Member
        public string FullName { get; set; } = null!; // Display Member
        public string Specialty { get; set; }=null!;
        public string? PhotoURL { get; set; }
    }
}
