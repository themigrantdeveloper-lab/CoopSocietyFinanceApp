using CorpSctyApp.App.DTOs.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.App.DTOs.CSMemberManagement
{
    public class AccountObject : BaseDataObjectAlias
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
                return "Inactive";
            }
        }

        //Entity Mapping
        public Guid BankInfoId { get; set; }
        public virtual BankInfoObject BankInfoData { get; set; }

        //External
        public string FirstName { get; set; }

        public string Surname { get; set; }
    }
}
