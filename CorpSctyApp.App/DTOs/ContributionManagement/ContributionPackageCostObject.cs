using CorpSctyApp.App.DTOs.Common;
using CorpSctyApp.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.App.DTOs.ContributionManagement
{
    public class ContributionPackageCostObject : BaseDataObjectAlias
    {


        [DisplayName("Fee/Cost")]
        public decimal Fee { get; set; }
        
        [DisplayName("Payment Type")]
        public PaymentType PaymentType { get; set; }
            
        [DisplayName("Date Implemented")]
        public DateTime DateImplemented { get; set; }
        public bool IsCurrent { get; set; }

        //Entity Mapping
        [DisplayName("Contrbution Plan")]
        public Guid ContributionPackageId { get; set; }
    }
}
