using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.App.DTOs.Common
{
    public class AccountMessageObject: BaseDataObjectAlias
    {

        [DisplayName("Date Sent")]
        public DateTime DateAdded { get; set; }
        public bool ForAdmin { get; set; }
        public bool IsSentByAdmin { get; set; }
        public bool IsTrashed { get; set; }

        //Entity Mapping

        [DisplayName("Sender")]
        public Guid? MessageSenderId { get; set; }

        [DisplayName("Recepient")]
        public Guid? MessageRecepientId { get; set; }

        [DisplayName("Message")]
        public Guid PlatformMessageId { get; set; }

        //External
        public Guid CheckId { get; set; }
    }
}
