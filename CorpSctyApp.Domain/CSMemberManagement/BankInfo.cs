using CorpSctyApp.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CorpSctyApp.Domain.CSMemberManagement
{
    public class BankInfo : BaseEntityAlias
    {
        public string BankName { get; set; }
        public string AccountName { get; set; }
        public string AccountNumber { get; set; }
    }
}
