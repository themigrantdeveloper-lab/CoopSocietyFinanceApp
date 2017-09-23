using CorpSctyApp.Domain.InstitutionManagement;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.Infrastructure.Mappings
{
    public class DepartmentEntityConfig : EntityTypeConfiguration<Department>
    {
        public DepartmentEntityConfig()
        {
            this.Property(x => x.DepartmentName).IsOptional();

            this.HasRequired(x => x.Institution)
                .WithMany(y => y.Departments)
                .HasForeignKey(x => x.InstitutionId)
                .WillCascadeOnDelete(false);

        }
    }
    public class InstitutionEntityConfig : EntityTypeConfiguration<Institution>
    {
        public InstitutionEntityConfig()
        {
            this.Property(x => x.InstitutionName).IsOptional();
        }
    }
}
