using CorpSctyApp.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CorpSctyApp.Domain.ContributionManagement
{
    public class PeriodicContribution : BaseEntityAlias
    {
        public DateTime DateStarted { get; set; }
        public DateTime? DateCompleted { get; set; }
        public ContributionStatus ContributionStatus { get; set; }
        public bool IsCurrent { get; set; }

        //Other
        public string ContributionInformation
        {
            get
            {
                if (this.ContributionPackage != null)
                {
                    if (this.ContributionPackage.ContributionPackageCategory != null)
                    {
                        return String.Format("{0}, {1}", this.ContributionPackage.PackageName, this.ContributionPackage.ContributionPackageCategory.CategoryName);

                    }
                    return String.Format("{0}, Type Unknown", this.ContributionPackage.PackageName);
                }
                return "Unknown";
            }
        }

        public int ActiveContributionCount
        {
            get
            {
                if (this.MemberContributions != null)
                {
                    if (this.MemberContributions.Count > 0)
                    {
                        return this.MemberContributions.Count;
                    }
                    return 0;
                }
                return 0;
            }
        }

        //Entity Mapping
        public Guid ContributionPackageId { get; set; }
        public virtual ContributionPackage ContributionPackage { get; set; }
        public Guid? FiscalYearId { get; set; }
        public virtual FiscalYear FiscalYear { get; set; }
        public virtual ICollection<MemberContribution> MemberContributions { get; set; }

    }
}
