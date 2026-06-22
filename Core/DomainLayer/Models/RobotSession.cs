using DomainLayer.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DomainLayer.Models
{
   public class RobotSession : BaseEntity
    {
        public string? RecordPath { get; set; } = null!;
        public string? Title { get; set; } = null!; // session title
        public int PatientId { get; set; } // fk 
        public DateTime? StartedAt { get; set; }
        public DateTime? EndedAt { get; set; }
        public Patient Patient { get; set; } = null!; // naviagtion property

        public SessionStatus Status { get; set; } = SessionStatus.Active;

        public ICollection<RobotMessages> Messages { get; set; }
    = new List<RobotMessages>();

        //  Final Results 
        public double? Score { get; set; }

        public string? Severity { get; set; }

        public string? AiNote { get; set; }

    }
}
