using Domain.SeedWork;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.Domain.Common
{
    public class BaseEntityAlias : BaseEntity
    {

        public double AliasIndex { get; set; }
        public string Alias { get; set; }

        public string FullAlias { get; set; }
        
    }
}
