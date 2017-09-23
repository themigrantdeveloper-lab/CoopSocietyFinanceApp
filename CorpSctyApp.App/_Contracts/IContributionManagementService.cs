using CorpSctyApp.App.DTOs.ContributionManagement;
using CorpSctyApp.Domain.ContributionManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.App._Contracts
{
     public interface IContributionManagementService
    {

        //ContributionPackage Service
        Task<Guid> GetContributionPackageId(string argname);
        Task<ContributionPackage> GetContributionPackage(Guid contributionpackageId);
        Task<IList<ContributionPackage>> GetContributionPackages();
        Task<Guid> CreateContributionPackageAsync(ContributionPackageObject obj);
        Task<bool> UpdateContributionPackageAsync(ContributionPackageObject obj);
        Task<bool> RemoveContributionPackageAsync(Guid contributionpackageId);

        //ContributionPackageCategory Service
        Task<Guid> GetContributionPackageCategoryId(string argname);
        Task<ContributionPackageCategory> GetContributionPackageCategory(Guid contributionpackagecategoryId);
        Task<IList<ContributionPackageCategory>> GetContributionPackageCategorys();
        Task<Guid> CreateContributionPackageCategoryAsync(ContributionPackageCategoryObject obj);
        Task<bool> UpdateContributionPackageCategoryAsync(ContributionPackageCategoryObject obj);
        Task<bool> RemoveContributionPackageCategoryAsync(Guid contributionpackagecategoryId);

        //ContributionPackageCost Service
        Task<Guid> GetContributionPackageCostId(string argname);
        Task<ContributionPackageCost> GetContributionPackageCost(Guid contributionpackagecostId);
        Task<ContributionPackageCost> GetCurrentContributionPackageCostByContributionPackageId(Guid contributionpackagepackageId);
        Task<IList<ContributionPackageCost>> GetContributionPackageCosts();
        Task<string> CreateContributionPackageCostAsync(ContributionPackageCostObject obj);
        Task<bool> UpdateContributionPackageCostAsync(ContributionPackageCostObject obj);
        Task<bool> RemoveContributionPackageCostAsync(Guid contributionpackagecostId);



        //FiscalYear Service
        Task<Guid> GetFiscalYearId(string argname);
        Task<FiscalYear> GetFiscalYear(Guid fiscalyearId);
        Task<IList<FiscalYear>> GetFiscalYears();
        Task<FiscalYear> GetCurrentFiscalYear();
        Task<string> CreateFiscalYearAsync(FiscalYearObject obj);
        Task<string> UpdateFiscalYearAsync(FiscalYearObject obj);
        Task<bool> RemoveFiscalYearAsync(Guid fiscalyearId);

        //MemberContribution Service
        Task<Guid> GetMemberContributionId(string argname);
        Task<MemberContribution> GetMemberContribution(Guid membercontributionId);
        Task<MemberContribution> GetMostRecentMemberContributionByAccountId(Guid accountId);
        Task<IList<MemberContribution>> GetMemberContributionsByAccountId(Guid accountId);
        Task<IList<MemberContribution>> GetMemberContributionsByContributionPackageId(Guid contributionpackageId);
        Task<IList<MemberContribution>> GetMemberContributionsByFiscalYearId(Guid fiscalyearId);
        Task<IList<MemberContribution>> GetMemberContributions();
        Task<Guid> CreateMemberContributionAsync(MemberContributionObject obj);
        Task<bool> UpdateMemberContributionAsync(MemberContributionObject obj);
        Task<bool> RemoveMemberContributionAsync(Guid membercontributionId);

        //MemberContributionPayment Service
        Task<Guid> GetMemberContributionPaymentId(string argname);
        Task<MemberContributionPayment> GetMemberContributionPayment(Guid membercontributionpaymentId);
        Task<IList<MemberContributionPayment>> GetMemberContributionPaymentsByAccountId(Guid accountId);
        Task<IList<MemberContributionPayment>> GetMemberContributionPaymentsByFiscalYearId(Guid fiscalyearId);
        Task<decimal> GetMemberContributionPaymentsTotalAmountByFiscalYearId(Guid fiscalyearId);
        Task<IList<MemberContributionPayment>> GetMemberContributionPayments();
        Task<decimal> GetMemberContributionPaymentsTotalAmount();
        Task<Guid> CreateMemberContributionPaymentAsync(MemberContributionPaymentObject obj);
        Task<bool> UpdateMemberContributionPaymentAsync(MemberContributionPaymentObject obj);
        Task<bool> RemoveMemberContributionPaymentAsync(Guid membercontributionpaymentId);

        //PeriodicContribution Service
        Task<Guid> GetPeriodicContributionId(string argname);
        Task<PeriodicContribution> GetPeriodicContribution(Guid periodiccontributionId);
        Task<PeriodicContribution> GetPeriodicContributionByCurrentFiscalYearAndContributionPackageId(Guid contributionpackageId);
        Task<IList<PeriodicContribution>> GetCurrentPeriodicContributionsByContributionPackageCategoryId(Guid contributionpackagecategoryId);
        Task<IList<PeriodicContribution>> GetPeriodicContributions();
        Task<Guid> CreatePeriodicContributionAsync(PeriodicContributionObject obj);
        Task<bool> UpdatePeriodicContributionAsync(PeriodicContributionObject obj);
        Task<bool> RemovePeriodicContributionAsync(Guid periodiccontributionId);

    }
}
