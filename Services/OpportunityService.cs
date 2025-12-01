using MiniCrm.Models;
using MiniCrm.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MiniCrm.Services
{
    public class OpportunityService : IOpportunityService
    {
        private readonly List<Opportunity> _opportunities = new();

        public void AddOpportunity(Opportunity opportunity)
        {
            if (opportunity == null) throw new ArgumentNullException(nameof(opportunity));
            _opportunities.Add(opportunity);
        }

        public List<Opportunity> ListAllOpportunitiesForCustomer(Guid customerId)
        {
            return _opportunities.Where(o => o.CustomerId == customerId).ToList();
        }

        public bool ChangeOpportunityStatus(Guid opportunityId, OpportunityStatus newStatus)
        {
            var opp = _opportunities.FirstOrDefault(o => o.Id == opportunityId);
            if (opp == null) return false;
            opp.Status = newStatus;
            return true;
        }

        public List<OpportunityStatus> GetAvailableStatuses()
        {
            return Enum.GetValues(typeof(OpportunityStatus)).Cast<OpportunityStatus>().ToList();
        }
    }
}
