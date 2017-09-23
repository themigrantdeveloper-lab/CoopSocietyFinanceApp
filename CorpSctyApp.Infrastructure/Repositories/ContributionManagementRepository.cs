using CorpSctyApp.Domain._DomainContracts;
using CorpSctyApp.Domain.ContributionManagement;
using Infrastructure.SeedWork;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.Infrastructure.Repositories
{
    public class ContributionPackageRepository : BaseRepository<ContributionPackage>, IContributionPackageRepository
    {
        public ContributionPackageRepository(DbContext context)
            : base(context)
        {

        }
    }
    public class ContributionPackageCategoryRepository : BaseRepository<ContributionPackageCategory>, IContributionPackageCategoryRepository
    {
        public ContributionPackageCategoryRepository(DbContext context)
            : base(context)
        {

        }
    }
    public class ContributionPackageCostRepository : BaseRepository<ContributionPackageCost>, IContributionPackageCostRepository
    {
        public ContributionPackageCostRepository(DbContext context)
            : base(context)
        {

        }
    }
    public class FiscalYearRepository : BaseRepository<FiscalYear>, IFiscalYearRepository
    {
        public FiscalYearRepository(DbContext context)
            : base(context)
        {

        }
    }
    public class MemberContributionRepository : BaseRepository<MemberContribution>, IMemberContributionRepository
    {
        public MemberContributionRepository(DbContext context)
            : base(context)
        {

        }
    }
    public class MemberContributionPaymentRepository : BaseRepository<MemberContributionPayment>, IMemberContributionPaymentRepository
    {
        public MemberContributionPaymentRepository(DbContext context)
            : base(context)
        {

        }
    }
    public class PeriodicContributionRepository : BaseRepository<PeriodicContribution>, IPeriodicContributionRepository
    {
        public PeriodicContributionRepository(DbContext context)
            : base(context)
        {

        }
    }
}
