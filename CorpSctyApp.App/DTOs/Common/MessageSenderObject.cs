using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.App.DTOs.Common
{
    public class MessageSenderObject: BaseDataObjectAlias
    {

        [DisplayName("Date Sent")]
        public DateTime DateSent { get; set; }

        //Entity Mapping
        [DisplayName("Sender")]
        public Guid AccountId { get; set; }
    }
}
