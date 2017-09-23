using CorpSctyApp.Domain._DomainContracts;
using CorpSctyApp.Domain.CSMemberManagement;
using Infrastructure.SeedWork;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.Infrastructure.Repositories
{
    public class AccountRepository : BaseRepository<Account>, IAccountRepository
    {
        public AccountRepository(DbContext context)
            : base(context)
        {

        }
    }
    public class BankInfoRepository : BaseRepository<BankInfo>, IBankInfoRepository
    {
        public BankInfoRepository(DbContext context)
            : base(context)
        {

        }
    }
    public class CSMemberRepository : BaseRepository<CSMember>, ICSMemberRepository
    {
        public CSMemberRepository(DbContext context)
            : base(context)
        {

        }
    }
}
