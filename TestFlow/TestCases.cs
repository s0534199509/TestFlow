using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TestFlow
{
    internal class TestCases
    {
        public int Id { get; set; }
        public int TestSuiteId { get; set; }
        [Required]
        [MaxLength(150)]
        public string Title { get; set; }
        [MaxLength(1000)]
        public string? Description { get; set; }
        public string[] PreConditions { get; set; } = Array.Empty<string>();
        public string[] Steps { get; set; } = Array.Empty<string>();
        [Required]
        [MaxLength(1000)]
        public string ExpectedResult { get; set; }
        public int CreatedById { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
