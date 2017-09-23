using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.Domain.Common
{
    public class PlatformMessage : BaseEntityAlias
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public MessageType MessageType { get; set; }
        public bool IsRead { get; set; }

        //Entity Mapping
        public virtual ICollection<AccountMessage> AccountMessages { get; set; }
    }
}
