using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TestFlow
{
    internal class TestSuites
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public Projects? Project { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }
    }
}
