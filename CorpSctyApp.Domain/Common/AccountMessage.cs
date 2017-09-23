using CorpSctyApp.Domain.CSMemberManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CorpSctyApp.Domain.Common
{
    public class AccountMessage : BaseEntityAlias
    {
        public DateTime DateAdded { get; set; }
        public bool ForAdmin { get; set; }
        public bool IsSentByAdmin { get; set; }
        public bool IsTrashed { get; set; }

        //Entity Mapping
        public Guid? MessageSenderId { get; set; }
        public virtual MessageSender MessageSender { get; set; }
        public Guid? MessageRecepientId { get; set; }
        public virtual MessageRecepient MessageRecepient { get; set; }
        public Guid PlatformMessageId { get; set; }
        public virtual PlatformMessage PlatformMessage { get; set; }
    }
}
