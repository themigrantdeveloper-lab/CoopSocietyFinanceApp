using CorpSctyApp.Domain.InstitutionManagement;
using CorpSctyApp.Infrastructure.Extensions;
using Domain.Seedwork;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.Infrastructure
{
    public class CorpSctyAppInitializer : DropCreateDatabaseIfModelChanges<CorpSctyAppDbContext>
    {
        protected override void Seed(CorpSctyAppDbContext context)
        {

            if (!context.Roles.Any(r => r.Name == "Administrator"))
            {
                var store = new RoleStore<IdentityRole>(context);
                var manager = new RoleManager<IdentityRole>(store);
                var role = new IdentityRole { Name = "Administrator" };

                manager.Create(role);
            }
            if (!context.Roles.Any(r => r.Name == "AppUser"))
            {
                var store = new RoleStore<IdentityRole>(context);
                var manager = new RoleManager<IdentityRole>(store);
                var role = new IdentityRole { Name = "AppUser" };

                manager.Create(role);
            }
            //
            var institutions = new List<Institution>
            {
                new Institution {InstitutionName = "Faculty of Science", Id = IdentityGenerator.NewSequentialGuid(), Alias = AliasFormater.FriendlyAlias("Faculty of Science"), AliasIndex = 0, FullAlias = String.Format("{0}_{1}", AliasFormater.FriendlyAlias("Faculty of Science"), 0).ToLower(), ModifiedDate = DateTime.Now,

                },
                new Institution {InstitutionName = "Faculty of Art", Id = IdentityGenerator.NewSequentialGuid(), Alias = AliasFormater.FriendlyAlias("Faculty of Art"), AliasIndex = 0, FullAlias = String.Format("{0}_{1}", AliasFormater.FriendlyAlias("Faculty of Art"), 0).ToLower(), ModifiedDate = DateTime.Now}
            };
            institutions.ForEach(s => context.Institutions.Add(s));
            
            var departments = new List<Department>
            {
                new Department {DepartmentName = "Department of Physics", Id = IdentityGenerator.NewSequentialGuid(), Alias = AliasFormater.FriendlyAlias("Department of Physics"), AliasIndex = 0,
                    FullAlias = String.Format("{0}_{1}", AliasFormater.FriendlyAlias("Department of Physics"), 0).ToLower(), ModifiedDate = DateTime.Now,
                    Institution = institutions.Where(x => x.InstitutionName.Equals("Faculty of Science")).FirstOrDefault<Institution>()
                },
                new Department {DepartmentName = "Department of History", Id = IdentityGenerator.NewSequentialGuid(), Alias = AliasFormater.FriendlyAlias("Department of History"), AliasIndex = 0,
                    FullAlias = String.Format("{0}_{1}", AliasFormater.FriendlyAlias("Department of History"), 0).ToLower(), ModifiedDate = DateTime.Now,
                    Institution = institutions.Where(x => x.InstitutionName.Equals("Faculty of Art")).FirstOrDefault<Institution>()
                },

            };
            departments.ForEach(s => context.Departments.Add(s));
            context.SaveChanges();
        }
    }

    
}
