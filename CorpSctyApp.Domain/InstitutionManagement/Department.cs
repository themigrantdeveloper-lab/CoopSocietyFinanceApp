using CorpSctyApp.Domain.Common;
using CorpSctyApp.Domain.CSMemberManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CorpSctyApp.Domain.InstitutionManagement
{
    public class Department : BaseEntityAlias
    {
        public string DepartmentName { get; set; }

        //Entity Mapping
        public Guid InstitutionId { get; set; }
        public virtual Institution Institution { get; set; }
        public virtual ICollection<CSMember> CSMembers { get; set; }
    }
}
