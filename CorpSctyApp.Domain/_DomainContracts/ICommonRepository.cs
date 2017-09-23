using CorpSctyApp.Domain.Common;
using Domain.SeedWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.Domain._DomainContracts
{

    public interface IAccountMessageRepository : IRepository<AccountMessage>
    {

    }

    public interface IMessageRecepientRepository : IRepository<MessageRecepient>
    {

    }


    public interface IMessageSenderRepository : IRepository<MessageSender>
    {

    }


    public interface IPassportPhotoRepository : IRepository<PassportPhoto>
    {

    }

    public interface IPlatformMessageRepository : IRepository<PlatformMessage>
    {

    }

    public interface IPlatformNotificationRepository : IRepository<PlatformNotification>
    {

    }
}
