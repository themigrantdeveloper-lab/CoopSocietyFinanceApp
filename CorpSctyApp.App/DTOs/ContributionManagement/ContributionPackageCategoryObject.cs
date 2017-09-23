using CorpSctyApp.App.DTOs.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.App.DTOs.ContributionManagement
{
    public class ContributionPackageCategoryObject : BaseDataObjectAlias
    {
        [DisplayName("Name")]
        public string CategoryName { get; set; }
    }
}
