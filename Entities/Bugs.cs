using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Entities
{
    public enum EStatusBug { Open,InProgress,Fixed,Closed,ReOpened}
    public enum ESeverity { Minor,Major,Critical,Blocker}
    public class Bugs
    {
        public int Id { get; set; }
        public int TestCaseResultId { get; set; }
        [Required]
        [MaxLength(150)]
        public string Title { get; set; }
        [MaxLength(1000)]
        public string? Description { get; set; }
        public EStatusBug Status { get; set; }
        public ESeverity Severity { get; set; }
        public int AssignedToId { get; set; }
        public DateTime CreatedAt { get; set; }


    }
}
