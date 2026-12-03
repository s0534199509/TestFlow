using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Entities
{
    public enum EStatus {Passed,Failed,Blocked,Untested }
    public class TestCaseResults
    {
        public int Id { get; set; }
        public int TestRunId { get; set; }
        public int TestCaseId { get; set; }
        public EStatus Status { get; set; }
        public int ExecutedById { get; set; }
        public DateTime ExecutedAt { get; set; }
        [MaxLength(1000)]
        public string Comment { get; set; }
    }
}
