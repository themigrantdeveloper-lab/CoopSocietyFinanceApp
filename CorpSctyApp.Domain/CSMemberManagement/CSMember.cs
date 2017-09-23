using CorpSctyApp.Domain.Common;
using CorpSctyApp.Domain.ContributionManagement;
using CorpSctyApp.Domain.InstitutionManagement;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.Domain.CSMemberManagement
{
    public class CSMember : BaseEntityAlias
    {
        public Title Title { get; set; }
        public string FirstName { get; set; }

        public string MiddleName { get; set; }
        public string Surname { get; set; }
        public Gender Gender { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Designation { get; set; }
        public string GradeLevel { get; set; }

        //Other
        public string FullName
        {
            get
            {
                if (!String.IsNullOrEmpty(this.MiddleName))
                {
                    return String.Format("{0} {1} {2} {3}", this.Title, this.FirstName, this.MiddleName, this.Surname);
                }
                return String.Format("{0} {1} {2}", this.Title, this.FirstName, this.Surname);
            }
        }
        public bool HasPhoto {
            get
            {
                if (this.PassportPhoto != null)
                {
                    if (!String.IsNullOrEmpty(this.PassportPhoto.Photo))
                    {
                        return true;
                    }
                    return false;
                }
                return false;
            }
        }
        public string DepartmentInformation
        {
            get
            {
                if (this.Department != null)
                {
                    return String.Format("{0}, {1}", this.Department.DepartmentName, this.Department.Institution.InstitutionName);
                }
                return "Not Stated";
            }
        }

        //Entity Mapping
        public Guid AccountId { get; set; }
        public virtual Account Account { get; set; }
        public Guid? DepartmentId { get; set; }
        public virtual Department Department { get; set; }
        public Guid? FiscalYearId { get; set; }
        public virtual FiscalYear FiscalYear { get; set; }
        public Guid? PassportPhotoId { get; set; }
        public virtual PassportPhoto PassportPhoto { get; set; }

    }
}
