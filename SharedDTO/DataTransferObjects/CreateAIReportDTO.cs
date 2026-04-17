using System;
using System.Collections.Generic;
using System.Text;

namespace SharedDTO.DataTransferObjects
{
    public class CreateAIReportDTO
    {
        public int SessionId { get; set; }
        public string Severity { get; set; } = string.Empty;
        public decimal RiskScore { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}
