using CorpSctyApp.Domain._DomainContracts;
using CorpSctyApp.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.Infrastructure
{
    public class CorpSctyAppUoW : ICorpSctyAppUoW, IDisposable
    {

        public CorpSctyAppDbContext DbContext { get; set; }

        public CorpSctyAppUoW()
        {
            CreateDbContext();
        }


        #region IUnitofWork Implementations

        public void Commit()
        {
            DbContext.SaveChanges();
        }



        #endregion

        #region IDisposable

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }


        public virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (DbContext != null)
                {
                    DbContext.Dispose();
                }
            }
        }

        #endregion

        #region Define DbContext
        protected void CreateDbContext()
        {
            DbContext = new CorpSctyAppDbContext();

            DbContext.Configuration.ProxyCreationEnabled = false;


        }
        #endregion

        //Common
        public IAccountMessageRepository AccountMessages
        {
            get
            {
                return new AccountMessageRepository(DbContext);
            }
        }

        public IMessageRecepientRepository MessageRecepients
        {
            get
            {
                return new MessageRecepientRepository(DbContext);
            }
        }

        public IMessageSenderRepository MessageSenders
        {
            get
            {
                return new MessageSenderRepository(DbContext);
            }
        }

        public IPassportPhotoRepository PassportPhotos
        {
            get
            {
                return new PassportPhotoRepository(DbContext);
            }
        }

        public IPlatformMessageRepository PlatformMessages
        {
            get
            {
                return new PlatformMessageRepository(DbContext);
            }
        }

        public IPlatformNotificationRepository PlatformNotifications
        {
            get
            {
                return new PlatformNotificationRepository(DbContext);
            }
        }


        //ContributionManagement
        public IContributionPackageRepository ContributionPackages
        {
            get
            {
                return new ContributionPackageRepository(DbContext);
            }
        }

        public IContributionPackageCategoryRepository ContributionPackageCategorys
        {
            get
            {
                return new ContributionPackageCategoryRepository(DbContext);
            }
        }
        public IContributionPackageCostRepository ContributionPackageCosts
        {
            get
            {
                return new ContributionPackageCostRepository(DbContext);
            }
        }
        public IFiscalYearRepository FiscalYears
        {
            get
            {
                return new FiscalYearRepository(DbContext);
            }
        }


        public IMemberContributionRepository MemberContributions
        {
            get
            {
                return new MemberContributionRepository(DbContext);
            }
        }

        public IMemberContributionPaymentRepository MemberContributionPayments
        {
            get
            {
                return new MemberContributionPaymentRepository(DbContext);
            }
        }
        public IPeriodicContributionRepository PeriodicContributions
        {
            get
            {
                return new PeriodicContributionRepository(DbContext);
            }
        }


        //CSMemberManagement
        public IAccountRepository Accounts
        {
            get
            {
                return new AccountRepository(DbContext);
            }
        }
        public IBankInfoRepository BankInfos
        {
            get
            {
                return new BankInfoRepository(DbContext);
            }
        }

        public ICSMemberRepository CSMembers
        {
            get
            {
                return new CSMemberRepository(DbContext);
            }
        }





        //InstitutionManagment

        public IDepartmentRepository Departments
        {
            get
            {
                return new DepartmentRepository(DbContext);
            }
        }
        public IInstitutionRepository Institutions
        {
            get
            {
                return new InstitutionRepository(DbContext);
            }
        }



    }
}
