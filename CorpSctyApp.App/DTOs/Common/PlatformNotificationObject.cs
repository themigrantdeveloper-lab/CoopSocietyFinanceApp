using CorpSctyApp.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.App.DTOs.Common
{
    public class PlatformNotificationObject : BaseDataObjectAlias
    {
        public DateTime DateAdded { get; set; }
        public string Description { get; set; }
        public NotificationType NotificationType { get; set; }
        public bool IsRead { get; set; }
    }
}
