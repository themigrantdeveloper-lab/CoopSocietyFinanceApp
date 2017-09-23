using CorpSctyApp.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CorpSctyApp.Domain.ContributionManagement
{
    public class ContributionPackageCost : BaseEntityAlias
    {

        public decimal Fee { get; set; }
        public PaymentType PaymentType { get; set; }
        public DateTime DateImplemented { get; set; }
        public bool IsCurrent { get; set; }

        //Entity Mapping
        public Guid ContributionPackageId { get; set; }
        public virtual ContributionPackage ContributionPackage { get; set; }
    }
}
