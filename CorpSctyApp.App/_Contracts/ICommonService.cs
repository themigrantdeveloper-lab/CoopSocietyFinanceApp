using CorpSctyApp.App.DTOs.Common;
using CorpSctyApp.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.App._Contracts
{
    public interface ICommonService
    {

        //AccountMessage Service
        Task<Guid> GetAccountMessageId(string argname);
        Task<int> GetAccountMessagesCount(string argname);
        Task<AccountMessage> GetAccountMessage(Guid accountmessageId);
        Task<IList<AccountMessage>> GetAccountMessages();
        Task<IList<AccountMessage>> GetAccountMessagesForAdmin();
        Task<IList<AccountMessage>> GetAccountMessagesForAdminTrashed();
        Task<IList<AccountMessage>> GetAccountMessagesSentByAdmin();
        Task<IList<AccountMessage>> GetAccountMessagesSentByAccountId(Guid accountId);
        Task<IList<AccountMessage>> GetAccountMessagesRecievedByAccountId(Guid accountId);
        Task<IList<AccountMessage>> GetAccountMessagesTrashedByAccountId(Guid accountId);
        Task<string> CreateAccountMessageAsync(AccountMessageObject obj);
        Task<string> UpdateAccountMessageAsync(AccountMessageObject obj);
        Task<bool> RemoveAccountMessageAsync(Guid accountmessageId);
        Task<bool> MarkAccountMessageAsTrashedAsync(Guid accountmessageId);
        Task<bool> UnMarkAccountMessageAsTrashedAsync(Guid accountmessageId);



        //MessageRecepient Service
        Task<MessageRecepient> GetMessageRecepient(Guid messagerecepientId);
        Task<IList<MessageRecepient>> GetMessageRecepients();
        Task<Guid> CreateMessageRecepientAsync(MessageRecepientObject obj);
        Task<Guid> UpdateMessageRecepientAsync(MessageRecepientObject obj);
        Task<bool> RemoveMessageRecepientAsync(Guid messagerecepientId);


        //MessageSender Service
        Task<MessageSender> GetMessageSender(Guid messagesenderId);
        Task<IList<MessageSender>> GetMessageSenders();
        Task<Guid> CreateMessageSenderAsync(MessageSenderObject obj);
        Task<Guid> UpdateMessageSenderAsync(MessageSenderObject obj);
        Task<bool> RemoveMessageSenderAsync(Guid messagesenderId);


        //PassportPhoto Service
        Task<PassportPhoto> GetPassportPhoto(Guid passportphotoId);
        Task<IList<PassportPhoto>> GetPassportPhotos();
        Task<Guid> CreatePassportPhotoAsync(PassportPhotoObject obj);
        Task<Guid> UpdatePassportPhotoAsync(PassportPhotoObject obj);
        Task<bool> RemovePassportPhotoAsync(Guid passportphotoId);


        //PlatformMessage Service
        Task<Guid> GetPlatformMessageId(string argname);
        Task<int> GetPlatformMessagesCount(string argname);
        Task<PlatformMessage> GetPlatformMessage(Guid platformmessageId);
        Task<IList<PlatformMessage>> GetPlatformMessages();
        Task<string> CreatePlatformMessageAsync(PlatformMessageObject obj);
        Task<string> CreatePlatformMessageByAdminAsync(PlatformMessageObject obj);
        Task<string> UpdatePlatformMessageAsync(PlatformMessageObject obj);
        Task<bool> RemovePlatformMessageAsync(Guid platformmessageId);
        Task<bool> MarkPlatformMessageAsReadAsync(Guid platformmessageId);


        //PlatformNotification Service
        Task<Guid> GetPlatformNotificationId(string argname);
        Task<PlatformNotification> GetPlatformNotification(Guid platformnotificationId);
        Task<IList<PlatformNotification>> GetPlatformNotifications();
        Task<Guid> CreatePlatformNotificationAsync(PlatformNotificationObject obj);
        Task<Guid> UpdatePlatformNotificationAsync(PlatformNotificationObject obj);
        Task<bool> RemovePlatformNotificationAsync(Guid platformnotificationId);
        Task<bool> MarkPlatformNotificationAsReadAsync(Guid platformnotificationId);
    }
}
