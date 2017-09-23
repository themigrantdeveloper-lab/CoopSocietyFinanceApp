using CorpSctyApp.App._Contracts;
using CorpSctyApp.App.DTOs.Common;
using CorpSctyApp.App.DTOs.ContributionManagement;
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
    public class ContributionManagementService : IContributionManagementService
    {
        #region ContributionPackage Services

        public Task<Guid> GetContributionPackageId(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entity = _uow.ContributionPackages.GetAll().Where(x => x.FullAlias == argname).FirstOrDefault();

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
        Task<int> GetContributionPackagesCount(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<ContributionPackage> list = new List<ContributionPackage>();
                        var entities = _uow.ContributionPackages.GetAll().Where(x => x.FullAlias == argname);
                        foreach (var entity in entities)
                        {
                            list.Add(entity);
                        }
                        return list.Count;
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            });
        }
        public Task<ContributionPackage> GetContributionPackage(Guid contributionpackageId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (contributionpackageId != Guid.Empty)
                        {
                            var entity = _uow.ContributionPackages.GetAllIncluding(x => x.ContributionPackageCosts, x => x.ContributionPackageCategory, x => x.PeriodicContributions, x => x.PeriodicContributions.Select(y => y.MemberContributions), x => x.PeriodicContributions.Select(y => y.MemberContributions.Select(z => z.Account))).FirstOrDefault();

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
        public Task<IList<ContributionPackage>> GetContributionPackages()
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<ContributionPackage> list = new List<ContributionPackage>();
                        var entities = _uow.ContributionPackages.GetAllIncluding(x => x.ContributionPackageCosts, x => x.ContributionPackageCategory, x => x.PeriodicContributions, x => x.PeriodicContributions.Select(y => y.FiscalYear), x => x.PeriodicContributions.Select(y => y.MemberContributions), x => x.PeriodicContributions.Select(y => y.MemberContributions.Select(z => z.Account))).Where(bs => bs.isDelete == false);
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
        public Task<Guid> CreateContributionPackageAsync(ContributionPackageObject obj)
        {
            return Task.Run(async() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (obj.Id == Guid.Empty)
                        {
                            obj.ModifiedDate = DateTime.Now;

                            var entity = AutoMapper.Mapper.DynamicMap<ContributionPackageObject, ContributionPackage>(obj);
                            entity.Id = IdentityGenerator.NewSequentialGuid();
                            entity.DateStarted = DateTime.Now;


                            var currentFiscalYear = await GetCurrentFiscalYear();

                            entity.FiscalYearId = currentFiscalYear.Id;

                            entity.Alias = AliasFormater.FriendlyAlias(obj.PackageName);
                            entity.AliasIndex = await GetContributionPackagesCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();

                            _uow.ContributionPackages.Add(entity);
                            _uow.Commit();

                            PeriodicContributionObject newPeriodicContribution = new PeriodicContributionObject()
                            {
                                ContributionStatus = (ContributionStatus)1,
                                ContributionPackageId = entity.Id,
                                FiscalYearId = entity.FiscalYearId
                            };

                            await CreatePeriodicContributionAsync(newPeriodicContribution);

                            ContributionPackageCostObject newContributionPackageCost = new ContributionPackageCostObject()
                            {
                                ContributionPackageId = entity.Id,
                                IsCurrent = true,
                                Fee = obj.Fee,
                                PaymentType = obj.PaymentType,
                            };

                            await CreateContributionPackageCostAsync(newContributionPackageCost);


                            PlatformNotificationObject notification = new PlatformNotificationObject()
                            {
                                Description = String.Format("New Contribution Plan, {0}, Added", entity.PackageName),
                                NotificationType = (NotificationType)1
                            };

                            await CreatePlatformNotificationAsync(notification);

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
        public Task<bool> UpdateContributionPackageAsync(ContributionPackageObject obj)
        {

            return Task.Run(async () =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (obj.Id != Guid.Empty)
                        {
                            obj.ModifiedDate = DateTime.Now;
                            var entity = AutoMapper.Mapper.DynamicMap<ContributionPackageObject, ContributionPackage>(obj);

                            entity.Alias = AliasFormater.FriendlyAlias(obj.PackageName);
                            entity.AliasIndex = await GetContributionPackagesCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();

                            _uow.ContributionPackages.Update(entity);
                            _uow.Commit();

                            PlatformNotificationObject notification = new PlatformNotificationObject()
                            {
                                Description = String.Format("{0} Contribution Plan Updated", entity.PackageName),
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
        public Task<bool> RemoveContributionPackageAsync(Guid contributionpackageId)
        {

            return Task.Run(async () =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (contributionpackageId != Guid.Empty)
                        {

                            var entity = _uow.ContributionPackages.GetById(contributionpackageId);
                            if (entity != null)
                            {
                                entity.isDelete = true;
                                _uow.ContributionPackages.Update(entity);
                                _uow.Commit();



                                PlatformNotificationObject notification = new PlatformNotificationObject()
                                {
                                    Description = String.Format("{0} Contribution Plan Deleted", entity.PackageName),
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

        #region ContributionPackageCategory Services

        public Task<Guid> GetContributionPackageCategoryId(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entity = _uow.ContributionPackageCategorys.GetAll().Where(x => x.FullAlias == argname).FirstOrDefault();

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
        Task<int> GetContributionPackageCategorysCount(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entities = _uow.ContributionPackageCategorys.GetAll().Where(x => x.FullAlias == argname);

                            return entities.Count();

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
        public Task<ContributionPackageCategory> GetContributionPackageCategory(Guid contributionpackagecategoryId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (contributionpackagecategoryId != Guid.Empty)
                        {
                            var entity = _uow.ContributionPackageCategorys.GetAllIncluding(x => x.ContributionPackages, x => x.ContributionPackages.Select(y => y.ContributionPackageCosts), x => x.ContributionPackages.Select(y => y.PeriodicContributions.Select(z => z.MemberContributions.Select(a => a.Account)))).Where(bs => bs.Id == contributionpackagecategoryId && bs.isDelete == false).FirstOrDefault();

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
        public Task<IList<ContributionPackageCategory>> GetContributionPackageCategorys()
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<ContributionPackageCategory> list = new List<ContributionPackageCategory>();
                        var entities = _uow.ContributionPackageCategorys.GetAllIncluding(x => x.ContributionPackages, x => x.ContributionPackages.Select(y => y.PeriodicContributions.Select(z => z.MemberContributions.Select(a => a.Account)))).Where(bs => bs.isDelete == false);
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
        public Task<Guid> CreateContributionPackageCategoryAsync(ContributionPackageCategoryObject obj)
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

                            var entity = AutoMapper.Mapper.DynamicMap<ContributionPackageCategoryObject, ContributionPackageCategory>(obj);
                            entity.Id = IdentityGenerator.NewSequentialGuid();


                            entity.Alias = AliasFormater.FriendlyAlias(obj.CategoryName);
                            entity.AliasIndex = await GetContributionPackageCategorysCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();

                            _uow.ContributionPackageCategorys.Add(entity);
                            _uow.Commit();



                            PlatformNotificationObject notification = new PlatformNotificationObject()
                            {
                                Description = String.Format("New Contribution Plan Type, {0}, Added", entity.CategoryName),
                                NotificationType = (NotificationType)1
                            };

                            await CreatePlatformNotificationAsync(notification);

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
        public Task<bool> UpdateContributionPackageCategoryAsync(ContributionPackageCategoryObject obj)
        {

            return Task.Run(async () =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (obj.Id != Guid.Empty)
                        {
                            obj.ModifiedDate = DateTime.Now;
                            var entity = AutoMapper.Mapper.DynamicMap<ContributionPackageCategoryObject, ContributionPackageCategory>(obj);

                            entity.Alias = AliasFormater.FriendlyAlias(obj.CategoryName);
                            entity.AliasIndex = await GetContributionPackagesCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();

                            _uow.ContributionPackageCategorys.Update(entity);
                            _uow.Commit();


                            PlatformNotificationObject notification = new PlatformNotificationObject()
                            {
                                Description = String.Format("{0} Contribution Plan Type Updated", entity.CategoryName),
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
        public Task<bool> RemoveContributionPackageCategoryAsync(Guid contributionpackagecategoryId)
        {

            return Task.Run(async () =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (contributionpackagecategoryId != Guid.Empty)
                        {

                            var entity = _uow.ContributionPackageCategorys.GetById(contributionpackagecategoryId);
                            if (entity != null)
                            {
                                entity.isDelete = true;
                                _uow.ContributionPackageCategorys.Update(entity);
                                _uow.Commit();


                                PlatformNotificationObject notification = new PlatformNotificationObject()
                                {
                                    Description = String.Format("{0} Contribution Plan Type Deleted", entity.CategoryName),
                                    NotificationType = (NotificationType)1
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

        #region ContributionPackageCost Services

        public Task<Guid> GetContributionPackageCostId(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entity = _uow.ContributionPackageCosts.GetAll().Where(x => x.FullAlias == argname).FirstOrDefault();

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
        Task<int> GetContributionPackageCostsCount(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entity = _uow.ContributionPackageCosts.GetAll().Where(x => x.FullAlias == argname);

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
        public Task<ContributionPackageCost> GetContributionPackageCost(Guid contributionpackagecostId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (contributionpackagecostId != Guid.Empty)
                        {
                            var entity = _uow.ContributionPackageCosts.GetById(contributionpackagecostId);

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
        public Task<ContributionPackageCost> GetCurrentContributionPackageCostByContributionPackageId(Guid contributionpackagepackageId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (contributionpackagepackageId != Guid.Empty)
                        {
                            var entity = _uow.ContributionPackageCosts.GetAll().Where(x => x.ContributionPackageId == contributionpackagepackageId).FirstOrDefault();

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
        public Task<IList<ContributionPackageCost>> GetContributionPackageCosts()
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<ContributionPackageCost> list = new List<ContributionPackageCost>();
                        var entities = _uow.ContributionPackageCosts.GetAll().Where(bs => bs.isDelete == false);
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
        public Task<string> CreateContributionPackageCostAsync(ContributionPackageCostObject obj)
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
                            obj.DateImplemented = DateTime.Now;
;

                            var entity = AutoMapper.Mapper.DynamicMap<ContributionPackageCostObject, ContributionPackageCost>(obj);
                            entity.Id = IdentityGenerator.NewSequentialGuid();

                            entity.Alias = AliasFormater.FriendlyAlias(obj.DateImplemented.ToString());
                            entity.AliasIndex = await GetContributionPackageCostsCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();

                            _uow.ContributionPackageCosts.Add(entity);
                            _uow.Commit();

                            if (obj.IsCurrent == true)
                            {
                                var _otherContributionPackageCosts = _uow.ContributionPackageCosts.GetAll().Where(x => x.ContributionPackageId == entity.ContributionPackageId && x.Id != entity.Id);
                                
                                foreach (var cost in _otherContributionPackageCosts)
                                {
                                    if (cost.IsCurrent != false)
                                    {
                                        await SetContributionPackageCostAsNotCurrentAsync(cost.Id);
                                    }
                                }
                            
                            }
                            var _contributionPackage = await GetContributionPackage(entity.ContributionPackageId);


                            PlatformNotificationObject notification = new PlatformNotificationObject()
                            {
                                Description = String.Format("Contribution Plan, {0}, Cost/Fee Updated to {1}", _contributionPackage.PackageName, entity.Fee),
                                NotificationType = (NotificationType)1
                            };

                            await CreatePlatformNotificationAsync(notification);
                            //return entity.Id;
                            return _contributionPackage.FullAlias;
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
        public Task<bool> UpdateContributionPackageCostAsync(ContributionPackageCostObject obj)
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
                            var entity = AutoMapper.Mapper.DynamicMap<ContributionPackageCostObject, ContributionPackageCost>(obj);

                            entity.Alias = AliasFormater.FriendlyAlias(obj.DateImplemented.ToString());
                            entity.AliasIndex = await GetContributionPackageCostsCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();

                            _uow.ContributionPackageCosts.Update(entity);
                            _uow.Commit();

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
        public Task<bool> RemoveContributionPackageCostAsync(Guid contributionpackagecostId)
        {

            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (contributionpackagecostId != Guid.Empty)
                        {

                            var entity = _uow.ContributionPackageCosts.GetById(contributionpackagecostId);
                            if (entity != null)
                            {
                                entity.isDelete = true;
                                _uow.ContributionPackageCosts.Update(entity);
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
        Task<bool> SetContributionPackageCostAsNotCurrentAsync(Guid contributionpackagecostId)
        {

            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (contributionpackagecostId != Guid.Empty)
                        {

                            var entity = _uow.ContributionPackageCosts.GetById(contributionpackagecostId);
                            if (entity != null)
                            {
                                entity.IsCurrent = false;
                                _uow.ContributionPackageCosts.Update(entity);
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

        #region FiscalYear Services

        public Task<Guid> GetFiscalYearId(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entity = _uow.FiscalYears.GetAll().Where(x => x.FullAlias == argname).FirstOrDefault();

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
        Task<int> GetFiscalYearsCount(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entity = _uow.FiscalYears.GetAll().Where(x => x.FullAlias == argname);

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
        public Task<FiscalYear> GetFiscalYear(Guid fiscalyearId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (fiscalyearId != Guid.Empty)
                        {
                            var entity = _uow.FiscalYears.GetAllIncluding(fy => fy.CSMembers, fy => fy.CSMembers.Select(cs => cs.Account), fy => fy.PeriodicContributions, fy => fy.PeriodicContributions.Select(x => x.MemberContributions), fy => fy.ContributionPackages).Where(fy => fy.Id == fiscalyearId && fy.isDelete == false).FirstOrDefault();
                                                     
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
        public Task<IList<FiscalYear>> GetFiscalYears()
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<FiscalYear> list = new List<FiscalYear>();
                        var entities = _uow.FiscalYears.GetAllIncluding(x => x.ContributionPackages, x => x.CSMembers, x => x.PeriodicContributions, x => x.PeriodicContributions.Select(y => y.MemberContributions)).Where(bs => bs.isDelete == false);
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
        public Task<FiscalYear> GetCurrentFiscalYear()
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
        public Task<string> CreateFiscalYearAsync(FiscalYearObject obj)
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

                            var entity = AutoMapper.Mapper.DynamicMap<FiscalYearObject, FiscalYear>(obj);
                            entity.Id = IdentityGenerator.NewSequentialGuid();

                            entity.Alias = AliasFormater.FriendlyAlias(obj.YearName.ToString());
                            entity.AliasIndex = await GetFiscalYearsCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();

                            _uow.FiscalYears.Add(entity);
                            _uow.Commit();

                            if (obj.IsCurrent == true)
                            {
                                var otherFiscalYears = _uow.FiscalYears.GetAll().Where(x => x.Id != entity.Id);
                                foreach (var year in otherFiscalYears)
                                {
                                    if (year.IsCurrent == true)
                                    {
                                        await SetFiscalYearAsNotCurrentAsync(year.Id);
                                    }
                                }
                            }

                            var contributionPackages = await GetContributionPackages();

                            foreach (var package in contributionPackages)
                            {
                                PeriodicContributionObject newPeriodicContribution = new PeriodicContributionObject()
                                {
                                    ContributionStatus = (ContributionStatus)1,
                                    ContributionPackageId = package.Id,
                                    FiscalYearId = entity.Id
                                };

                                await CreatePeriodicContributionAsync(newPeriodicContribution);
                            }
                            //
                            if (obj.IsCurrent)
                            {

                                PlatformNotificationObject notification = new PlatformNotificationObject()
                                {
                                    Description = String.Format("New Fiscal Year, {0}, Started", entity.YearName),
                                    NotificationType = (NotificationType)1
                                };

                                await CreatePlatformNotificationAsync(notification);
                            }
                            else
                            {


                                PlatformNotificationObject notification = new PlatformNotificationObject()
                                {
                                    Description = String.Format("New Fiscal Year, {0}, Added", entity.YearName),
                                    NotificationType = (NotificationType)1
                                };

                                await CreatePlatformNotificationAsync(notification);
                            }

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
        public Task<string> UpdateFiscalYearAsync(FiscalYearObject obj)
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
                            var entity = AutoMapper.Mapper.DynamicMap<FiscalYearObject, FiscalYear>(obj);

                            entity.Alias = AliasFormater.FriendlyAlias(obj.YearName.ToString());
                            entity.AliasIndex = await GetFiscalYearsCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();

                            _uow.FiscalYears.Update(entity);
                            _uow.Commit();

                            if (obj.IsCurrent == true)
                            {
                                var otherFiscalYears = _uow.FiscalYears.GetAll().Where(x => x.Id != entity.Id);
                                foreach (var year in otherFiscalYears)
                                {
                                    if (year.IsCurrent == true)
                                    {
                                        await SetFiscalYearAsNotCurrentAsync(year.Id);
                                    }
                                }
                            }

                            PlatformNotificationObject notification = new PlatformNotificationObject()
                            {
                                Description = String.Format("{0} Fiscal Year Updated", entity.YearName),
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
        public Task<bool> RemoveFiscalYearAsync(Guid fiscalyearId)
        {

            return Task.Run( async () =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (fiscalyearId != Guid.Empty)
                        {

                            var entity = _uow.FiscalYears.GetById(fiscalyearId);
                            if (entity != null)
                            {
                                if (entity.IsCurrent != true)
                                {
                                    entity.isDelete = true;
                                    _uow.FiscalYears.Update(entity);
                                    _uow.Commit();

                                    return true;
                                }


                                PlatformNotificationObject notification = new PlatformNotificationObject()
                                {
                                    Description = String.Format("{0} Fiscal Year Deleted", entity.YearName),
                                    NotificationType = (NotificationType)3
                                };

                                await CreatePlatformNotificationAsync(notification);

                                return false;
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
        Task<bool> SetFiscalYearAsNotCurrentAsync(Guid fiscalyearId)
        {

            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (fiscalyearId != Guid.Empty)
                        {

                            var entity = _uow.FiscalYears.GetById(fiscalyearId);
                            if (entity != null)
                            {
                                entity.IsCurrent = false;
                                _uow.FiscalYears.Update(entity);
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

        #region MemberContribution Services

        public Task<Guid> GetMemberContributionId(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entity = _uow.MemberContributions.GetAll().Where(x => x.FullAlias == argname).FirstOrDefault();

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
        Task<int> GetMemberContributionsCount(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entity = _uow.MemberContributions.GetAll().Where(x => x.FullAlias == argname);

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
        public Task<MemberContribution> GetMemberContribution(Guid membercontributionId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (membercontributionId != Guid.Empty)
                        {
                            var entity = _uow.MemberContributions.GetAllIncluding(x => x.Account, x => x.Account.CSMember, x => x.PeriodicContribution, x => x.ContributionPackageCost, x => x.PeriodicContribution.ContributionPackage, x => x.PeriodicContribution.ContributionPackage.ContributionPackageCategory, x => x.MemberContributionPayments).Where(bs => bs.Id == membercontributionId && bs.isDelete == false).FirstOrDefault();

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
        public Task<MemberContribution> GetMostRecentMemberContributionByAccountId(Guid accountId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (accountId != Guid.Empty)
                        {
                            var entity = _uow.MemberContributions.GetAllIncluding(x => x.Account, x => x.Account.CSMember, x => x.PeriodicContribution, x => x.ContributionPackageCost, x => x.PeriodicContribution.ContributionPackage, x => x.PeriodicContribution.ContributionPackage.ContributionPackageCategory, x => x.MemberContributionPayments).Where(bs => bs.AccountId == accountId && bs.isDelete == false).OrderByDescending(x => x.DateStarted).FirstOrDefault();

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
        public Task<IList<MemberContribution>> GetMemberContributionsByAccountId(Guid accountId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<MemberContribution> list = new List<MemberContribution>();
                        var entities = _uow.MemberContributions.GetAllIncluding(x => x.Account, x => x.Account.CSMember, x => x.PeriodicContribution, x => x.PeriodicContribution.FiscalYear, x => x.PeriodicContribution.ContributionPackage, x => x.PeriodicContribution.ContributionPackage.ContributionPackageCategory, x => x.MemberContributionPayments).Where(bs => bs.AccountId == accountId && bs.isDelete == false);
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
        public Task<IList<MemberContribution>> GetMemberContributionsByFiscalYearId(Guid fiscalyearId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<MemberContribution> list = new List<MemberContribution>();
                        var entities = _uow.MemberContributions.GetAllIncluding(x => x.Account, x => x.Account.CSMember, x => x.PeriodicContribution, x => x.PeriodicContribution.ContributionPackage, x => x.PeriodicContribution.ContributionPackage.ContributionPackageCategory, x => x.MemberContributionPayments).Where(bs => bs.PeriodicContribution.FiscalYearId == fiscalyearId && bs.isDelete == false);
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
        public Task<IList<MemberContribution>> GetMemberContributions()
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<MemberContribution> list = new List<MemberContribution>();
                        var entities = _uow.MemberContributions.GetAllIncluding(x => x.Account, x => x.Account.CSMember, x => x.PeriodicContribution, x => x.PeriodicContribution.ContributionPackage, x => x.PeriodicContribution.ContributionPackage.ContributionPackageCategory, x => x.MemberContributionPayments).Where(bs => bs.isDelete == false);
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
        public Task<Guid> CreateMemberContributionAsync(MemberContributionObject obj)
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
                            obj.DateStarted = DateTime.Now;
                            obj.ContributionStatus = (ContributionStatus)1;

                            var _AccountCode = IdentityGenerator.NewSequentialGuid().ToString().Substring(0, 3).ToUpper();
                            var _DateCode = obj.DateStarted.ToString().Replace("/", "");
                            _DateCode = _DateCode.Replace("-", "");
                            _DateCode = _DateCode.Replace(":", "");
                            _DateCode = _DateCode.Replace(" ", "");
                            obj.ContributionCode = String.Format("{0}-{1}", _AccountCode, _DateCode).ToUpper();

                            var entity = AutoMapper.Mapper.DynamicMap<MemberContributionObject, MemberContribution>(obj);
                            entity.Id = IdentityGenerator.NewSequentialGuid();

                            entity.Alias = AliasFormater.FriendlyAlias(entity.ContributionCode);
                            entity.AliasIndex = await GetContributionPackagesCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();

                            var _periodicContribution = await GetPeriodicContribution(entity.PeriodicContributionId);
                            var _currentCost = await GetCurrentContributionPackageCostByContributionPackageId(_periodicContribution.ContributionPackageId);
                            var _accountId = entity.AccountId;
                            entity.ContributionPackageCostId = _currentCost.Id;

                            _uow.MemberContributions.Add(entity);
                            _uow.Commit();

                            if (obj.HasDeposit)
                            {
                                MemberContributionPaymentObject newPayment = new MemberContributionPaymentObject()
                                {
                                    MemberContributionId = entity.Id,
                                    Amount = obj.Deposit,
                                    AccountId = entity.AccountId
                                };
                                await CreateMemberContributionPaymentAsync(newPayment);
                            }

                            var _csMember = await GetCSMemberByAccountId(_accountId);
                            PlatformNotificationObject notification = new PlatformNotificationObject()
                            {
                                Description = String.Format("New Subscription, {0} by {1} {2}", entity.ContributionCode, _csMember.FullName, _csMember.Account.AccountNo),
                                NotificationType = (NotificationType)1
                            };

                            await CreatePlatformNotificationAsync(notification);
                            //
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
        public Task<bool> UpdateMemberContributionAsync(MemberContributionObject obj)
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
                            var entity = AutoMapper.Mapper.DynamicMap<MemberContributionObject, MemberContribution>(obj);

                            entity.Alias = AliasFormater.FriendlyAlias(entity.ContributionCode);
                            entity.AliasIndex = await GetContributionPackagesCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();


                            _uow.MemberContributions.Update(entity);
                            _uow.Commit();



                            var _csMember = await GetCSMemberByAccountId(obj.AccountId);
                            PlatformNotificationObject notification = new PlatformNotificationObject()
                            {
                                Description = String.Format("Subscription, {0} by {1} {2} Updated", entity.ContributionCode, _csMember.FullName, _csMember.Account.AccountNo),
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
        public Task<bool> RemoveMemberContributionAsync(Guid membercontributionId)
        {

            return Task.Run( async () =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (membercontributionId != Guid.Empty)
                        {

                            var entity = _uow.MemberContributions.GetById(membercontributionId);
                            if (entity != null)
                            {
                                entity.isDelete = true;
                                _uow.MemberContributions.Update(entity);
                                _uow.Commit();



                                var _csMember = await GetCSMemberByAccountId(entity.AccountId);
                                PlatformNotificationObject notification = new PlatformNotificationObject()
                                {
                                    Description = String.Format("Subscription, {0} by {1} {2} Deleted", entity.ContributionCode, _csMember.FullName, _csMember.Account.AccountNo),
                                    NotificationType = (NotificationType)3
                                };

                                await CreatePlatformNotificationAsync(notification);
                                //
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

        #region MemberContributionPayment Services

        public Task<Guid> GetMemberContributionPaymentId(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entity = _uow.MemberContributionPayments.GetAll().Where(x => x.FullAlias == argname).FirstOrDefault();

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
        Task<int> GetMemberContributionPaymentsCount(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entity = _uow.MemberContributionPayments.GetAll().Where(x => x.FullAlias == argname);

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
        public Task<MemberContributionPayment> GetMemberContributionPayment(Guid membercontributionPaymentpaymentId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (membercontributionPaymentpaymentId != Guid.Empty)
                        {
                            var entity = _uow.MemberContributionPayments.GetAllIncluding(x => x.MemberContribution, x => x.MemberContribution.Account, x => x.MemberContribution.Account.CSMember, x => x.MemberContribution.MemberContributionPayments, x => x.MemberContribution.PeriodicContribution, x => x.MemberContribution.PeriodicContribution.ContributionPackage, x => x.MemberContribution.PeriodicContribution.ContributionPackage.ContributionPackageCategory).Where(bs => bs.Id == membercontributionPaymentpaymentId && bs.isDelete == false).FirstOrDefault();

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
        public Task<IList<MemberContributionPayment>> GetMemberContributionPaymentsByAccountId(Guid accountId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<MemberContributionPayment> list = new List<MemberContributionPayment>();
                        var entities = _uow.MemberContributionPayments.GetAllIncluding(x => x.MemberContribution, x => x.MemberContribution.Account, x => x.MemberContribution.Account.CSMember, x => x.MemberContribution.PeriodicContribution, x => x.MemberContribution.PeriodicContribution.ContributionPackage, x => x.MemberContribution.PeriodicContribution.ContributionPackage.ContributionPackageCategory).Where(bs => bs.isDelete == false && bs.MemberContribution.AccountId == accountId);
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
        public Task<IList<MemberContribution>> GetMemberContributionsByContributionPackageId(Guid contributionpackageId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<MemberContribution> list = new List<MemberContribution>();
                        var entities = _uow.MemberContributions.GetAllIncluding(x => x.Account, x => x.Account.CSMember, x => x.PeriodicContribution, x => x.PeriodicContribution.ContributionPackage, x => x.PeriodicContribution.ContributionPackage.ContributionPackageCategory, x => x.MemberContributionPayments).Where(bs => bs.PeriodicContribution.ContributionPackageId == contributionpackageId && bs.isDelete == false);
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
        public Task<IList<MemberContributionPayment>> GetMemberContributionPaymentsByFiscalYearId(Guid fiscalyearId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<MemberContributionPayment> list = new List<MemberContributionPayment>();
                        var entities = _uow.MemberContributionPayments.GetAllIncluding(x => x.MemberContribution, x => x.MemberContribution.PeriodicContribution).Where(bs => bs.isDelete == false && bs.MemberContribution.PeriodicContribution.FiscalYearId == fiscalyearId);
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
        public Task<decimal> GetMemberContributionPaymentsTotalAmountByFiscalYearId(Guid fiscalyearId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        decimal _totalAmount = 0;
                        var entities = _uow.MemberContributionPayments.GetAllIncluding(x => x.MemberContribution, x => x.MemberContribution.PeriodicContribution).Where(bs => bs.isDelete == false && bs.MemberContribution.PeriodicContribution.FiscalYearId == fiscalyearId);
                        foreach (var entity in entities)
                        {
                            _totalAmount = Decimal.Add(_totalAmount, entity.Amount);
                        }
                        return _totalAmount;
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            });
        }
        public Task<IList<MemberContributionPayment>> GetMemberContributionPayments()
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<MemberContributionPayment> list = new List<MemberContributionPayment>();
                        var entities = _uow.MemberContributionPayments.GetAllIncluding(x => x.MemberContribution, x => x.MemberContribution.Account, x => x.MemberContribution.Account.CSMember, x => x.MemberContribution.PeriodicContribution, x => x.MemberContribution.PeriodicContribution.ContributionPackage, x => x.MemberContribution.PeriodicContribution.ContributionPackage.ContributionPackageCategory).Where(bs => bs.isDelete == false);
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
        
        public Task<decimal> GetMemberContributionPaymentsTotalAmount()
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        decimal _totalAmount = 0;
                        var entities = _uow.MemberContributionPayments.GetAll().Where(bs => bs.isDelete == false);
                        foreach (var entity in entities)
                        {
                            _totalAmount = Decimal.Add(_totalAmount, entity.Amount);
                        }
                        return _totalAmount;
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            });
        }
        public Task<Guid> CreateMemberContributionPaymentAsync(MemberContributionPaymentObject obj)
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
                            //
                            var _DateLogged = DateTime.Now;

                            var _AccountCode = IdentityGenerator.NewSequentialGuid().ToString().Substring(0, 3).ToUpper();
                            var _DateCode = _DateLogged.ToString().Replace("/", "");
                            _DateCode = _DateCode.Replace("-", "");
                            _DateCode = _DateCode.Replace(":", "");
                            _DateCode = _DateCode.Replace(" ", "");
                            obj.PaymentCode = String.Format("{0}{1}", _AccountCode, _DateCode).ToUpper();
                            //
                            var entity = AutoMapper.Mapper.DynamicMap<MemberContributionPaymentObject, MemberContributionPayment>(obj);
                            entity.Id = IdentityGenerator.NewSequentialGuid();
                            entity.DateLogged = _DateLogged;

                            if (!obj.DatePaid.HasValue)
                            {
                                entity.DatePaid = _DateLogged;
                            }



                            entity.Alias = AliasFormater.FriendlyAlias(entity.PaymentCode);
                            entity.AliasIndex = await GetMemberContributionPaymentsCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();

                            _uow.MemberContributionPayments.Add(entity);
                            _uow.Commit();
                            

                            var _csMember = await GetCSMemberByAccountId(obj.AccountId);
                            var _memberContribution = await GetMemberContribution(obj.MemberContributionId);
                            PlatformNotificationObject notification = new PlatformNotificationObject()
                            {
                                Description = String.Format("New Payment of {0} Code: {1} ; by {2} {3} for subscription {4} of contribution plan {5} ", entity.Amount, entity.PaymentCode, _csMember.FullName, _csMember.Account.AccountNo, _memberContribution.ContributionCode, _memberContribution.PeriodicContribution.ContributionInformation),
                                NotificationType = (NotificationType)1
                            };

                            await CreatePlatformNotificationAsync(notification);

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
        public Task<bool> UpdateMemberContributionPaymentAsync(MemberContributionPaymentObject obj)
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
                            var entity = AutoMapper.Mapper.DynamicMap<MemberContributionPaymentObject, MemberContributionPayment>(obj);

                            entity.Alias = AliasFormater.FriendlyAlias(entity.PaymentCode);
                            entity.AliasIndex = await GetMemberContributionPaymentsCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();

                            _uow.MemberContributionPayments.Update(entity);
                            _uow.Commit();

                            var _csMember = await GetCSMemberByAccountId(obj.AccountId);
                            var _memberContribution = await GetMemberContribution(obj.MemberContributionId);
                            //
                            PlatformNotificationObject notification = new PlatformNotificationObject()
                            {
                                Description = String.Format("Payment {0} by {1} {2} for subscription {3} of contribution plan {4} Updated", entity.PaymentCode, _csMember.FullName, _csMember.Account.AccountNo, _memberContribution.ContributionCode, _memberContribution.PeriodicContribution.ContributionInformation),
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
        public Task<bool> RemoveMemberContributionPaymentAsync(Guid membercontributionPaymentpaymentId)
        {

            return Task.Run( async () =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (membercontributionPaymentpaymentId != Guid.Empty)
                        {

                            var entity = _uow.MemberContributionPayments.GetById(membercontributionPaymentpaymentId);
                            if (entity != null)
                            {
                                entity.isDelete = true;
                                _uow.MemberContributionPayments.Update(entity);
                                _uow.Commit();


                                var _csMember = await GetCSMemberByAccountId(entity.MemberContribution.AccountId);
                                var _memberContribution = await GetMemberContribution(entity.MemberContributionId);
                                //
                                PlatformNotificationObject notification = new PlatformNotificationObject()
                                {
                                    Description = String.Format("Payment {0} by {1} {2} for subscription {3} of contribution plan {4} Deleted", entity.PaymentCode, _csMember.FullName, _csMember.Account.AccountNo, _memberContribution.ContributionCode, _memberContribution.PeriodicContribution.ContributionInformation),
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
        
        #region PeriodicContribution Services

        public Task<Guid> GetPeriodicContributionId(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entity = _uow.PeriodicContributions.GetAll().Where(x => x.FullAlias == argname).FirstOrDefault();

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
        Task<int> GetPeriodicContributionsCount(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entity = _uow.PeriodicContributions.GetAll().Where(x => x.FullAlias == argname);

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
        public Task<PeriodicContribution> GetPeriodicContribution(Guid periodiccontributionId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (periodiccontributionId != Guid.Empty)
                        {
                            var entity = _uow.PeriodicContributions.GetAllIncluding(x => x.ContributionPackage, x => x.ContributionPackage.ContributionPackageCategory).Where(x => x.Id == periodiccontributionId).FirstOrDefault();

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
        public Task<PeriodicContribution> GetPeriodicContributionByCurrentFiscalYearAndContributionPackageId(Guid contributionpackageId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (contributionpackageId != Guid.Empty)
                        {
                            var entity = _uow.PeriodicContributions.GetAllIncluding(x => x.ContributionPackage, x => x.FiscalYear).Where(x => x.FiscalYear.IsCurrent == true && x.ContributionPackageId == contributionpackageId).FirstOrDefault();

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
        public Task<IList<PeriodicContribution>> GetCurrentPeriodicContributionsByContributionPackageCategoryId(Guid contributionpackagecategoryId)
        {
            return Task.Run(async () =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<PeriodicContribution> list = new List<PeriodicContribution>();
                        var currentFiscalYear = await GetCurrentFiscalYear();
                        var entities = _uow.PeriodicContributions.GetAllIncluding(x => x.ContributionPackage, x => x.ContributionPackage.ContributionPackageCategory, x => x.ContributionPackage.ContributionPackageCosts).Where(bs => bs.isDelete == false && bs.FiscalYearId == currentFiscalYear.Id && bs.ContributionPackage.ContributionPackageCategoryId == contributionpackagecategoryId);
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
        public Task<IList<PeriodicContribution>> GetPeriodicContributions()
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<PeriodicContribution> list = new List<PeriodicContribution>();
                        var entities = _uow.PeriodicContributions.GetAll().Where(bs => bs.isDelete == false);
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
        public Task<IList<PeriodicContribution>> GetCurrentPeriodicContributions()
        {
            return Task.Run( async () =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<PeriodicContribution> list = new List<PeriodicContribution>();
                        var currentFiscalYear = await GetCurrentFiscalYear();
                        var entities = _uow.PeriodicContributions.GetAllIncluding(x => x.ContributionPackage, x => x.ContributionPackage.ContributionPackageCategory).Where(bs => bs.isDelete == false && bs.FiscalYearId == currentFiscalYear.Id);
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
        public Task<Guid> CreatePeriodicContributionAsync(PeriodicContributionObject obj)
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
                            obj.DateStarted = DateTime.Now;

                            var _periodicContributionExists = _uow.PeriodicContributions.GetAll().Where(x => x.ContributionPackageId == obj.ContributionPackageId && x.FiscalYearId == obj.FiscalYearId).FirstOrDefault();

                            if (_periodicContributionExists == null)
                            {
                                var entity = AutoMapper.Mapper.DynamicMap<PeriodicContributionObject, PeriodicContribution>(obj);
                                entity.Id = IdentityGenerator.NewSequentialGuid();

                                entity.Alias = AliasFormater.FriendlyAlias(obj.DateStarted.ToString());
                                entity.AliasIndex = await GetPeriodicContributionsCount(entity.Alias);
                                entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                                entity.FullAlias = entity.FullAlias.ToLower();

                                _uow.PeriodicContributions.Add(entity);
                                _uow.Commit();

                                return entity.Id;
                            }

                            return _periodicContributionExists.Id;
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
        public Task<bool> UpdatePeriodicContributionAsync(PeriodicContributionObject obj)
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
                            var entity = AutoMapper.Mapper.DynamicMap<PeriodicContributionObject, PeriodicContribution>(obj);

                            entity.Alias = AliasFormater.FriendlyAlias(obj.DateStarted.ToString());
                            entity.AliasIndex = await GetPeriodicContributionsCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();

                            _uow.PeriodicContributions.Update(entity);
                            _uow.Commit();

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
        public Task<bool> RemovePeriodicContributionAsync(Guid periodiccontributionId)
        {

            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (periodiccontributionId != Guid.Empty)
                        {

                            var entity = _uow.PeriodicContributions.GetById(periodiccontributionId);
                            if (entity != null)
                            {
                                entity.isDelete = true;
                                _uow.PeriodicContributions.Update(entity);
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

        #region ExternalServices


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
