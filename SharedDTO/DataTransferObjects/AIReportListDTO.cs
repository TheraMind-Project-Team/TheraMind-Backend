using System;
using System.Collections.Generic;
using System.Text;

namespace SharedDTO.DataTransferObjects
{
    public class AIReportListDTO
    {
        public int Id { get; set; }

        public string Severity { get; set; } = string.Empty;

        public decimal RiskScore { get; set; }

        public DateTime CreatedAt { get; set; }
    }

}
