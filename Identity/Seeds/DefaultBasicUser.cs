using Application.Enums;
using Identity.Models;
using Microsoft.AspNetCore.Identity;

namespace Identity.Seeds
{
    public static class DefaultBasicUser
    {
        public static async Task SeedAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            var defautUser = new ApplicationUser
            {
                UserName = "b@b.b",
                Email = "b@b.b",
                Name = "Basic",
                LastName = "User",
                EmailConfirmed = true,
                PhoneNumberConfirmed = true,
                CreatedBy = "Seed",
                CreatedAt = DateTime.UtcNow,
                Status = "ACT"
            };

            if (userManager.Users.All(u => u.Id != defautUser.Id))
            {
                var user = await userManager.FindByEmailAsync(defautUser.Email);
                if (user == null)
                {
                    await userManager.CreateAsync(defautUser, "nji9mko0*A");
                    await userManager.AddToRoleAsync(defautUser, Roles.Basic.ToString());
                }
            }
        }
    }
}
