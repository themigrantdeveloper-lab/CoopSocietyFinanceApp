using CorpSctyApp.App._Contracts;
using CorpSctyApp.App.DTOs.Common;
using CorpSctyApp.App.Extensions;
using CorpSctyApp.App.Properties;
using CorpSctyApp.Domain.Common;
using CorpSctyApp.Infrastructure;
using Domain.Seedwork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.App.ContractHandlers
{
    public class CommonService : ICommonService
    {



        #region AccountMessage Services

        public Task<Guid> GetAccountMessageId(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entity = _uow.AccountMessages.GetAll().Where(x => x.FullAlias == argname).FirstOrDefault();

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
        public Task<int> GetAccountMessagesCount(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entity = _uow.AccountMessages.GetAll().Where(x => x.FullAlias == argname);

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
        public Task<AccountMessage> GetAccountMessage(Guid accountmessageId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (accountmessageId != Guid.Empty)
                        {
                            var entity = _uow.AccountMessages.GetAllIncluding(x => x.MessageRecepient, x => x.MessageRecepient.Account, x => x.MessageRecepient.Account.CSMember, x => x.MessageSender, x => x.MessageSender.Account, x => x.MessageSender.Account.CSMember, x => x.PlatformMessage).Where(fy => fy.Id == accountmessageId && fy.isDelete == false).FirstOrDefault();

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
        public Task<IList<AccountMessage>> GetAccountMessages()
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<AccountMessage> list = new List<AccountMessage>();
                        var entities = _uow.AccountMessages.GetAllIncluding(x => x.PlatformMessage, x => x.MessageRecepient, x => x.MessageRecepient.Account, x => x.MessageRecepient.Account.CSMember, x => x.MessageSender, x => x.MessageSender.Account, x => x.MessageSender.Account.CSMember).Where(bs => bs.isDelete == false);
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
        public Task<IList<AccountMessage>> GetAccountMessagesForAdmin()
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<AccountMessage> list = new List<AccountMessage>();
                        var entities = _uow.AccountMessages.GetAllIncluding(x => x.PlatformMessage, x => x.MessageRecepient, x => x.MessageRecepient.Account, x => x.MessageRecepient.Account.CSMember, x => x.MessageSender, x => x.MessageSender.Account, x => x.MessageSender.Account.CSMember).Where(bs => bs.ForAdmin == true && bs.IsTrashed == false && bs.isDelete == false);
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
        public Task<IList<AccountMessage>> GetAccountMessagesForAdminTrashed()
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<AccountMessage> list = new List<AccountMessage>();
                        var entities = _uow.AccountMessages.GetAllIncluding(x => x.PlatformMessage, x => x.MessageRecepient, x => x.MessageRecepient.Account, x => x.MessageRecepient.Account.CSMember, x => x.MessageSender, x => x.MessageSender.Account, x => x.MessageSender.Account.CSMember).Where(bs => bs.MessageSenderId == null || bs.MessageRecepientId == null && bs.IsTrashed == true && bs.isDelete == false);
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
        public Task<IList<AccountMessage>> GetAccountMessagesSentByAdmin()
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<AccountMessage> list = new List<AccountMessage>();
                        var entities = _uow.AccountMessages.GetAllIncluding(x => x.PlatformMessage, x => x.MessageRecepient, x => x.MessageRecepient.Account, x => x.MessageRecepient.Account.CSMember, x => x.MessageSender, x => x.MessageSender.Account, x => x.MessageSender.Account.CSMember).Where(bs => bs.IsSentByAdmin == true && bs.IsTrashed == false && bs.isDelete == false).OrderByDescending(x=>x.DateAdded);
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
        public Task<IList<AccountMessage>> GetAccountMessagesSentByAccountId(Guid accountId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<AccountMessage> list = new List<AccountMessage>();
                        var entities = _uow.AccountMessages.GetAllIncluding(x => x.PlatformMessage, x => x.MessageRecepient, x => x.MessageRecepient.Account, x => x.MessageRecepient.Account.CSMember, x => x.MessageSender, x => x.MessageSender.Account, x => x.MessageSender.Account.CSMember).Where(bs => bs.MessageSender.AccountId == accountId  && bs.isDelete == false);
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
        public Task<IList<AccountMessage>> GetAccountMessagesRecievedByAccountId(Guid accountId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<AccountMessage> list = new List<AccountMessage>();
                        var entities = _uow.AccountMessages.GetAllIncluding(x => x.PlatformMessage, x => x.MessageRecepient, x => x.MessageRecepient.Account, x => x.MessageRecepient.Account.CSMember, x => x.MessageSender, x => x.MessageSender.Account, x => x.MessageSender.Account.CSMember).Where(bs => bs.MessageRecepient.AccountId == accountId && bs.IsTrashed == false && bs.isDelete == false);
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
        public Task<IList<AccountMessage>> GetAccountMessagesTrashedByAccountId(Guid accountId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<AccountMessage> list = new List<AccountMessage>();
                        var entities = _uow.AccountMessages.GetAllIncluding(x => x.PlatformMessage, x => x.MessageRecepient, x => x.MessageRecepient.Account, x => x.MessageRecepient.Account.CSMember, x => x.MessageSender, x => x.MessageSender.Account, x => x.MessageSender, x => x.MessageSender.Account.CSMember).Where(bs => bs.MessageRecepient.AccountId == accountId && bs.IsTrashed == true && bs.isDelete == false);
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
        public Task<string> CreateAccountMessageAsync(AccountMessageObject obj)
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
                            obj.DateAdded = DateTime.Now;

                            var entity = AutoMapper.Mapper.DynamicMap<AccountMessageObject, AccountMessage>(obj);
                            entity.Id = IdentityGenerator.NewSequentialGuid();

                            entity.Alias = AliasFormater.FriendlyAlias(obj.DateAdded.ToString());
                            entity.AliasIndex = await GetAccountMessagesCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();

                            _uow.AccountMessages.Add(entity);
                            _uow.Commit();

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
        public Task<string> UpdateAccountMessageAsync(AccountMessageObject obj)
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
                            var entity = AutoMapper.Mapper.DynamicMap<AccountMessageObject, AccountMessage>(obj);

                            entity.Alias = AliasFormater.FriendlyAlias(obj.DateAdded.ToString());
                            entity.AliasIndex = await GetAccountMessagesCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();

                            _uow.AccountMessages.Update(entity);
                            _uow.Commit();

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
        public Task<bool> RemoveAccountMessageAsync(Guid accountmessageId)
        {

            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (accountmessageId != Guid.Empty)
                        {

                            var entity = _uow.AccountMessages.GetById(accountmessageId);
                            if (entity != null)
                            {
                                entity.isDelete = true;
                                _uow.AccountMessages.Update(entity);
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
        public Task<bool> MarkAccountMessageAsTrashedAsync(Guid accountmessageId)
        {

            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (accountmessageId != Guid.Empty)
                        {

                            var entity = _uow.AccountMessages.GetById(accountmessageId);
                            if (entity != null)
                            {
                                entity.IsTrashed = true;
                                _uow.AccountMessages.Update(entity);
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
        public Task<bool> UnMarkAccountMessageAsTrashedAsync(Guid accountmessageId)
        {

            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (accountmessageId != Guid.Empty)
                        {

                            var entity = _uow.AccountMessages.GetById(accountmessageId);
                            if (entity != null)
                            {
                                entity.IsTrashed = false;
                                _uow.AccountMessages.Update(entity);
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


        #region MessageRecepient Services

        public Task<MessageRecepient> GetMessageRecepient(Guid messagerecepientId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (messagerecepientId != Guid.Empty)
                        {
                            var entity = _uow.MessageRecepients.GetById(messagerecepientId);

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
        public Task<IList<MessageRecepient>> GetMessageRecepients()
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<MessageRecepient> list = new List<MessageRecepient>();
                        var entities = _uow.MessageRecepients.GetAll().Where(bs => bs.isDelete == false);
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
        public Task<Guid> CreateMessageRecepientAsync(MessageRecepientObject obj)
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
                            obj.DateRecieved = DateTime.Now;

                            var entity = AutoMapper.Mapper.DynamicMap<MessageRecepientObject, MessageRecepient>(obj);
                            entity.Id = IdentityGenerator.NewSequentialGuid();

                            entity.Alias = AliasFormater.FriendlyAlias(obj.ModifiedDate.ToString());
                            _uow.MessageRecepients.Add(entity);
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
        public Task<Guid> UpdateMessageRecepientAsync(MessageRecepientObject obj)
        {

            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (obj.Id != Guid.Empty)
                        {
                            obj.ModifiedDate = DateTime.Now;
                            var entity = AutoMapper.Mapper.DynamicMap<MessageRecepientObject, MessageRecepient>(obj);
                            _uow.MessageRecepients.Update(entity);
                            _uow.Commit();

                            return entity.Id;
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
        public Task<bool> RemoveMessageRecepientAsync(Guid messagerecepientId)
        {

            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (messagerecepientId != Guid.Empty)
                        {

                            var entity = _uow.MessageRecepients.GetById(messagerecepientId);
                            if (entity != null)
                            {
                                entity.isDelete = true;
                                _uow.MessageRecepients.Update(entity);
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


        #region MessageSender Services

        public Task<MessageSender> GetMessageSender(Guid messagesenderId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (messagesenderId != Guid.Empty)
                        {
                            var entity = _uow.MessageSenders.GetById(messagesenderId);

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
        public Task<IList<MessageSender>> GetMessageSenders()
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<MessageSender> list = new List<MessageSender>();
                        var entities = _uow.MessageSenders.GetAll().Where(bs => bs.isDelete == false);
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
        public Task<Guid> CreateMessageSenderAsync(MessageSenderObject obj)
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

                            var entity = AutoMapper.Mapper.DynamicMap<MessageSenderObject, MessageSender>(obj);
                            entity.Id = IdentityGenerator.NewSequentialGuid();

                            entity.Alias = AliasFormater.FriendlyAlias(obj.ModifiedDate.ToString());
                            _uow.MessageSenders.Add(entity);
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
        public Task<Guid> UpdateMessageSenderAsync(MessageSenderObject obj)
        {

            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (obj.Id != Guid.Empty)
                        {
                            obj.ModifiedDate = DateTime.Now;
                            var entity = AutoMapper.Mapper.DynamicMap<MessageSenderObject, MessageSender>(obj);
                            _uow.MessageSenders.Update(entity);
                            _uow.Commit();

                            return entity.Id;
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
        public Task<bool> RemoveMessageSenderAsync(Guid messagesenderId)
        {

            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (messagesenderId != Guid.Empty)
                        {

                            var entity = _uow.MessageSenders.GetById(messagesenderId);
                            if (entity != null)
                            {
                                entity.isDelete = true;
                                _uow.MessageSenders.Update(entity);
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


        #region PassportPhoto Services

        public Task<PassportPhoto> GetPassportPhoto(Guid passportphotoId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (passportphotoId != Guid.Empty)
                        {
                            var entity = _uow.PassportPhotos.GetById(passportphotoId);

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
        public Task<IList<PassportPhoto>> GetPassportPhotos()
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<PassportPhoto> list = new List<PassportPhoto>();
                        var entities = _uow.PassportPhotos.GetAll().Where(bs => bs.isDelete == false);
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
        public Task<Guid> CreatePassportPhotoAsync(PassportPhotoObject obj)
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
        public Task<Guid> UpdatePassportPhotoAsync(PassportPhotoObject obj)
        {

            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (obj.Id != Guid.Empty)
                        {
                            obj.ModifiedDate = DateTime.Now;
                            var entity = AutoMapper.Mapper.DynamicMap<PassportPhotoObject, PassportPhoto>(obj);
                            _uow.PassportPhotos.Update(entity);
                            _uow.Commit();

                            return entity.Id;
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
        public Task<bool> RemovePassportPhotoAsync(Guid passportphotoId)
        {

            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (passportphotoId != Guid.Empty)
                        {

                            var entity = _uow.PassportPhotos.GetById(passportphotoId);
                            if (entity != null)
                            {
                                entity.isDelete = true;
                                _uow.PassportPhotos.Update(entity);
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


        #region PlatformMessage Services

        public Task<Guid> GetPlatformMessageId(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entity = _uow.PlatformMessages.GetAll().Where(x => x.FullAlias == argname).FirstOrDefault();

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
        public Task<int> GetPlatformMessagesCount(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entity = _uow.PlatformMessages.GetAll().Where(x => x.FullAlias == argname);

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
        public Task<PlatformMessage> GetPlatformMessage(Guid platformmessageId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (platformmessageId != Guid.Empty)
                        {
                            var entity = _uow.PlatformMessages.GetAllIncluding(x => x.AccountMessages, x => x.AccountMessages.Select(y => y.MessageRecepient), x => x.AccountMessages.Select(y => y.MessageSender)).Where(fy => fy.Id == platformmessageId && fy.isDelete == false).FirstOrDefault();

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
        public Task<IList<PlatformMessage>> GetPlatformMessages()
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<PlatformMessage> list = new List<PlatformMessage>();
                        var entities = _uow.PlatformMessages.GetAllIncluding(x => x.AccountMessages, x => x.AccountMessages.Select(y => y.MessageRecepient), x => x.AccountMessages.Select(y => y.MessageSender)).Where(bs => bs.isDelete == false);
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
        public Task<string> CreatePlatformMessageAsync(PlatformMessageObject obj)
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

                            var _DateLogged = DateTime.Now;

                            var _Code = IdentityGenerator.NewSequentialGuid().ToString().Substring(0, 5).ToUpper();
                            var _DateCode = _DateLogged.ToString().Replace("/", "");
                            _DateCode = _DateCode.Replace("-", "");
                            _DateCode = _DateCode.Replace(":", "");
                            _DateCode = _DateCode.Replace(" ", "");
                            obj.Code = String.Format("{0}{1}", _Code, _DateCode).ToUpper();

                            var entity = AutoMapper.Mapper.DynamicMap<PlatformMessageObject, PlatformMessage>(obj);
                            entity.Id = IdentityGenerator.NewSequentialGuid();

                            entity.Alias = AliasFormater.FriendlyAlias(obj.Code.ToString());
                            entity.AliasIndex = await GetPlatformMessagesCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();

                            _uow.PlatformMessages.Add(entity);
                            _uow.Commit();

                            MessageSenderObject messageSender = new MessageSenderObject()
                            {
                                DateSent = _DateLogged,
                                AccountId = obj.MessageSenderId.Value
                            };
                            var messageSenderId = await CreateMessageSenderAsync(messageSender);

                            AccountMessageObject accountMessage = new AccountMessageObject()
                            {
                                ForAdmin = true,
                                MessageSenderId = messageSenderId,
                                PlatformMessageId = entity.Id
                            };
                            await CreateAccountMessageAsync(accountMessage);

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
        public Task<string> CreatePlatformMessageByAdminAsync(PlatformMessageObject obj)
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

                            var _DateLogged = DateTime.Now;

                            var _Code = IdentityGenerator.NewSequentialGuid().ToString().Substring(0, 5).ToUpper();
                            var _DateCode = _DateLogged.ToString().Replace("/", "");
                            _DateCode = _DateCode.Replace("-", "");
                            _DateCode = _DateCode.Replace(":", "");
                            _DateCode = _DateCode.Replace(" ", "");
                            obj.Code = String.Format("{0}{1}", _Code, _DateCode).ToUpper();

                            var entity = AutoMapper.Mapper.DynamicMap<PlatformMessageObject, PlatformMessage>(obj);
                            entity.Id = IdentityGenerator.NewSequentialGuid();

                            entity.Alias = AliasFormater.FriendlyAlias(obj.Code.ToString());
                            entity.AliasIndex = await GetPlatformMessagesCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();

                            _uow.PlatformMessages.Add(entity);
                            _uow.Commit();

                            if (obj.IsBroadcast)
                            {
                                var allUserAccounts = _uow.Accounts.GetAll().ToList();
                                foreach (var account in allUserAccounts)
                                {
                                    MessageRecepientObject messageRecepient = new MessageRecepientObject()
                                    {
                                        AccountId = account.Id
                                    };
                                    var messageRecepientId = await CreateMessageRecepientAsync(messageRecepient);

                                    AccountMessageObject accountMessage = new AccountMessageObject()
                                    {
                                        IsSentByAdmin = true,
                                        MessageRecepientId = messageRecepientId,
                                        PlatformMessageId = entity.Id
                                    };
                                    await CreateAccountMessageAsync(accountMessage);
                                }
                            }
                            else
                            {
                                foreach (var recepient in obj.MessageRecepients)
                                {
                                    MessageRecepientObject messageRecepient = new MessageRecepientObject()
                                    {
                                        AccountId = recepient
                                    };
                                    var messageRecepientId = await CreateMessageRecepientAsync(messageRecepient);

                                    AccountMessageObject accountMessage = new AccountMessageObject()
                                    {
                                        IsSentByAdmin = true,
                                        MessageRecepientId = messageRecepientId,
                                        PlatformMessageId = entity.Id
                                    };
                                    await CreateAccountMessageAsync(accountMessage);
                                }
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
        public Task<string> UpdatePlatformMessageAsync(PlatformMessageObject obj)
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
                            var entity = AutoMapper.Mapper.DynamicMap<PlatformMessageObject, PlatformMessage>(obj);

                            entity.Alias = AliasFormater.FriendlyAlias(obj.Code.ToString());
                            entity.AliasIndex = await GetPlatformMessagesCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();

                            _uow.PlatformMessages.Update(entity);
                            _uow.Commit();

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
        public Task<bool> RemovePlatformMessageAsync(Guid platformmessageId)
        {

            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (platformmessageId != Guid.Empty)
                        {

                            var entity = _uow.PlatformMessages.GetById(platformmessageId);
                            if (entity != null)
                            {
                                entity.isDelete = true;
                                _uow.PlatformMessages.Update(entity);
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
        public Task<bool> MarkPlatformMessageAsReadAsync(Guid platformmessageId)
        {

            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (platformmessageId != Guid.Empty)
                        {

                            var entity = _uow.PlatformMessages.GetById(platformmessageId);
                            if (entity != null)
                            {
                                entity.IsRead = true;
                                _uow.PlatformMessages.Update(entity);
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


        #region PlatformNotification Services

        public Task<Guid> GetPlatformNotificationId(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entity = _uow.PlatformNotifications.GetAll().Where(x => x.FullAlias == argname).FirstOrDefault();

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
        public Task<int> GetPlatformNotificationsCount(string argname)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (!String.IsNullOrEmpty(argname))
                        {
                            var entity = _uow.PlatformNotifications.GetAll().Where(x => x.FullAlias == argname);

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
        public Task<PlatformNotification> GetPlatformNotification(Guid platformnotificationId)
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        if (platformnotificationId != Guid.Empty)
                        {
                            var entity = _uow.PlatformNotifications.GetById(platformnotificationId);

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
        public Task<IList<PlatformNotification>> GetPlatformNotifications()
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {
                        IList<PlatformNotification> list = new List<PlatformNotification>();
                        var entities = _uow.PlatformNotifications.GetAll().Where(bs => bs.isDelete == false);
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
        public Task<Guid> CreatePlatformNotificationAsync(PlatformNotificationObject obj)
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
                            obj.DateAdded = DateTime.Now;

                            var entity = AutoMapper.Mapper.DynamicMap<PlatformNotificationObject, PlatformNotification>(obj);
                            entity.Id = IdentityGenerator.NewSequentialGuid();

                            entity.Alias = AliasFormater.FriendlyAlias(obj.DateAdded.ToString());
                            entity.AliasIndex = await GetPlatformNotificationsCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();
                            //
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
        public Task<Guid> UpdatePlatformNotificationAsync(PlatformNotificationObject obj)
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
                            var entity = AutoMapper.Mapper.DynamicMap<PlatformNotificationObject, PlatformNotification>(obj);
                            //

                            entity.Alias = AliasFormater.FriendlyAlias(obj.DateAdded.ToString());
                            entity.AliasIndex = await GetPlatformNotificationsCount(entity.Alias);
                            entity.FullAlias = String.Format("{0}_{1}", entity.Alias, entity.AliasIndex);
                            entity.FullAlias = entity.FullAlias.ToLower();
                            //
                            _uow.PlatformNotifications.Update(entity);
                            _uow.Commit();

                            return entity.Id;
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
        public Task<bool> RemovePlatformNotificationAsync(Guid platformnotificationId)
        {

            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (platformnotificationId != Guid.Empty)
                        {

                            var entity = _uow.PlatformNotifications.GetById(platformnotificationId);
                            if (entity != null)
                            {
                                entity.isDelete = true;
                                _uow.PlatformNotifications.Update(entity);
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
        public Task<bool> MarkPlatformNotificationAsReadAsync(Guid platformnotificationId)
        {

            return Task.Run(() =>
            {
                try
                {
                    using (var _uow = new CorpSctyAppUoW())
                    {

                        if (platformnotificationId != Guid.Empty)
                        {

                            var entity = _uow.PlatformNotifications.GetById(platformnotificationId);
                            if (entity != null)
                            {
                                entity.IsRead = true;
                                _uow.PlatformNotifications.Update(entity);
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

    }
}
