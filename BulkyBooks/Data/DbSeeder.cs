using BulkyBooks.Constants;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace BulkyBooks.Data
{
    public class DbSeeder
    {
        public static async Task SeedDefaultData(IServiceProvider service)
        {
            var userManager = service.GetService<UserManager<IdentityUser>>();
            var RoleManager = service.GetService<RoleManager<IdentityRole>>();
            if (userManager == null || RoleManager == null)
            {
                throw new InvalidOperationException("UserManager or RoleManager service is not available.");
            }
            // Adding some roles to db
            await RoleManager.CreateAsync(new IdentityRole(Roles.Admin.ToString()));
            await RoleManager.CreateAsync(new IdentityRole(Roles.User.ToString()));

            // Creating a default Admin User
            var admin = new IdentityUser
            {
                UserName = "admin@gmail.com",
                Email = " admin@gmail.com",
                EmailConfirmed = true
            };

            var userInDb = await userManager.FindByEmailAsync(admin.Email);
            if (userInDb == null)
            {
                await userManager.CreateAsync(admin, "Admin@123");
                await userManager.AddToRoleAsync(admin, Roles.Admin.ToString());
            }
        }
    }
}
