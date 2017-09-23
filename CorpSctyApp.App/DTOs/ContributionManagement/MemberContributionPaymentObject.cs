using CorpSctyApp.App.DTOs.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.App.DTOs.ContributionManagement
{
    public class MemberContributionPaymentObject : BaseDataObjectAlias
    {

        [DisplayName("Payment Code")]
        public string PaymentCode { get; set; }

        [DisplayName("Amount Paid")]
        public decimal Amount { get; set; }

        [DisplayName("Date Paid")]
        public DateTime? DatePaid { get; set; }
        //public DateTime DateLogged { get; set; }

        //Entity Mapping
        [DisplayName("Subscriptions")]
        public Guid MemberContributionId { get; set; }

        [DisplayName("Subscriber")]
        public Guid AccountId { get; set; }

    }
}
