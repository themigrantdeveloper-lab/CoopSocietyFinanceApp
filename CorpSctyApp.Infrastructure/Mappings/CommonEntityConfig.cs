using CorpSctyApp.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.Infrastructure.Mappings
{

    public class AccountMessageEntityConfig : EntityTypeConfiguration<AccountMessage>
    {
        public AccountMessageEntityConfig()
        {
            this.Property(x => x.DateAdded).IsOptional();

            this.HasRequired(x => x.PlatformMessage)
                .WithMany(y => y.AccountMessages)
                .HasForeignKey(x => x.PlatformMessageId)
                .WillCascadeOnDelete(false);
        }
    }

    public class MessageRecepientEntityConfig : EntityTypeConfiguration<MessageRecepient>
    {
        public MessageRecepientEntityConfig()
        {
            this.Property(x => x.DateRecieved).IsOptional();

            this.HasRequired(x => x.Account)
                .WithMany(y => y.MessageRecepients)
                .HasForeignKey(x => x.AccountId)
                .WillCascadeOnDelete(false);
        }
    }

    public class MessageSenderEntityConfig : EntityTypeConfiguration<MessageSender>
    {
        public MessageSenderEntityConfig()
        {
            this.Property(x => x.DateSent).IsOptional();

            this.HasRequired(x => x.Account)
                .WithMany(y => y.MessageSenders)
                .HasForeignKey(x => x.AccountId)
                .WillCascadeOnDelete(false);
        }
    }

    public class PassportPhotoEntityConfig : EntityTypeConfiguration<PassportPhoto>
    {
        public PassportPhotoEntityConfig()
        {
            this.Property(x => x.Photo).IsOptional();
        }
    }


    public class PlatformMessageEntityConfig : EntityTypeConfiguration<PlatformMessage>
    {
        public PlatformMessageEntityConfig()
        {
            this.Property(x => x.Title).IsOptional();
            this.Property(x => x.Content).IsOptional();
        }
    }


    public class PlatformNotificationEntityConfig : EntityTypeConfiguration<PlatformNotification>
    {
        public PlatformNotificationEntityConfig()
        {
            this.Property(x => x.DateAdded).IsRequired();
            this.Property(x => x.Description).IsOptional();
        }
    }
}
