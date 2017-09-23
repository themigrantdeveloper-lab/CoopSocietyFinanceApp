using CorpSctyApp.App.DTOs.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.App.DTOs.InstitutionManagement
{
    public class InstitutionObject : BaseDataObjectAlias
    {
        [DisplayName("Institution Name")]
        public string InstitutionName { get; set; }

        //External

        //Mapping Entity
    }
}
