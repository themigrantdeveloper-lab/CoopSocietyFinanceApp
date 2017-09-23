using CorpSctyApp.Domain.CSMemberManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CorpSctyApp.Domain.Common
{
    public class MessageSender : BaseEntityAlias
    {
        public DateTime DateSent { get; set; }

        //Entity Mapping
        public Guid AccountId { get; set; }
        public virtual Account Account { get; set; }
    }
}
