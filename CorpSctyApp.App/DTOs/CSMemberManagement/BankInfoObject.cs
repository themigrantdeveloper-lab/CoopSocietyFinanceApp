using CorpSctyApp.App.DTOs.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.App.DTOs.CSMemberManagement
{
    public class BankInfoObject : BaseDataObjectAlias
    {
        [DisplayName("Bank Name")]
        public string BankName { get; set; }

        [DisplayName("Account Name")]
        public string AccountName { get; set; }


        [DisplayName("Account Number")]
        public string AccountNumber { get; set; }
    }
}
