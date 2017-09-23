using CorpSctyApp.Domain.CSMemberManagement;
using Domain.SeedWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.Domain._DomainContracts
{

    public interface IAccountRepository : IRepository<Account>
    {

    }
    public interface IBankInfoRepository : IRepository<BankInfo>
    {

    }
    public interface ICSMemberRepository : IRepository<CSMember>
    {

    }
}
