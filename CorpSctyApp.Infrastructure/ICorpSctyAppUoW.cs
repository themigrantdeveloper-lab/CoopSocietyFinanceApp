using CorpSctyApp.Domain._DomainContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.Infrastructure
{

    public interface ICorpSctyAppUoW
    {
        //Common
        IAccountMessageRepository AccountMessages { get; }
        IMessageRecepientRepository MessageRecepients { get; }
        IMessageSenderRepository MessageSenders { get; }
        IPassportPhotoRepository PassportPhotos { get; }
        IPlatformMessageRepository PlatformMessages { get; }
        IPlatformNotificationRepository PlatformNotifications { get; }


        //ContributionManagement
        IContributionPackageRepository ContributionPackages { get; }
        IContributionPackageCategoryRepository ContributionPackageCategorys { get; }
        IContributionPackageCostRepository ContributionPackageCosts { get; }
        IFiscalYearRepository FiscalYears { get; }
        IMemberContributionRepository MemberContributions { get; }
        IMemberContributionPaymentRepository MemberContributionPayments { get; }
        IPeriodicContributionRepository PeriodicContributions { get; }

        //CSMemberManagement
        IAccountRepository Accounts { get; }
        IBankInfoRepository BankInfos { get; }
        ICSMemberRepository CSMembers { get; }


        //InstitutionManagement
        IDepartmentRepository Departments { get; }
        IInstitutionRepository Institutions { get; }

    }
}
