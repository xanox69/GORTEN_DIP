using System;

namespace GORTEN.Models
{
    public class Contract
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string TenderName { get; set; }
        public decimal Amount { get; set; }
        public DateTime? ConclusionDate { get; set; }
        public DateTime? ExecutionDeadline { get; set; }
        public DateTime? SubmissionDate { get; set; }
        public string LossReason { get; set; }
        public string Status { get; set; }
        public string Link { get; set; }
        public string ExecutionStatus { get; set; }
    }
}
