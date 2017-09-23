using CorpSctyApp.App.DTOs.CSMemberManagement;
using CorpSctyApp.Domain.CSMemberManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.App._Contracts
{
    public interface ICSMemberManagementService
    {

        //Account Service
        Task<Guid> GetAccountId(string argname);
        Task<Account> GetAccount(Guid accountId);
        Task<IList<Account>> GetAccounts();
        Task<Account> CreateAccountAsync(AccountObject obj);
        Task<bool> UpdateAccountAsync(AccountObject obj);
        Task<bool> ToggleAccountActivationAsync(Guid accountId);
        Task<bool> ConfirmAccountAsync(Guid accountId);
        Task<bool> RemoveAccountAsync(Guid accountId);


        //BankInfo Service
        Task<Guid> GetBankInfoId(string argname);
        Task<BankInfo> GetBankInfo(Guid bankinfoId);
        Task<IList<BankInfo>> GetBankInfos();
        Task<Guid> CreateBankInfoAsync(BankInfoObject obj);
        Task<bool> UpdateBankInfoAsync(BankInfoObject obj);
        Task<bool> RemoveBankInfoAsync(Guid bankinfoId);

        //CSMember Service
        Task<Guid> GetCSMemberId(string argname);
        Task<string> GetCSMemberAliasByAccountd(Guid accountId);
        Task<string> GetCSMemberAliasByBankInfoId(Guid bankinfoId);
        Task<string> GetCSMemberAliasByPassportPhotoId(Guid passportphotoId);
        Task<CSMember> GetCSMember(Guid csmemberId);
        Task<CSMember> GetCSMemberByAccountId(Guid accountId);
        Task<CSMember> GetCSMemberByPassportPhotoId(Guid passportphotoId);
        Task<IList<CSMember>> GetCSMembers();
        Task<string> CreateCSMemberAsync(CSMemberObject obj);
        Task<string> UpdateCSMemberAsync(CSMemberObject obj);
        Task<bool> RemoveCSMemberAsync(Guid csmemberId);

    }
}
