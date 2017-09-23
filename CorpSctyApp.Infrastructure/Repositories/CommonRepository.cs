using CorpSctyApp.Domain._DomainContracts;
using CorpSctyApp.Domain.Common;
using Infrastructure.SeedWork;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.Infrastructure.Repositories
{
    public class AccountMessageRepository : BaseRepository<AccountMessage>, IAccountMessageRepository
    {
        public AccountMessageRepository(DbContext context)
            : base(context)
        {

        }
    }

    public class MessageRecepientRepository : BaseRepository<MessageRecepient>, IMessageRecepientRepository
    {
        public MessageRecepientRepository(DbContext context)
            : base(context)
        {

        }
    }


    public class MessageSenderRepository : BaseRepository<MessageSender>, IMessageSenderRepository
    {
        public MessageSenderRepository(DbContext context)
            : base(context)
        {

        }
    }


    public class PassportPhotoRepository : BaseRepository<PassportPhoto>, IPassportPhotoRepository
    {
        public PassportPhotoRepository(DbContext context)
            : base(context)
        {

        }
    }

    public class PlatformMessageRepository : BaseRepository<PlatformMessage>, IPlatformMessageRepository
    {
        public PlatformMessageRepository(DbContext context)
            : base(context)
        {

        }
    }

    public class PlatformNotificationRepository : BaseRepository<PlatformNotification>, IPlatformNotificationRepository
    {
        public PlatformNotificationRepository(DbContext context)
            : base(context)
        {

        }
    }
}
