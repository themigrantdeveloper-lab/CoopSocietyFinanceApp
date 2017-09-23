using CorpSctyApp.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.Domain.InstitutionManagement
{
    public class Institution : BaseEntityAlias
    {
        public string InstitutionName { get; set; }

        //Mapping Entity
        public virtual ICollection<Department> Departments { get; set; }

        //Additional
        public double CSMemberCount
        {
            get
            {
                if (this.Departments.Count > 0)
                {
                    this.Departments.SelectMany(c => c.CSMembers).Where(x => x.isDelete == false).Count();
                }
                return 0;
            }
        }
    }
}
