using CorpSctyApp.App.DTOs.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.App.DTOs.ContributionManagement
{
    public class FiscalYearObject : BaseDataObjectAlias
    {
        [Display(Name = "Year Name")]
        public string YearName { get; set; }
        [Display(Name = "Year Started")]
        public DateTime DateStarted { get; set; }
        [Display(Name = "Year Ended")]
        public DateTime? DateEnded { get; set; }
        public bool IsCurrent { get; set; }

        //Entity Mapping
    }
}
