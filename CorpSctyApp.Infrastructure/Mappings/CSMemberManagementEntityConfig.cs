using CorpSctyApp.Domain.CSMemberManagement;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.Infrastructure.Mappings
{
    public class AccountEntityConfig : EntityTypeConfiguration<Account>
    {
        public AccountEntityConfig()
        {
            this.Property(x => x.AccountNo).IsOptional();
            this.Property(x => x.DateRegistered).IsRequired();

            this.HasRequired(x => x.BankInfo)
                .WithMany()
                .HasForeignKey(x => x.BankInfoId)
                .WillCascadeOnDelete(false);

            this.HasRequired(x => x.CSMember)
                .WithRequiredPrincipal(y => y.Account)
                .WillCascadeOnDelete(false);

        }
    }
    public class BankInfoEntityConfig : EntityTypeConfiguration<BankInfo>
    {
        public BankInfoEntityConfig()
        {
            this.Property(x => x.BankName).IsOptional();
            this.Property(x => x.AccountName).IsOptional();
            this.Property(x => x.AccountNumber).IsOptional();
        }
    }
    public class CSMemberEntityConfig : EntityTypeConfiguration<CSMember>
    {
        public CSMemberEntityConfig()
        {
            this.Property(x => x.FirstName).IsOptional();
            this.Property(x => x.MiddleName).IsOptional();
            this.Property(x => x.Surname).IsOptional();

            //this.HasRequired(x => x.Account)
            //    .WithMany()
            //    .HasForeignKey(x => x.AccountId)
            //    .WillCascadeOnDelete(false);

            this.HasOptional(x => x.Department)
                .WithMany(y => y.CSMembers)
                .HasForeignKey(x => x.DepartmentId)
                .WillCascadeOnDelete(false);

            this.HasOptional(x => x.FiscalYear)
                .WithMany(y => y.CSMembers)
                .HasForeignKey(x => x.FiscalYearId)
                .WillCascadeOnDelete(false);

            this.HasOptional(x => x.PassportPhoto)
                .WithMany()
                .HasForeignKey(x => x.PassportPhotoId)
                .WillCascadeOnDelete(false);

            this.HasKey(x => x.AccountId);
        }
    }
}
