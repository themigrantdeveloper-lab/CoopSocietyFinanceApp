using CorpSctyApp.Domain.ContributionManagement;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.Infrastructure.Mappings
{
    public class ContributionPackageEntityConfig : EntityTypeConfiguration<ContributionPackage>
    {
        public ContributionPackageEntityConfig()
        {
            this.Property(x => x.PackageName).IsOptional();

            this.HasRequired(x => x.ContributionPackageCategory)
                .WithMany(y => y.ContributionPackages)
                .HasForeignKey(x => x.ContributionPackageCategoryId)
                .WillCascadeOnDelete(false);

            this.HasOptional(x => x.FiscalYear)
                .WithMany(y => y.ContributionPackages)
                .HasForeignKey(x => x.FiscalYearId)
                .WillCascadeOnDelete(false);
        }
    }
    public class ContributionPackageCategoryEntityConfig : EntityTypeConfiguration<ContributionPackageCategory>
    {
        public ContributionPackageCategoryEntityConfig()
        {
            this.Property(x => x.CategoryName).IsOptional();
        }
    }
    public class ContributionPackageCostEntityConfig : EntityTypeConfiguration<ContributionPackageCost>
    {
        public ContributionPackageCostEntityConfig()
        {
            this.Property(x => x.Fee).IsOptional();
            this.Property(x => x.DateImplemented).IsOptional();

            this.HasRequired(x => x.ContributionPackage)
                .WithMany(y => y.ContributionPackageCosts)
                .HasForeignKey(x => x.ContributionPackageId)
                .WillCascadeOnDelete(false);
        }
    }
    public class FiscalYearEntityConfig : EntityTypeConfiguration<FiscalYear>
    {
        public FiscalYearEntityConfig()
        {
            this.Property(x => x.YearName).IsOptional();
            this.Property(x => x.DateStarted).IsOptional();
            this.Property(x => x.DateEnded).IsOptional();
        }
    }
    public class MemberContributionEntityConfig : EntityTypeConfiguration<MemberContribution>
    {
        public MemberContributionEntityConfig()
        {
            this.Property(x => x.DateStarted).IsRequired();
            this.Property(x => x.DateCompleted).IsOptional();

            this.HasRequired(x => x.Account)
                .WithMany(a => a.MemberContributions)
                .HasForeignKey(x => x.AccountId)
                .WillCascadeOnDelete(false);

            this.HasRequired(x => x.ContributionPackageCost)
                .WithMany()
                .HasForeignKey(x => x.ContributionPackageCostId)
                .WillCascadeOnDelete(false);

            this.HasRequired(x => x.PeriodicContribution)
                .WithMany(x => x.MemberContributions)
                .HasForeignKey(x => x.PeriodicContributionId)
                .WillCascadeOnDelete(false);
        }
    }
    public class MemberContributionPaymentEntityConfig : EntityTypeConfiguration<MemberContributionPayment>
    {
        public MemberContributionPaymentEntityConfig()
        {
            this.Property(x => x.DatePaid).IsRequired();
            this.Property(x => x.Amount).IsOptional();

            this.HasRequired(x => x.MemberContribution)
                .WithMany(y => y.MemberContributionPayments)
                .HasForeignKey(x => x.MemberContributionId)
                .WillCascadeOnDelete(false);
        }
    }
    public class PeriodicContributionEntityConfig : EntityTypeConfiguration<PeriodicContribution>
    {
        public PeriodicContributionEntityConfig()
        {
            this.Property(x => x.DateStarted).IsRequired();
            this.Property(x => x.DateCompleted).IsOptional();

            this.HasRequired(x => x.ContributionPackage)
                .WithMany(y => y.PeriodicContributions)
                .HasForeignKey(x => x.ContributionPackageId)
                .WillCascadeOnDelete(false);
        }
    }
}
