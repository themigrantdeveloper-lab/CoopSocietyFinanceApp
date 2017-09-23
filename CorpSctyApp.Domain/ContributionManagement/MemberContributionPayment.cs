using CorpSctyApp.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CorpSctyApp.Domain.ContributionManagement
{
    public class MemberContributionPayment : BaseEntityAlias
    {
        public string PaymentCode { get; set; }
        public decimal Amount { get; set; }
        public DateTime? DatePaid { get; set; }
        public DateTime DateLogged { get; set; }

        //Entity Mapping
        public Guid MemberContributionId { get; set; }
        public virtual MemberContribution MemberContribution { get; set; }
    }
}
