using CorpSctyApp.Domain.Common;
using CorpSctyApp.Domain.ContributionManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CorpSctyApp.Domain.CSMemberManagement
{
    public class Account : BaseEntityAlias
    {
        public string AccountNo { get; set; }
        public DateTime? DateRegistered { get; set; }
        public bool IsActive { get; set; }
        public string Status
        {
            get
            {
                if (this.IsActive)
                {
                    return "Active";
                }
                return "Deactivated";
            }
        }

        //Entity Mapping
        public virtual CSMember CSMember { get; set; }
        public Guid BankInfoId { get; set; }
        public virtual BankInfo BankInfo { get; set; }
        public virtual ICollection<MemberContribution> MemberContributions { get; set; }
        public virtual ICollection<MessageSender> MessageSenders { get; set; } //Messages Sent By This Account
        public virtual ICollection<MessageRecepient> MessageRecepients { get; set; } //Messages Recieved By This Account
    }
}
