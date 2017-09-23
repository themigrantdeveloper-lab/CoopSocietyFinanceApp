using CorpSctyApp.Domain.ContributionManagement;
using Domain.SeedWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.Domain._DomainContracts
{

    public interface IContributionPackageRepository : IRepository<ContributionPackage>
    {

    }

    public interface IContributionPackageCostRepository : IRepository<ContributionPackageCost>
    {

    }
    public interface IContributionPackageCategoryRepository : IRepository<ContributionPackageCategory>
    {

    }
    public interface IFiscalYearRepository : IRepository<FiscalYear>
    {

    }
    public interface IMemberContributionRepository : IRepository<MemberContribution>
    {

    }
    public interface IMemberContributionPaymentRepository : IRepository<MemberContributionPayment>
    {

    }
    public interface IPeriodicContributionRepository : IRepository<PeriodicContribution>
    {

    }
}
