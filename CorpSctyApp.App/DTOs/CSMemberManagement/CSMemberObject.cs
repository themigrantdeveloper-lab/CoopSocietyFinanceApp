using CorpSctyApp.App.DTOs.Auth;
using CorpSctyApp.App.DTOs.Common;
using CorpSctyApp.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.App.DTOs.CSMemberManagement
{
    public class CSMemberObject : BaseDataObjectAlias
    {
        public Title Title { get; set; }

        [DisplayName("First Name")]
        public string FirstName { get; set; }


        [DisplayName("Other Names")]
        public string MiddleName { get; set; }
        public string Surname { get; set; }
        public Gender Gender { get; set; }

        [DisplayName("Phone Number")]
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Designation { get; set; }

        [DisplayName("Grade Level")]
        public string GradeLevel { get; set; }

        //Entity Mapping
        public Guid AccountId { get; set; }
        public virtual AccountObject AccountData { get; set; }


        public Guid InstitutionId { get; set; }
        public Guid DepartmentId { get; set; }
        public Guid FiscalYearId { get; set; }
        public Guid PassportPhotoId { get; set; }

        //Auth

        public string CallBackUrl { get; set; }
    }
}
