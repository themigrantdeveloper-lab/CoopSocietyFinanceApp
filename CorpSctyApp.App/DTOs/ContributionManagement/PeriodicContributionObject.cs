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
    public class PeriodicContributionObject : BaseDataObjectAlias
    {
        [DisplayName("Date Started")]
        public DateTime DateStarted { get; set; }

        [DisplayName("Date Ended")]
        public DateTime? DateCompleted { get; set; }

        [DisplayName("Current Status")]
        public ContributionStatus ContributionStatus { get; set; }
        public bool IsCurrent { get; set; }

        //Entity Mapping
        public Guid ContributionPackageId { get; set; }
        public Guid? FiscalYearId { get; set; }
    }
}
