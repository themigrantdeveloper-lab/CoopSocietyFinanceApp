using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.App.DTOs.Common
{
    public class MessageRecepientObject: BaseDataObjectAlias
    {

        [DisplayName("Date Received")]
        public DateTime DateRecieved { get; set; }

        //Entity Mapping

        [DisplayName("Recepient")]
        public Guid AccountId { get; set; }
    }
}
