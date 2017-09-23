using CorpSctyApp.App._Contracts;
using CorpSctyApp.App.DTOs.Common;
using CorpSctyApp.App.DTOs.InstitutionManagement;
using CorpSctyApp.App.Extensions;
using CorpSctyApp.App.Properties;
using CorpSctyApp.Domain.Common;
using CorpSctyApp.Domain.InstitutionManagement;
using CorpSctyApp.Infrastructure;
using Domain.Seedwork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.App.ContractHandlers
{
    public class InstitutionManagementService : IInstitutionManagementService
    {
        #region Department Services

        public Task<Guid> GetDepartmentId(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entity = _uow.Departments.GetAll().Where(x => x.FullAlias == argname).FirstOrDefault();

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
        Task<int> GetDepartmentsCount(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entity = _uow.Departments.GetAll().Where(x => x.FullAlias == argname);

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
        public Task<Department> GetDepartment(Guid departmentId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (departmentId != Guid.Empty)
                        {
                            var entity = _uow.Departments.GetAllIncluding(d => d.Institution, d => d.CSMembers, d => d.CSMembers.Select(c => c.Account)).Where(bs => bs.Id == departmentId && bs.isDelete == false).FirstOrDefault();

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
        public Task<IList<Department>> GetDepartments()
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<Department> list = new List<Department>();
                        var entities = _uow.Departments.GetAllIncluding(d => d.Institution, d => d.CSMembers, d => d.CSMembers.Select(c => c.Account)).Where(bs => bs.isDelete == false);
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
        public Task<Guid> CreateDepartmentAsync(DepartmentObject obj)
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

                            var entity = AutoMapper.Mapper.DynamicMap<DepartmentObject, Department>(obj);
                            entity.Id = IdentityGenerator.NewSequentialGuid();

                            entity.Alias = AliasFormater.FriendlyAlias(obj.DepartmentName.ToString());
                            entity.AliasIndex = await GetDepartmentsCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();

                            _uow.Departments.Add(entity);
                            _uow.Commit();
                            //

                            PlatformNotificationObject notification = new PlatformNotificationObject()
                            {
                                Description = String.Format(" New Department, {0}, Added", entity.DepartmentName),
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
        public Task<string> UpdateDepartmentAsync(DepartmentObject obj)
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
                            var entity = AutoMapper.Mapper.DynamicMap<DepartmentObject, Department>(obj);

                            entity.Alias = AliasFormater.FriendlyAlias(obj.DepartmentName.ToString());
                            entity.AliasIndex = await GetDepartmentsCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();

                            _uow.Departments.Update(entity);
                            _uow.Commit();
                            //
                            PlatformNotificationObject notification = new PlatformNotificationObject()
                            {
                                Description = String.Format("Department {0}, Updated", entity.DepartmentName),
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
        public Task<bool> RemoveDepartmentAsync(Guid departmentId)
        {

            return Task.Run( async () =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (departmentId != Guid.Empty)
                        {

                            var entity = _uow.Departments.GetById(departmentId);
                            if (entity != null)
                            {
                                entity.isDelete = true;
                                _uow.Departments.Update(entity);
                                _uow.Commit();

                                //
                                PlatformNotificationObject notification = new PlatformNotificationObject()
                                {
                                    Description = String.Format("Department, {0}, Deleted", entity.DepartmentName),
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

        #region Institution Services

        public Task<Guid> GetInstitutionId(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entity = _uow.Institutions.GetAll().Where(x => x.FullAlias == argname).FirstOrDefault();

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
        Task<int> GetInstitutionsCount(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entity = _uow.Institutions.GetAll().Where(x => x.FullAlias == argname);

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
        public Task<Institution> GetInstitution(Guid institutionId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (institutionId != Guid.Empty)
                        {
                            var entity = _uow.Institutions.GetAllIncluding(i => i.Departments, i => i.Departments.Select(d => d.CSMembers)).Where(i => i.Id == institutionId && i.isDelete == false).FirstOrDefault();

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
        public Task<IList<Institution>> GetInstitutions()
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<Institution> list = new List<Institution>();
                        var entities = _uow.Institutions.GetAllIncluding(i => i.Departments, i => i.Departments.Select(d => d.CSMembers)).Where(i => i.isDelete == false);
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
        public Task<Guid> CreateInstitutionAsync(InstitutionObject obj)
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

                            var entity = AutoMapper.Mapper.DynamicMap<InstitutionObject, Institution>(obj);
                            entity.Id = IdentityGenerator.NewSequentialGuid();

                            entity.Alias = AliasFormater.FriendlyAlias(obj.InstitutionName.ToString());
                            entity.AliasIndex = await GetInstitutionsCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();

                            _uow.Institutions.Add(entity);
                            _uow.Commit();
                            //
                            //
                            PlatformNotificationObject notification = new PlatformNotificationObject()
                            {
                                Description = String.Format(" New Institution/Faculty, {0}, Added", entity.InstitutionName),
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
        public Task<string> UpdateInstitutionAsync(InstitutionObject obj)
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
                            var entity = AutoMapper.Mapper.DynamicMap<InstitutionObject, Institution>(obj);

                            entity.Alias = AliasFormater.FriendlyAlias(obj.InstitutionName.ToString());
                            entity.AliasIndex = await GetInstitutionsCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();

                            _uow.Institutions.Update(entity);
                            _uow.Commit();
                            ////
                            PlatformNotificationObject notification = new PlatformNotificationObject()
                            {
                                Description = String.Format("Institution/Faculty, {0}, Updated", entity.InstitutionName),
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
        public Task<bool> RemoveInstitutionAsync(Guid institutionId)
        {

            return Task.Run( async () =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (institutionId != Guid.Empty)
                        {

                            var entity = _uow.Institutions.GetById(institutionId);
                            if (entity != null)
                            {
                                entity.isDelete = true;
                                _uow.Institutions.Update(entity);
                                _uow.Commit();
                                ////
                                PlatformNotificationObject notification = new PlatformNotificationObject()
                                {
                                    Description = String.Format("Institution/Faculty, {0}, Deleted", entity.InstitutionName),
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
