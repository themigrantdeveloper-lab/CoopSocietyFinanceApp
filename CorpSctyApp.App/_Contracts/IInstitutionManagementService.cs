using CorpSctyApp.App.DTOs.InstitutionManagement;
using CorpSctyApp.Domain.InstitutionManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.App._Contracts
{
    public interface IInstitutionManagementService
    {

        //Department Service
        Task<Guid> GetDepartmentId(string argname);
        Task<Department> GetDepartment(Guid departmentId);
        Task<IList<Department>> GetDepartments();
        Task<Guid> CreateDepartmentAsync(DepartmentObject obj);
        Task<string> UpdateDepartmentAsync(DepartmentObject obj);
        Task<bool> RemoveDepartmentAsync(Guid departmentId);

        //Institution Service
        Task<Guid> GetInstitutionId(string argname);
        Task<Institution> GetInstitution(Guid institutionId);
        Task<IList<Institution>> GetInstitutions();
        Task<Guid> CreateInstitutionAsync(InstitutionObject obj);
        Task<string> UpdateInstitutionAsync(InstitutionObject obj);
        Task<bool> RemoveInstitutionAsync(Guid institutionId);

    }
}
