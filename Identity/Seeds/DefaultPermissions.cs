using Domain.Permissions;
using Identity.Context;
using Identity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Seeds
{
    public static class DefaultPermissions
    {
        public static async Task SeedAsync (IdentityContext context)
        {
            if (!context.Permissions.Any())
            {
                var permissions = new List<Permission>
            {

                new Permission { Id = Guid.NewGuid(), Name = LoanPetitionsPermissions.View },
                new Permission { Id = Guid.NewGuid(), Name = LoanPetitionsPermissions.Create },
                new Permission { Id = Guid.NewGuid(), Name = LoanPetitionsPermissions.Edit },
                new Permission { Id = Guid.NewGuid(), Name = LoanPetitionsPermissions.Delete },

                new Permission { Id = Guid.NewGuid(), Name = UsersPermissions.View },
            };

                context.Permissions.AddRange(permissions);
                await context.SaveChangesAsync();
            }
        }
    }
}
