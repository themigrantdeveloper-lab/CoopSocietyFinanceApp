using CorpSctyApp.Domain.CSMemberManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CorpSctyApp.Domain.Common
{
    public class MessageRecepient: BaseEntityAlias
    {
        public DateTime DateRecieved { get; set; }

        //Entity Mapping
        public Guid AccountId { get; set; }
        public virtual Account Account { get; set; }
    }
}
