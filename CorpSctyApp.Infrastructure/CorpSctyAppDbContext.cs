using CorpSctyApp.Domain.Common;
using CorpSctyApp.Domain.ContributionManagement;
using CorpSctyApp.Domain.CSMemberManagement;
using CorpSctyApp.Domain.InstitutionManagement;
using CorpSctyApp.Identity;
using CorpSctyApp.Infrastructure.Mappings;
using CorpSctyApp.Infrastructure.Migrations;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.Infrastructure
{
    public class CorpSctyAppDbContext : IdentityDbContext<ApplicationUser>
    {
        public CorpSctyAppDbContext()
            : base("name=CorpSctyAppDbContext")
        {

            //Database.SetInitializer<CorpSctyAppDbContext>(new InstitutionInitializer());
            //Database.SetInitializer<AMContext>(null);
            Database.SetInitializer(new MigrateDatabaseToLatestVersion<CorpSctyAppDbContext, Configuration>("CorpSctyAppDbContext"));
        }


        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {

            //Common
            modelBuilder.Configurations.Add<AccountMessage>(new AccountMessageEntityConfig());
            modelBuilder.Configurations.Add<MessageRecepient>(new MessageRecepientEntityConfig());
            modelBuilder.Configurations.Add<MessageSender>(new MessageSenderEntityConfig());
            modelBuilder.Configurations.Add<PassportPhoto>(new PassportPhotoEntityConfig());
            modelBuilder.Configurations.Add<PlatformMessage>(new PlatformMessageEntityConfig());
            modelBuilder.Configurations.Add<PlatformNotification>(new PlatformNotificationEntityConfig());

            //CSMemberManagement
            modelBuilder.Configurations.Add<ContributionPackage>(new ContributionPackageEntityConfig());
            modelBuilder.Configurations.Add<ContributionPackageCategory>(new ContributionPackageCategoryEntityConfig());
            modelBuilder.Configurations.Add<ContributionPackageCost>(new ContributionPackageCostEntityConfig());
            modelBuilder.Configurations.Add<FiscalYear>(new FiscalYearEntityConfig());
            modelBuilder.Configurations.Add<MemberContribution>(new MemberContributionEntityConfig());
            modelBuilder.Configurations.Add<MemberContributionPayment>(new MemberContributionPaymentEntityConfig());
            modelBuilder.Configurations.Add<PeriodicContribution>(new PeriodicContributionEntityConfig());

            //CSMemberManagement
            modelBuilder.Configurations.Add<Account>(new AccountEntityConfig());
            modelBuilder.Configurations.Add<BankInfo>(new BankInfoEntityConfig());
            modelBuilder.Configurations.Add<CSMember>(new CSMemberEntityConfig());

            //InstitutionManagement
            modelBuilder.Configurations.Add<Department>(new DepartmentEntityConfig());
            modelBuilder.Configurations.Add<Institution>(new InstitutionEntityConfig());

            base.OnModelCreating(modelBuilder);
        }


        public static CorpSctyAppDbContext Create()
        {
            return new CorpSctyAppDbContext();
        }

        //Common
        public DbSet<AccountMessage> AccountMessages { get; set; }
        public DbSet<MessageRecepient> MessageRecepients { get; set; }
        public DbSet<MessageSender> MessageSenders { get; set; }
        public DbSet<PassportPhoto> PassportPhotos { get; set; }
        public DbSet<PlatformMessage> PlatformMessages { get; set; }
        public DbSet<PlatformNotification> PlatformNotifications { get; set; }

        //ContributionManagement
        public DbSet<ContributionPackage> ContributionPackages { get; set; }
        public DbSet<ContributionPackageCategory> ContributionPackageCategorys { get; set; }
        public DbSet<ContributionPackageCost> ContributionPackageCosts { get; set; }
        public DbSet<FiscalYear> FiscalYears { get; set; }
        public DbSet<MemberContribution> MemberContributions { get; set; }
        public DbSet<MemberContributionPayment> MemberContributionPayments { get; set; }
        public DbSet<PeriodicContribution> PeriodicContributions { get; set; }

        //CSMemberManagement
        public DbSet<Account> Accounts { get; set; }
        public DbSet<BankInfo> BankInfos { get; set; }
        public DbSet<CSMember> CSMembers { get; set; }

        //Department Managment
        public DbSet<Department> Departments { get; set; }
        public DbSet<Institution> Institutions { get; set; }
    }
}
