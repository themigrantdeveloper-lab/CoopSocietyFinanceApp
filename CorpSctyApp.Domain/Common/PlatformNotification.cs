using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.Domain.Common
{
    public class PlatformNotification : BaseEntityAlias
    {
        public DateTime DateAdded { get; set; }
        public string Description { get; set; }
        public NotificationType NotificationType { get; set; }
        public string Type
        {
            get
            {
                if ((int)this.NotificationType == 1)
                {
                    return "success";
                }
                if ((int)this.NotificationType == 2)
                {
                    return "warning";
                }
                if ((int)this.NotificationType == 3)
                {
                    return "danger";
                }
                return null;
            }
        }
        public string Action
        {
            get
            {
                if ((int)this.NotificationType == 1)
                {
                    return "New/Add";
                }
                if ((int)this.NotificationType == 2)
                {
                    return "Update";
                }
                if ((int)this.NotificationType == 3)
                {
                    return "Delete";
                }
                return null;
            }
        }
        public bool IsRead { get; set; }
        public string Duration
        {
            get
            {
                TimeSpan span = (DateTime.Now - this.DateAdded);
                string duration;

                if (span.Days > 30.42)
                {
                    duration = String.Format("{0} months ago",
                    span.Days / 30.42);
                }
                if (span.Days > 0)
                {
                    duration = String.Format("{0} days ago",
                    span.Days);
                }
                else if (span.Hours > 0)
                {
                    duration = String.Format("{0} hours ago",
                    span.Hours);
                }
                else if (span.Minutes > 0)
                {
                    duration = String.Format("{0} minutes ago",
                    span.Minutes);
                }
                else
                {
                    duration = String.Format("{0} seconds ago",
                    span.Seconds);
                }
                return duration;
            }
        }

    }
}
