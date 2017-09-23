using CorpSctyApp.App.DTOs.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.App.DTOs.InstitutionManagement
{
    public class DepartmentObject : BaseDataObjectAlias
    {
        [DisplayName("Department Name")]
        public string DepartmentName { get; set; }

        //Entity Mapping
        [DisplayName("Institution")]
        public Guid InstitutionId { get; set; }
    }
}
