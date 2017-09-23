using CorpSctyApp.App.DTOs.Common;
using CorpSctyApp.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.App.DTOs.ContributionManagement
{
    public class MemberContributionObject : BaseDataObjectAlias
    {

        public string ContributionCode { get; set; }

        [DisplayName("Date Started")]
        public DateTime DateStarted { get; set; }

        [DisplayName("Date Completed")]
        public DateTime? DateCompleted { get; set; }

        [DisplayName("Current Status")]
        public ContributionStatus ContributionStatus { get; set; }
        public decimal Deposit { get; set; }
        public bool HasDeposit
        {
            get
            {
                if (this.Deposit > 0)
                {
                    return true;
                }
                return false;
            }
        }

        //Entity Mapping

        [DisplayName("Subscriber")]
        public Guid AccountId { get; set; }

        [DisplayName("Contribution Plan")]
        public Guid PeriodicContributionId { get; set; }

        [DisplayName("Contribution Plan Type")]
        public Guid ContributionPackageCategoryId { get; set; }

    }
}
