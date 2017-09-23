using CorpSctyApp.App._Contracts;
using CorpSctyApp.App.DTOs.Common;
using CorpSctyApp.App.DTOs.CSMemberManagement;
using CorpSctyApp.App.Extensions;
using CorpSctyApp.App.Properties;
using CorpSctyApp.Domain.Common;
using CorpSctyApp.Domain.ContributionManagement;
using CorpSctyApp.Domain.CSMemberManagement;
using CorpSctyApp.Infrastructure;
using Domain.Seedwork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.App.ContractHandlers
{
    public class CSMemberManagementService : ICSMemberManagementService
    {

        #region Account Services

        public Task<Guid> GetAccountId(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entity = _uow.Accounts.GetAll().Where(x => x.FullAlias == argname).FirstOrDefault();

                            return entity.Id;

                        }
                        else
                        {
                            throw new InvalidOperationException(Resources.NonExistingObjectRetrievalError);
                        }
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            });
        }
        Task<int> GetAccountsCount(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entity = _uow.Accounts.GetAll().Where(x => x.FullAlias == argname);

                            return entity.Count();

                        }
                        else
                        {
                            throw new InvalidOperationException(Resources.NonExistingObjectRetrievalError);
                        }
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            });
        }
        public Task<Account> GetAccount(Guid accountId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (accountId != Guid.Empty)
                        {
                            var entity = _uow.Accounts.GetById(accountId);
                            return entity;

                        }
                        else
                        {
                            throw new InvalidOperationException(Resources.NonExistingObjectRetrievalError);
                        }
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            });
        }
        public Task<IList<Account>> GetAccounts()
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<Account> list = new List<Account>();
                        var entities = _uow.Accounts.GetAll().Where(bs => bs.isDelete == false);
                        foreach (var entity in entities)
                        {
                            list.Add(entity);
                        }
                        return list;
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            });
        }
        public Task<Account> CreateAccountAsync(AccountObject obj)
        {
            return Task.Run( async () =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (obj.Id == Guid.Empty)
                        {
                            obj.ModifiedDate = DateTime.Now;
                            obj.DateRegistered = DateTime.Now;
                            //
                            var _firstName = obj.FirstName.ToString();
                            var _firstNameChar = _firstName.Substring(0, 1).ToUpper();
                            //
                            var _surname = obj.Surname.ToString();
                            var _surnameChar = _surname.Substring(0, 1).ToUpper();
                            //
                            var __accountNo = IdentityGenerator.NewSequentialGuid().ToString().Substring(0, 12).ToUpper();
                            var _AccountNo = String.Format("{0}{1}{2}", _firstNameChar, _surnameChar, __accountNo);
                            obj.AccountNo = _AccountNo.Replace("-", "");

                            var entity = AutoMapper.Mapper.DynamicMap<AccountObject, Account>(obj);
                            entity.Id = IdentityGenerator.NewSequentialGuid();

                            entity.Alias = AliasFormater.FriendlyAlias(obj.AccountNo.ToString());
                            entity.AliasIndex = await GetAccountsCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();

                            BankInfoObject bankInfo = new BankInfoObject()
                            {
                                AccountNumber = obj.BankInfoData.AccountNumber,
                                AccountName = obj.BankInfoData.AccountName,
                                BankName = obj.BankInfoData.BankName
                            };

                            entity.BankInfoId = await CreateBankInfoAsync(bankInfo);
                            _uow.Accounts.Add(entity);
                            _uow.Commit();

                            return entity;
                        }
                        else
                        {
                            throw new InvalidOperationException(Resources.ExistingObjectError);
                        }
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            });
        }
        public Task<bool> UpdateAccountAsync(AccountObject obj)
        {

            return Task.Run( async () =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (obj.Id != Guid.Empty)
                        {
                            obj.ModifiedDate = DateTime.Now;
                            var entity = AutoMapper.Mapper.DynamicMap<AccountObject, Account>(obj);

                            entity.Alias = AliasFormater.FriendlyAlias(obj.AccountNo.ToString());
                            entity.AliasIndex = await GetAccountsCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();

                            _uow.Accounts.Update(entity);
                            _uow.Commit();

                            ////
                            PlatformNotificationObject notification = new PlatformNotificationObject()
                            {
                                Description = String.Format("Subscriber Account, {0} for Subscriber {1}, Updated", entity.AccountNo, entity.CSMember.FullName),
                                NotificationType = (NotificationType)2
                            };

                            await CreatePlatformNotificationAsync(notification);

                            return true;
                        }
                        else
                        {
                            throw new InvalidOperationException(Resources.NonExistingObjectError);
                        }




                    }
                }
                catch (Exception)
                {

                    throw;
                }
            });

        }
        public Task<bool> ToggleAccountActivationAsync(Guid accountId)
        {

            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (accountId != Guid.Empty)
                        {

                            var entity = _uow.Accounts.GetById(accountId);
                            if (entity != null)
                            {
                                entity.IsActive  = !entity.IsActive;
                                _uow.Accounts.Update(entity);
                                _uow.Commit();

                                return true;
                            }
                            else
                            {
                                throw new InvalidOperationException(Resources.NonExistingObjectDeleteError);
                            }

                        }
                        else
                        {
                            throw new InvalidOperationException(Resources.NonExistingObjectError);
                        }




                    }
                }
                catch (Exception)
                {

                    throw;
                }
            });

        }
        public Task<bool> ConfirmAccountAsync(Guid accountId)
        {

            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (accountId != Guid.Empty)
                        {

                            var entity = _uow.Accounts.GetById(accountId);
                            if (entity != null)
                            {
                                entity.IsActive = true;
                                _uow.Accounts.Update(entity);
                                _uow.Commit();

                                return true;
                            }
                            else
                            {
                                throw new InvalidOperationException(Resources.NonExistingObjectDeleteError);
                            }

                        }
                        else
                        {
                            throw new InvalidOperationException(Resources.NonExistingObjectError);
                        }




                    }
                }
                catch (Exception)
                {

                    throw;
                }
            });

        }
        public Task<bool> RemoveAccountAsync(Guid accountId)
        {

            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (accountId != Guid.Empty)
                        {

                            var entity = _uow.Accounts.GetById(accountId);
                            if (entity != null)
                            {
                                entity.isDelete = true;
                                _uow.Accounts.Update(entity);
                                _uow.Commit();

                                return true;
                            }
                            else
                            {
                                throw new InvalidOperationException(Resources.NonExistingObjectDeleteError);
                            }

                        }
                        else
                        {
                            throw new InvalidOperationException(Resources.NonExistingObjectError);
                        }




                    }
                }
                catch (Exception)
                {

                    throw;
                }
            });

        }

        #endregion

        #region BankInfo Services

        public Task<Guid> GetBankInfoId(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entity = _uow.BankInfos.GetAll().Where(x => x.FullAlias == argname).FirstOrDefault();

                            return entity.Id;

                        }
                        else
                        {
                            throw new InvalidOperationException(Resources.NonExistingObjectRetrievalError);
                        }
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            });
        }
        Task<int> GetBankInfosCount(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entity = _uow.BankInfos.GetAll().Where(x => x.FullAlias == argname);

                            return entity.Count();

                        }
                        else
                        {
                            throw new InvalidOperationException(Resources.NonExistingObjectRetrievalError);
                        }
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            });
        }
        public Task<BankInfo> GetBankInfo(Guid bankinfoId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (bankinfoId != Guid.Empty)
                        {
                            var entity = _uow.BankInfos.GetById(bankinfoId);

                            return entity;

                        }
                        else
                        {
                            throw new InvalidOperationException(Resources.NonExistingObjectRetrievalError);
                        }
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            });
        }
        public Task<IList<BankInfo>> GetBankInfos()
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<BankInfo> list = new List<BankInfo>();
                        var entities = _uow.BankInfos.GetAll().Where(bs => bs.isDelete == false);
                        foreach (var entity in entities)
                        {
                            list.Add(entity);
                        }
                        return list;
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            });
        }
        public Task<Guid> CreateBankInfoAsync(BankInfoObject obj)
        {
            return Task.Run( async () =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (obj.Id == Guid.Empty)
                        {
                            obj.ModifiedDate = DateTime.Now;

                            var entity = AutoMapper.Mapper.DynamicMap<BankInfoObject, BankInfo>(obj);
                            entity.Id = IdentityGenerator.NewSequentialGuid();

                            entity.Alias = AliasFormater.FriendlyAlias(obj.AccountNumber.ToString());
                            entity.AliasIndex = await GetBankInfosCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();

                            _uow.BankInfos.Add(entity);
                            _uow.Commit();

                            return entity.Id;
                        }
                        else
                        {
                            throw new InvalidOperationException(Resources.ExistingObjectError);
                        }
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            });
        }
        public Task<bool> UpdateBankInfoAsync(BankInfoObject obj)
        {

            return Task.Run( async () =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (obj.Id != Guid.Empty)
                        {
                            obj.ModifiedDate = DateTime.Now;
                            var entity = AutoMapper.Mapper.DynamicMap<BankInfoObject, BankInfo>(obj);

                            entity.Alias = AliasFormater.FriendlyAlias(obj.AccountNumber.ToString());
                            entity.AliasIndex = await GetBankInfosCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();

                            _uow.BankInfos.Update(entity);
                            _uow.Commit();

                            var _alias = await GetCSMemberAliasByBankInfoId(entity.Id);
                            var _id = await GetCSMemberId(_alias);
                            var _csMember = await GetCSMember(_id);


                            PlatformNotificationObject notification = new PlatformNotificationObject()
                            {
                                Description = String.Format("Subscriber, {0} {1}, Bank Information Updated", _csMember.FullName, _csMember.Account.AccountNo),
                                NotificationType = (NotificationType)2
                            };

                            await CreatePlatformNotificationAsync(notification);

                            return true;
                        }
                        else
                        {
                            throw new InvalidOperationException(Resources.NonExistingObjectError);
                        }




                    }
                }
                catch (Exception)
                {

                    throw;
                }
            });

        }
        public Task<bool> RemoveBankInfoAsync(Guid bankinfoId)
        {

            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (bankinfoId != Guid.Empty)
                        {

                            var entity = _uow.BankInfos.GetById(bankinfoId);
                            if (entity != null)
                            {
                                entity.isDelete = true;
                                _uow.BankInfos.Update(entity);
                                _uow.Commit();

                                return true;
                            }
                            else
                            {
                                throw new InvalidOperationException(Resources.NonExistingObjectDeleteError);
                            }

                        }
                        else
                        {
                            throw new InvalidOperationException(Resources.NonExistingObjectError);
                        }




                    }
                }
                catch (Exception)
                {

                    throw;
                }
            });

        }

        #endregion

        #region CSMember Services

        public Task<Guid> GetCSMemberId(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entity = _uow.CSMembers.GetAll().Where(x => x.FullAlias == argname).FirstOrDefault();

                            return entity.Id;

                        }
                        else
                        {
                            throw new InvalidOperationException(Resources.NonExistingObjectRetrievalError);
                        }
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            });
        }
        public Task<string> GetCSMemberAliasByAccountd(Guid accountId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (accountId != Guid.Empty)
                        {
                            var entity = _uow.CSMembers.GetAll().Where(x => x.AccountId == accountId).FirstOrDefault();

                            return entity.FullAlias;

                        }
                        else
                        {
                            throw new InvalidOperationException(Resources.NonExistingObjectRetrievalError);
                        }
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            });
        }
        public Task<string> GetCSMemberAliasByBankInfoId(Guid bankinfoId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (bankinfoId != Guid.Empty)
                        {
                            var entity = _uow.CSMembers.GetAll().Where(x => x.Account.BankInfoId == bankinfoId).FirstOrDefault();

                            return entity.FullAlias;

                        }
                        else
                        {
                            throw new InvalidOperationException(Resources.NonExistingObjectRetrievalError);
                        }
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            });
        }
        public Task<string> GetCSMemberAliasByPassportPhotoId(Guid passportphotoId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (passportphotoId != Guid.Empty)
                        {
                            var entity = _uow.CSMembers.GetAll().Where(x => x.PassportPhotoId == passportphotoId).FirstOrDefault();

                            return entity.FullAlias;

                        }
                        else
                        {
                            throw new InvalidOperationException(Resources.NonExistingObjectRetrievalError);
                        }
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            });
        }
        Task<int> GetCSMembersCount(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entity = _uow.CSMembers.GetAll().Where(x => x.FullAlias == argname);

                            return entity.Count();

                        }
                        else
                        {
                            throw new InvalidOperationException(Resources.NonExistingObjectRetrievalError);
                        }
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            });
        }
        public Task<CSMember> GetCSMember(Guid csmemberId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (csmemberId != Guid.Empty)
                        {
                            var entity = _uow.CSMembers.GetAllIncluding(x => x.Account, x => x.Account.BankInfo, x => x.Account.MemberContributions, x => x.Account.MemberContributions.Select(y => y.MemberContributionPayments), x => x.Account.MemberContributions.Select(y => y.PeriodicContribution), x => x.Account.MemberContributions.Select(y => y.PeriodicContribution.ContributionPackage), x => x.Account.MemberContributions.Select(y => y.PeriodicContribution.ContributionPackage.ContributionPackageCategory), x => x.Department, x => x.Department.Institution, x => x.FiscalYear, x => x.PassportPhoto).Where(x => x.Id == csmemberId && x.isDelete == false).FirstOrDefault();

                            return entity;

                        }
                        else
                        {
                            throw new InvalidOperationException(Resources.NonExistingObjectRetrievalError);
                        }
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            });
        }
        public Task<CSMember> GetCSMemberByAccountId(Guid accountId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (accountId != Guid.Empty)
                        {
                            var entity = _uow.CSMembers.GetAllIncluding(x => x.Account, x => x.Account.BankInfo, x => x.Account.MemberContributions, x => x.Account.MemberContributions.Select(y => y.MemberContributionPayments), x => x.Account.MemberContributions.Select(y => y.PeriodicContribution), x => x.Account.MemberContributions.Select(y => y.PeriodicContribution.ContributionPackage), x => x.Account.MemberContributions.Select(y => y.PeriodicContribution.ContributionPackage.ContributionPackageCategory), x => x.Department, x => x.Department.Institution, x => x.FiscalYear, x => x.PassportPhoto).Where(x => x.AccountId == accountId && x.isDelete == false).FirstOrDefault();

                            return entity;

                        }
                        else
                        {
                            throw new InvalidOperationException(Resources.NonExistingObjectRetrievalError);
                        }
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            });
        }
        public Task<CSMember> GetCSMemberByPassportPhotoId(Guid passportphotoId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (passportphotoId != Guid.Empty)
                        {
                            var entity = _uow.CSMembers.GetAllIncluding(x => x.Account, x => x.Account.BankInfo, x => x.Account.MemberContributions, x => x.Account.MemberContributions.Select(y => y.MemberContributionPayments), x => x.Account.MemberContributions.Select(y => y.PeriodicContribution), x => x.Account.MemberContributions.Select(y => y.PeriodicContribution.ContributionPackage), x => x.Account.MemberContributions.Select(y => y.PeriodicContribution.ContributionPackage.ContributionPackageCategory), x => x.Department, x => x.Department.Institution, x => x.FiscalYear, x => x.PassportPhoto).Where(x => x.PassportPhotoId == passportphotoId && x.isDelete == false).FirstOrDefault();

                            return entity;

                        }
                        else
                        {
                            throw new InvalidOperationException(Resources.NonExistingObjectRetrievalError);
                        }
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            });
        }
        public Task<IList<CSMember>> GetCSMembers()
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<CSMember> list = new List<CSMember>();
                        var entities = _uow.CSMembers.GetAllIncluding(x => x.Account, x => x.Account.MemberContributions, x => x.Department, x => x.Department.Institution, x => x.FiscalYear).Where(x => x.isDelete == false);

                        foreach (var entity in entities)
                        {
                            list.Add(entity);
                        }
                        return list;
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            });
        }
        public Task<string> CreateCSMemberAsync(CSMemberObject obj)
        {
            return Task.Run(async () =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (obj.Id == Guid.Empty)
                        {
                            obj.ModifiedDate = DateTime.Now;

                            var entity = AutoMapper.Mapper.DynamicMap<CSMemberObject, CSMember>(obj);
                            entity.Id = IdentityGenerator.NewSequentialGuid();

                            BankInfoObject bankInfo = new BankInfoObject()
                            {
                                BankName = obj.AccountData.BankInfoData.BankName,
                                AccountName = obj.AccountData.BankInfoData.AccountName,
                                AccountNumber = obj.AccountData.BankInfoData.AccountNumber
                            };

                            AccountObject account = new AccountObject()
                            {
                                AccountNo = obj.AccountData.AccountNo,
                                BankInfoData = bankInfo,
                                FirstName = obj.FirstName,
                                Surname = obj.Surname

                            };

                            PassportPhotoObject passportPhoto = new PassportPhotoObject();
                            entity.PassportPhotoId = await CreatePassportPhotoAsync(passportPhoto);

                            var _account = await CreateAccountAsync(account);
                            entity.AccountId = _account.Id;

                            var _currentFiscalYear = await GetCurrentFiscalYear();
                            entity.FiscalYearId = _currentFiscalYear.Id;

                            entity.Alias = AliasFormater.FriendlyAlias(entity.FullName);
                            entity.AliasIndex = await GetCSMembersCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();

                            _uow.CSMembers.Add(entity);
                            _uow.Commit();

                            PlatformNotificationObject notification = new PlatformNotificationObject()
                            {
                                Description = String.Format("New Subscriber, {0} {1}, Bank Information Registered", entity.FullName, _account.AccountNo),
                                NotificationType = (NotificationType)1
                            };

                            await CreatePlatformNotificationAsync(notification);

                            return entity.FullAlias;
                        }
                        else
                        {
                            throw new InvalidOperationException(Resources.ExistingObjectError);
                        }
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            });
        }
        public Task<string> UpdateCSMemberAsync(CSMemberObject obj)
        {

            return Task.Run( async () =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (obj.Id != Guid.Empty)
                        {
                            obj.ModifiedDate = DateTime.Now;
                            var entity = AutoMapper.Mapper.DynamicMap<CSMemberObject, CSMember>(obj);

                            
                            entity.Alias = AliasFormater.FriendlyAlias(entity.FullName);
                            entity.AliasIndex = await GetCSMembersCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();

                            _uow.CSMembers.Update(entity);
                            _uow.Commit();
                            //

                            PlatformNotificationObject notification = new PlatformNotificationObject()
                            {
                                Description = String.Format("Subscriber, {0} {1}, Information Updated", entity.FullName, entity.Account.AccountNo),
                                NotificationType = (NotificationType)2
                            };

                            await CreatePlatformNotificationAsync(notification);

                            return entity.FullAlias;
                        }
                        else
                        {
                            throw new InvalidOperationException(Resources.NonExistingObjectError);
                        }




                    }
                }
                catch (Exception)
                {

                    throw;
                }
            });

        }
        public Task<bool> RemoveCSMemberAsync(Guid csmemberId)
        {

            return Task.Run( async () =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (csmemberId != Guid.Empty)
                        {

                            var entity = _uow.CSMembers.GetById(csmemberId);
                            if (entity != null)
                            {
                                entity.isDelete = true;
                                _uow.CSMembers.Update(entity);
                                _uow.Commit();

                                //

                                PlatformNotificationObject notification = new PlatformNotificationObject()
                                {
                                    Description = String.Format("Subscriber, {0} {1}, Deleted", entity.FullName, entity.Account.AccountNo),
                                    NotificationType = (NotificationType)3
                                };

                                await CreatePlatformNotificationAsync(notification);

                                return true;
                            }
                            else
                            {
                                throw new InvalidOperationException(Resources.NonExistingObjectDeleteError);
                            }

                        }
                        else
                        {
                            throw new InvalidOperationException(Resources.NonExistingObjectError);
                        }




                    }
                }
                catch (Exception)
                {

                    throw;
                }
            });

        }

        #endregion

        #region ExternalServices
        Task<FiscalYear> GetCurrentFiscalYear()
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        var entity = _uow.FiscalYears.GetAllIncluding(x => x.PeriodicContributions).Where(bs => bs.IsCurrent == true).FirstOrDefault();

                        return entity;
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            });
        }
        Task<Guid> CreatePassportPhotoAsync(PassportPhotoObject obj)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (obj.Id == Guid.Empty)
                        {
                            obj.ModifiedDate = DateTime.Now;

                            var entity = AutoMapper.Mapper.DynamicMap<PassportPhotoObject, PassportPhoto>(obj);
                            entity.Id = IdentityGenerator.NewSequentialGuid();

                            entity.Alias = AliasFormater.FriendlyAlias(obj.ModifiedDate.ToString());
                            _uow.PassportPhotos.Add(entity);
                            _uow.Commit();

                            return entity.Id;
                        }
                        else
                        {
                            throw new InvalidOperationException(Resources.ExistingObjectError);
                        }
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            });
        }        
        public Task<Guid> CreatePlatformNotificationAsync(PlatformNotificationObject obj)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (obj.Id == Guid.Empty)
                        {
                            obj.ModifiedDate = DateTime.Now;
                            obj.DateAdded = DateTime.Now;

                            var entity = AutoMapper.Mapper.DynamicMap<PlatformNotificationObject, PlatformNotification>(obj);
                            entity.Id = IdentityGenerator.NewSequentialGuid();

                            entity.Alias = AliasFormater.FriendlyAlias(obj.ModifiedDate.ToString());
                            _uow.PlatformNotifications.Add(entity);
                            _uow.Commit();

                            return entity.Id;
                        }
                        else
                        {
                            throw new InvalidOperationException(Resources.ExistingObjectError);
                        }
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            });
        }

        #endregion

    }
}
