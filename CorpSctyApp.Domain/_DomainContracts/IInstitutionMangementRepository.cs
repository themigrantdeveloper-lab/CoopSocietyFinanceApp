using CorpSctyApp.Domain.InstitutionManagement;
using Domain.SeedWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.Domain._DomainContracts
{

    public interface IInstitutionRepository : IRepository<Institution>
    {

    }
    public interface IDepartmentRepository : IRepository<Department>
    {

    }
}
