using System;
using System.Collections.Generic;
using System.Text;

namespace SharedDTO.DataTransferObjects
{
    public class PatientReportDTO
    {
        public string FullName { get; set; } = string.Empty;

        public string Gender { get; set; } = string.Empty;

        public int Age { get; set; }
    }
}
