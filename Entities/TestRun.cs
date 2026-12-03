using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Entities
{
    public enum EStatusRun { Planned,InProgress,Completed}
    public class TestRun
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        [Required]
        [MaxLength(150)]
        public string Name { get; set; }
        public EStatusRun Status { get; set; }
        public int AssignedToId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
