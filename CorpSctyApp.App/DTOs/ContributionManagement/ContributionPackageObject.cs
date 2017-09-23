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
    public class ContributionPackageObject : BaseDataObjectAlias
    {
        [DisplayName("Plan Name")]
        public string PackageName { get; set; }
        public bool IsDiscontinued { get; set; }

        [DisplayName("Time Duration")]
        public decimal TimePeriod { get; set; }

        [DisplayName("Days/Weeks/Months/Years")]
        public TimePeriodType TimePeriodType { get; set; }

        //External

        [DisplayName("Fee/Cost")]
        public decimal Fee { get; set; }

        [DisplayName("Payment Type")]
        public PaymentType PaymentType { get; set; }

        //Entity Mapping
        [DisplayName("Contribution Plan Type")]
        public Guid ContributionPackageCategoryId { get; set; }

        [DisplayName("Fiscal Year")]
        public Guid? FiscalYearId { get; set; }
    }
}
