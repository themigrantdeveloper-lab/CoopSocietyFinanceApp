using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.Domain.Common
{
    public enum ContributionStatus
    {

        [Display(Name = "On-going")]
        Ongoing = 1,
        Completed = 2,
        Suspended = 3,
    }

    public enum Gender
    {
        Male = 1,
        Female = 2
    }


    public enum MaritalStatus
    {
        Single = 1,
        Married = 2,
        Divored = 3,
        Widowed = 4
    }
    public enum MessageType
    {
        [Display(Name = "Notification")]
        info = 0,
        [Display(Name = "Confirmation")]
        success = 1,
        [Display(Name = "Warning")]
        warning = 2
    }
    public enum NotificationType
    {
        [Display(Name = "Add")]
        success = 1,
        [Display(Name = "Modified")]
        warning = 2,
        [Display(Name = "Deleted")]
        danger = 2

    }

    public enum PaymentType
    {

        [Display(Name = "Per Day")]
        PerDay = 1,

        [Display(Name = "Per Week")]
        PerWeek = 7,

        [Display(Name = "Per Month")]
        PerMonth = 30
    }
    public enum StaffType
    {
        Academic = 1,
        [Display(Name = "Non-Academic")]
        NonAcademic = 2
    }

    public enum TimePeriodType
    {

        [Display(Name = "Day(s)")]
        Days = 0,

        [Display(Name = "Week(s)")]
        Weeks = 1,

        [Display(Name = "Month(s)")]
        Months = 2,

        [Display(Name = "Year(s)")]
        Years = 3
    }

    public enum Title
    {
        Mr = 1,
        Miss = 2,
        Mrs = 3,
        Ms = 4,
        [Display(Name = "Dr.")]
        Dr = 5,
        [Display(Name = "Professor")]
        Prof = 6
    }

}
