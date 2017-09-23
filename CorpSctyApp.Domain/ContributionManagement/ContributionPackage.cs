using CorpSctyApp.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CorpSctyApp.Domain.ContributionManagement
{
    public class ContributionPackage : BaseEntityAlias
    {
        public DateTime? DateStarted { get; set; }
        public string PackageName { get; set; }
        public bool IsDiscontinued { get; set; }
        public decimal TimePeriod { get; set; }
        public TimePeriodType TimePeriodType { get; set; }


        //Entity Mapping
        public Guid ContributionPackageCategoryId { get; set; }
        public virtual ContributionPackageCategory ContributionPackageCategory { get; set; }
        public Guid? FiscalYearId { get; set; }
        public virtual FiscalYear FiscalYear { get; set; }
        public virtual ICollection<PeriodicContribution> PeriodicContributions { get; set; }
        public virtual ICollection<ContributionPackageCost> ContributionPackageCosts { get; set; }

        //Other
        public double CSMemberCount
        {
            get
            {
                var _total = 0;
                if (this.PeriodicContributions != null && this.PeriodicContributions.Count > 0)
                {
                    if (this.PeriodicContributions.SelectMany(x=>x.MemberContributions) != null)
                    {
                        return this.PeriodicContributions.SelectMany(x => x.MemberContributions).Count();
                    }
                    return _total;
                }
                return _total;
            }
        }
        public decimal CurrentFee
        {
            get
            {
                if (this.ContributionPackageCosts != null && this.ContributionPackageCosts.Count > 0)
                {
                    return this.ContributionPackageCosts.Where(x => x.IsCurrent == true).FirstOrDefault().Fee;
                }
                return 0;
            }
        }
        public PaymentType CurrentPaymentType
        {
            get
            {
                if (this.ContributionPackageCosts != null && this.ContributionPackageCosts.Count > 0)
                {
                    return this.ContributionPackageCosts.Where(x => x.IsCurrent == true).FirstOrDefault().PaymentType;
                }
                return (PaymentType)1;
            }
        }
    }
}
