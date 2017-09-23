using CorpSctyApp.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace CorpSctyApp.App.DTOs.Common
{
    public class PlatformMessageObject:BaseDataObjectAlias
    {
        public string Code { get; set; }
        public string Title { get; set; }
        [AllowHtml]
        public string Content { get; set; }

        [DisplayName("Message Type")]
        public MessageType MessageType { get; set; }

        public bool IsRead { get; set; }

        [DisplayName("Send to all Subscribers")]
        public bool IsBroadcast { get; set; }

        [DisplayName("Send Administrator")]
        public bool ForAdmin { get; set; }

        //Entity Mapping

        [DisplayName("Recepients")]
        public Guid[] MessageRecepients { get; set; }


        [DisplayName("Sender")]
        public Guid? MessageSenderId { get; set; }

        //Validation
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (this.IsBroadcast != true && this.MessageRecepients.Count() < 0)
            {
                yield return new ValidationResult("Message must have recepients");
            }
        }

    }
}
