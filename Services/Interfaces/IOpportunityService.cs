using MiniCrm.Models;
using System;
using System.Collections.Generic;

namespace MiniCrm.Services.Interfaces
{
    public interface IOpportunityService
    {
        void AddOpportunity(Opportunity opportunity);
        List<Opportunity> ListAllOpportunitiesForCustomer(Guid customerId);
        bool ChangeOpportunityStatus(Guid opportunityId, OpportunityStatus newStatus);

        List<OpportunityStatus> GetAvailableStatuses();
    }
}
