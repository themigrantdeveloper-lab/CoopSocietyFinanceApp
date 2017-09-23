using CorpSctyApp.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CorpSctyApp.Domain.ContributionManagement
{
    public class ContributionPackageCategory : BaseEntityAlias
    {
        public string CategoryName { get; set; }

        //Entity Mapping
        public virtual ICollection<ContributionPackage> ContributionPackages { get; set; }
    }
}
