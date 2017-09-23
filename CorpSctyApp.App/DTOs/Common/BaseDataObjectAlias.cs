using Application.SeedWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.App.DTOs.Common
{
    public abstract class BaseDataObjectAlias : BaseDataObject
    {
        public double AliasIndex { get; set; }
        public string Alias { get; set; }
        public string FullAlias
        {
            get
            {
                return String.Format("{0}{1}", this.Alias, this.AliasIndex);
            }
        }
        public bool IsFromIndex { get; set; }
    }
}
