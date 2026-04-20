using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using UCCD_App.Models;

namespace UCCD_App.Context;

public static class SeedData
{

    public static async Task RoleSeed(RoleManager<IdentityRole> roleManager)
    {
        if (roleManager.Roles.Count() == 0)
        {

            await roleManager.CreateAsync(new IdentityRole("Admin"));
            await roleManager.CreateAsync(new IdentityRole("Student"));
            await roleManager.CreateAsync(new IdentityRole("Registerd"));
            await roleManager.CreateAsync(new IdentityRole("partial Registerd"));
        }
    }
    public static async Task adminseed(UserManager<ApplicationUser> userManager)
    {
        if (userManager.Users.Count() == 0)
        {
            var admin = new ApplicationUser
            {
                FullName = "amira selim",
                Email = "amiraselem2004@gmail.com",
                UserName = "amiraselem2004",
                PhoneNumber = "1234567890",
            };
            await userManager.CreateAsync(admin, "Amira@123");

            await userManager.AddToRoleAsync(admin, "Admin");
        }
    }
}
//test