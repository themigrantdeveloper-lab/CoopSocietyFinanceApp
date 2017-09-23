using CorpSctyApp.Domain.Common;
using CorpSctyApp.Domain.CSMemberManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.Domain.ContributionManagement
{
    public class FiscalYear : BaseEntityAlias
    {
        public string YearName { get; set; }
        public DateTime DateStarted { get; set; }
        public DateTime? DateEnded { get; set; }
        public bool IsCurrent { get; set; }

        //Entity Mapping
        public virtual ICollection<PeriodicContribution> PeriodicContributions { get; set; }
        public virtual ICollection<ContributionPackage> ContributionPackages { get; set; }
        public virtual ICollection<CSMember> CSMembers { get; set; }
    }
}
