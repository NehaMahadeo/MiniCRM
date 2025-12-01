using System;

namespace MiniCrm.Models
{
    public class Opportunity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid CustomerId { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public OpportunityStatus Status { get; set; } = OpportunityStatus.New;
    }
}
