using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.App.DTOs.Common
{
    public class PassportPhotoObject : BaseDataObjectAlias
    {
        [DisplayName("Photo File")]
        public string Photo { get; set; }
    }
}
